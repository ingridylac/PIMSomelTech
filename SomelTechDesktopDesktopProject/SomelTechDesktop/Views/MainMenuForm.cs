using System;
using System.Windows.Forms;
using SomelTechDesktop.Services;
using SomelTechDesktop.Views;

namespace SomelTechDesktop.Views
{
    public class MainMenuForm : Form
    {
        private readonly DbService _db;
        private readonly int _usuarioLogadoId;
        private readonly string _nomeUsuario;
        private readonly string _cargo;

        private Button btnTickets = null!;
        private Button btnCliente360 = null!;
        private Button btnEquipamentos = null!;
        private Button btnSuporteIA = null!;
        private Button btnSair = null!;

        public MainMenuForm(DbService db, int usuarioLogadoId, string nomeUsuario, string cargo)
        {
            _db = db;
            _usuarioLogadoId = usuarioLogadoId;
            _nomeUsuario = nomeUsuario;
            _cargo = cargo;

            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "SomelTech - Painel Administrativo";
            this.Width = 600;
            this.Height = 330;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var lblBemVindo = new Label
            {
                Text = $"Bem-vindo, {_nomeUsuario} ({_cargo})",
                Left = 20,
                Top = 20,
                Width = 520
            };

            // BOTÃO: Tickets
            btnTickets = new Button
            {
                Text = "Gerenciar Tickets",
                Left = 20,
                Top = 70,
                Width = 180
            };
            btnTickets.Click += (s, e) =>
            {
                using var frm = new TicketsForm(_db, _usuarioLogadoId);
                frm.ShowDialog();
            };

            // BOTÃO: Cliente 360°
            btnCliente360 = new Button
            {
                Text = "Cliente 360°",
                Left = 20,
                Top = 110,
                Width = 180
            };
            btnCliente360.Click += (s, e) =>
            {
                using var frm = new Cliente360Form(_db);
                frm.ShowDialog();
            };

            // BOTÃO: Equipamentos
            btnEquipamentos = new Button
            {
                Text = "Equipamentos",
                Left = 20,
                Top = 150,
                Width = 180
            };
            btnEquipamentos.Click += (s, e) =>
            {
                using var frm = new EquipamentosClienteForm(_db);
                frm.ShowDialog();
            };

            // BOTÃO: Suporte IA
            btnSuporteIA = new Button
            {
                Text = "Suporte IA",
                Left = 20,
                Top = 190,
                Width = 180
            };
            btnSuporteIA.Click += (s, e) =>
            {
                using var frm = new FrmSuporteIA();
                frm.ShowDialog();
            };

            // BOTÃO: Sair
            btnSair = new Button
            {
                Text = "Sair",
                Left = 20,
                Top = 230,
                Width = 180
            };
            btnSair.Click += (s, e) => this.Close();

            this.Controls.Add(lblBemVindo);
            this.Controls.Add(btnTickets);
            this.Controls.Add(btnCliente360);
            this.Controls.Add(btnEquipamentos);
            this.Controls.Add(btnSuporteIA);
            this.Controls.Add(btnSair);
        }
    }
}
