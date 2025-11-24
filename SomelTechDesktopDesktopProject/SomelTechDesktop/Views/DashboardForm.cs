using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SomelTechDesktop.Services;

namespace SomelTechDesktop.Views
{
    public class DashboardForm : Form
    {
        private readonly DbService _db;

        private Label lblClientesAtivos = null!;
        private Label lblTicketsAbertos = null!;
        private Label lblTicketsAtendimento = null!;
        private Label lblTicketsResolvidosHoje = null!;
        private Label lblFaturasAbertas = null!;
        private Label lblFaturasVencidas = null!;
        private Label lblValorRecebidoMes = null!;
        private Button btnAtualizar = null!;

        public DashboardForm(DbService db)
        {
            _db = db;
            InitializeComponent();
            CarregarDadosDashboard();
        }

        private void InitializeComponent()
        {
            Text = "Dashboard - Visão Geral SomelTech";
            Width = 700;
            Height = 400;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            FormBorderStyle = FormBorderStyle.FixedDialog;

            var fonteTitulo = new Font("Segoe UI", 10, FontStyle.Bold);

            var lblTituloClientes = new Label
            {
                Text = "Clientes",
                Font = fonteTitulo,
                Left = 20,
                Top = 20,
                AutoSize = true
            };

            lblClientesAtivos = new Label
            {
                Text = "Ativos: ...",
                Left = 40,
                Top = 45,
                AutoSize = true
            };

            var lblTituloTickets = new Label
            {
                Text = "Tickets (Chamados)",
                Font = fonteTitulo,
                Left = 20,
                Top = 90,
                AutoSize = true
            };

            lblTicketsAbertos = new Label
            {
                Text = "Abertos: ...",
                Left = 40,
                Top = 115,
                AutoSize = true
            };

            lblTicketsAtendimento = new Label
            {
                Text = "Em Atendimento: ...",
                Left = 40,
                Top = 140,
                AutoSize = true
            };

            lblTicketsResolvidosHoje = new Label
            {
                Text = "Resolvidos hoje: ...",
                Left = 40,
                Top = 165,
                AutoSize = true
            };

            var lblTituloFaturas = new Label
            {
                Text = "Faturas",
                Font = fonteTitulo,
                Left = 350,
                Top = 20,
                AutoSize = true
            };

            lblFaturasAbertas = new Label
            {
                Text = "Em aberto: ...",
                Left = 370,
                Top = 45,
                AutoSize = true
            };

            lblFaturasVencidas = new Label
            {
                Text = "Vencidas: ...",
                Left = 370,
                Top = 70,
                AutoSize = true
            };

            var lblTituloFinanceiro = new Label
            {
                Text = "Financeiro",
                Font = fonteTitulo,
                Left = 350,
                Top = 120,
                AutoSize = true
            };

            lblValorRecebidoMes = new Label
            {
                Text = "Recebido no mês (R$): ...",
                Left = 370,
                Top = 145,
                AutoSize = true
            };

            btnAtualizar = new Button
            {
                Text = "Atualizar",
                Left = 20,
                Top = 220,
                Width = 100
            };
            btnAtualizar.Click += (s, e) => CarregarDadosDashboard();

            Controls.Add(lblTituloClientes);
            Controls.Add(lblClientesAtivos);
            Controls.Add(lblTituloTickets);
            Controls.Add(lblTicketsAbertos);
            Controls.Add(lblTicketsAtendimento);
            Controls.Add(lblTicketsResolvidosHoje);
            Controls.Add(lblTituloFaturas);
            Controls.Add(lblFaturasAbertas);
            Controls.Add(lblFaturasVencidas);
            Controls.Add(lblTituloFinanceiro);
            Controls.Add(lblValorRecebidoMes);
            Controls.Add(btnAtualizar);
        }

        private void CarregarDadosDashboard()
        {
            try
            {
                using var conn = _db.GetConnection();
                conn.Open();

                // Vamos fazer várias consultas em um único comando
                string sql = @"
                    -- 1) Clientes ativos
                    SELECT COUNT(*) FROM Clientes WHERE Status = 1;

                    -- 2) Tickets abertos
                    SELECT COUNT(*) FROM Tickets WHERE StatusId = 1;

                    -- 3) Tickets em atendimento
                    SELECT COUNT(*) FROM Tickets WHERE StatusId = 2;

                    -- 4) Tickets resolvidos hoje
                    SELECT COUNT(*) 
                      FROM Tickets 
                     WHERE StatusId = 3
                       AND CONVERT(date, ResolvidoEm) = CONVERT(date, GETDATE());

                    -- 5) Faturas em aberto
                    SELECT COUNT(*) FROM Faturas WHERE StatusId = 1;

                    -- 6) Faturas vencidas
                    SELECT COUNT(*) FROM Faturas WHERE StatusId = 3;

                    -- 7) Valor recebido no mês (Pagamentos aprovados)
                    SELECT ISNULL(SUM(ValorPago), 0)
                      FROM Pagamentos
                     WHERE Status = 'APROVADO'
                       AND YEAR(DataPagamento) = YEAR(GETDATE())
                       AND MONTH(DataPagamento) = MONTH(GETDATE());
                ";

                using var cmd = new SqlCommand(sql, conn);
                using var reader = cmd.ExecuteReader();

                // 1) Clientes ativos
                reader.Read();
                int clientesAtivos = reader.GetInt32(0);

                // 2) Tickets abertos
                reader.NextResult();
                reader.Read();
                int ticketsAbertos = reader.GetInt32(0);

                // 3) Tickets em atendimento
                reader.NextResult();
                reader.Read();
                int ticketsAtendimento = reader.GetInt32(0);

                // 4) Tickets resolvidos hoje
                reader.NextResult();
                reader.Read();
                int ticketsResolvidosHoje = reader.GetInt32(0);

                // 5) Faturas em aberto
                reader.NextResult();
                reader.Read();
                int faturasAbertas = reader.GetInt32(0);

                // 6) Faturas vencidas
                reader.NextResult();
                reader.Read();
                int faturasVencidas = reader.GetInt32(0);

                // 7) Valor recebido no mês
                reader.NextResult();
                reader.Read();
                decimal valorRecebidoMes = 0;
                if (!reader.IsDBNull(0))
                    valorRecebidoMes = reader.GetDecimal(0);

                // Atualiza labels
                lblClientesAtivos.Text = $"Ativos: {clientesAtivos}";
                lblTicketsAbertos.Text = $"Abertos: {ticketsAbertos}";
                lblTicketsAtendimento.Text = $"Em Atendimento: {ticketsAtendimento}";
                lblTicketsResolvidosHoje.Text = $"Resolvidos hoje: {ticketsResolvidosHoje}";
                lblFaturasAbertas.Text = $"Em aberto: {faturasAbertas}";
                lblFaturasVencidas.Text = $"Vencidas: {faturasVencidas}";
                lblValorRecebidoMes.Text = $"Recebido no mês (R$): {valorRecebidoMes:N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados do dashboard: " + ex.Message);
            }
        }
    }
}
