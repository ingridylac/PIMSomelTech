using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using SomelTechDesktop.Models;
using SomelTechDesktop.Services;

namespace SomelTechDesktop.Views
{
    public class TicketsForm : Form
    {
        private readonly TicketService _ticketService;
        private readonly LogService _logService;
        private readonly int _usuarioLogadoId;

        private ComboBox cboStatusFiltro = null!;
        private TextBox txtClienteIdFiltro = null!;
        private Button btnFiltrar = null!;
        private Button btnAtualizar = null!;

        private DataGridView dgvTickets = null!;

        private TextBox txtNovoClienteId = null!;
        private ComboBox cboTipoProblema = null!;
        private TextBox txtNovoTituloOutros = null!;
        private TextBox txtNovoDescricao = null!;
        private ComboBox cboPrioridade = null!;
        private Button btnCriarTicket = null!;

        private Button btnAtender = null!;
        private Button btnResolver = null!;
        private Button btnCancelar = null!;

        private List<(int StatusId, string Nome)> _statusList = new();
        private List<Ticket> _tickets = new();

        private GroupBox grpFiltro = null!;
        private Label lblStatus = null!;
        private Label lblClienteId = null!;
        private GroupBox grpNovo = null!;
        private Label lblNovoClienteId = null!;
        private Label lblNovoTipo = null!;
        private Label lblNovoTitulo = null!;
        private Label lblPrioridade = null!;
        private Label lblDescricao = null!;

        public TicketsForm(DbService db, int usuarioLogadoId)
        {
            _ticketService = new TicketService(db);
            _logService = new LogService(db);
            _usuarioLogadoId = usuarioLogadoId;

            InitializeComponent();
            CarregarStatus();
            CarregarTickets();
        }

        private void InitializeComponent()
        {
            Text = "Gestão de Tickets - SomelTech";
            Width = 1000;
            Height = 650;
            StartPosition = FormStartPosition.CenterScreen;

            // ==========================
            // Grupo de filtro
            // ==========================
            grpFiltro = new GroupBox
            {
                Text = "Filtro",
                Left = 10,
                Top = 10,
                Width = 960,
                Height = 80
            };

            lblStatus = new Label
            {
                Text = "Status:",
                Left = 15,
                Top = 30,
                AutoSize = true
            };

            cboStatusFiltro = new ComboBox
            {
                Left = 70,
                Top = 25,
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            lblClienteId = new Label
            {
                Text = "ClienteId:",
                Left = 270,
                Top = 30,
                AutoSize = true
            };

            txtClienteIdFiltro = new TextBox
            {
                Left = 340,
                Top = 25,
                Width = 80
            };

            btnFiltrar = new Button
            {
                Text = "Filtrar",
                Left = 440,
                Top = 23,
                Width = 100
            };
            btnFiltrar.Click += BtnFiltrar_Click;

            btnAtualizar = new Button
            {
                Text = "Limpar / Atualizar",
                Left = 550,
                Top = 23,
                Width = 130
            };
            btnAtualizar.Click += BtnAtualizar_Click;

            grpFiltro.Controls.Add(lblStatus);
            grpFiltro.Controls.Add(cboStatusFiltro);
            grpFiltro.Controls.Add(lblClienteId);
            grpFiltro.Controls.Add(txtClienteIdFiltro);
            grpFiltro.Controls.Add(btnFiltrar);
            grpFiltro.Controls.Add(btnAtualizar);

            // ==========================
            // Grid de tickets
            // ==========================
            dgvTickets = new DataGridView
            {
                Left = 10,
                Top = 100,
                Width = 960,
                Height = 320,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            ConfigurarColunasGrid();

            // ==========================
            // Botões de ação nos tickets
            // ==========================
            btnAtender = new Button
            {
                Text = "Marcar como Em Atendimento",
                Left = 10,
                Top = 430,
                Width = 220
            };
            btnAtender.Click += BtnAtender_Click;

            btnResolver = new Button
            {
                Text = "Marcar como Resolvido",
                Left = 240,
                Top = 430,
                Width = 190
            };
            btnResolver.Click += BtnResolver_Click;

            btnCancelar = new Button
            {
                Text = "Cancelar Ticket",
                Left = 440,
                Top = 430,
                Width = 150
            };
            btnCancelar.Click += BtnCancelar_Click;

            // ==========================
            // Grupo de novo ticket
            // ==========================
            grpNovo = new GroupBox
            {
                Text = "Novo Ticket",
                Left = 10,
                Top = 470,
                Width = 960,
                Height = 130
            };

            lblNovoClienteId = new Label
            {
                Text = "ClienteId:",
                Left = 15,
                Top = 30,
                AutoSize = true
            };

            txtNovoClienteId = new TextBox
            {
                Left = 80,
                Top = 25,
                Width = 70
            };

            lblNovoTipo = new Label
            {
                Text = "Tipo de problema:",
                Left = 165,
                Top = 30,
                AutoSize = true
            };

            cboTipoProblema = new ComboBox
            {
                Left = 280,
                Top = 25,
                Width = 260,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboTipoProblema.Items.AddRange(new object[]
            {
                "Sem conexão",
                "Internet lenta",
                "Oscilação de sinal",
                "Problema com Wi-Fi / roteador",
                "Queda de energia / ONU apagada",
                "Erro em fatura / cobrança",
                "Dúvida sobre plano",
                "Mudança de plano",
                "Instalação / ativação",
                "Cancelamento",
                "Outro (digitar)"
            });
            cboTipoProblema.SelectedIndexChanged += CboTipoProblema_SelectedIndexChanged;
            if (cboTipoProblema.Items.Count > 0)
                cboTipoProblema.SelectedIndex = 0;

            lblNovoTitulo = new Label
            {
                Text = "Título (se Outro):",
                Left = 15,
                Top = 65,
                AutoSize = true
            };

            txtNovoTituloOutros = new TextBox
            {
                Left = 130,
                Top = 60,
                Width = 410
            };

            lblPrioridade = new Label
            {
                Text = "Prioridade:",
                Left = 560,
                Top = 30,
                AutoSize = true
            };

            cboPrioridade = new ComboBox
            {
                Left = 630,
                Top = 25,
                Width = 120,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboPrioridade.Items.AddRange(new object[]
            {
                "Alta",
                "Média",
                "Baixa"
            });
            cboPrioridade.SelectedIndex = 1; // padrão: Média

            lblDescricao = new Label
            {
                Text = "Descrição detalhada:",
                Left = 560,
                Top = 65,
                AutoSize = true
            };

            txtNovoDescricao = new TextBox
            {
                Left = 560,
                Top = 85,
                Width = 280,
                Height = 35,
                Multiline = true
            };

            btnCriarTicket = new Button
            {
                Text = "Criar Ticket",
                Left = 855,
                Top = 85,
                Width = 90
            };
            btnCriarTicket.Click += BtnCriarTicket_Click;

            grpNovo.Controls.Add(lblNovoClienteId);
            grpNovo.Controls.Add(txtNovoClienteId);
            grpNovo.Controls.Add(lblNovoTipo);
            grpNovo.Controls.Add(cboTipoProblema);
            grpNovo.Controls.Add(lblNovoTitulo);
            grpNovo.Controls.Add(txtNovoTituloOutros);
            grpNovo.Controls.Add(lblPrioridade);
            grpNovo.Controls.Add(cboPrioridade);
            grpNovo.Controls.Add(lblDescricao);
            grpNovo.Controls.Add(txtNovoDescricao);
            grpNovo.Controls.Add(btnCriarTicket);

            Controls.Add(grpFiltro);
            Controls.Add(dgvTickets);
            Controls.Add(btnAtender);
            Controls.Add(btnResolver);
            Controls.Add(btnCancelar);
            Controls.Add(grpNovo);

            // Atualiza estado inicial do campo "Título (se Outro)"
            AtualizarCampoTituloOutros();
        }

        private void ConfigurarColunasGrid()
        {
            dgvTickets.Columns.Clear();

            dgvTickets.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TicketId",
                HeaderText = "ID",
                Width = 60,
                Name = "TicketId"
            });

            dgvTickets.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ClienteId",
                HeaderText = "Cliente",
                Width = 80
            });

            dgvTickets.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Titulo",
                HeaderText = "Título",
                Width = 250
            });

            dgvTickets.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StatusId",
                HeaderText = "Status",
                Width = 100
            });

            dgvTickets.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Prioridade",
                HeaderText = "Prior.",
                Width = 60
            });

            dgvTickets.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CriadoEm",
                HeaderText = "Criado em",
                Width = 140
            });

            dgvTickets.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ResolvidoEm",
                HeaderText = "Resolvido em",
                Width = 140
            });
        }

        // ==========================
        // Carregamento de dados
        // ==========================

        private void CarregarStatus()
        {
            _statusList = _ticketService.ObterStatusTickets();

            var listaCombo = new List<(int? Id, string Nome)>
            {
                (null, "Todos")
            };

            listaCombo.AddRange(_statusList.Select(s => ((int?)s.StatusId, s.Nome)));

            cboStatusFiltro.DataSource = listaCombo;
            cboStatusFiltro.DisplayMember = "Nome";
            cboStatusFiltro.ValueMember = "Id";
        }

        private void CarregarTickets()
        {
            int? statusId = null;
            int? clienteId = null;

            if (cboStatusFiltro.SelectedValue is int sId)
                statusId = sId;

            if (int.TryParse(txtClienteIdFiltro.Text, out int cId))
                clienteId = cId;

            _tickets = _ticketService.Listar(statusId, clienteId);

            var binding = _tickets
                .Select(t => new
                {
                    t.TicketId,
                    t.ClienteId,
                    t.Titulo,
                    StatusId = ConverterStatusIdParaNome(t.StatusId),
                    Prioridade = ConverterPrioridade(t.Prioridade),
                    t.CriadoEm,
                    t.ResolvidoEm
                })
                .ToList();

            dgvTickets.DataSource = null;
            dgvTickets.DataSource = binding;
        }

        private string ConverterStatusIdParaNome(int statusId)
        {
            var s = _statusList.FirstOrDefault(x => x.StatusId == statusId);
            return string.IsNullOrWhiteSpace(s.Nome) ? statusId.ToString() : s.Nome;
        }

        private string ConverterPrioridade(byte? prioridade)
        {
            return prioridade switch
            {
                1 => "Alta",
                2 => "Média",
                3 => "Baixa",
                _ => "-"
            };
        }

        // ==========================
        // Eventos de filtro
        // ==========================

        private void BtnFiltrar_Click(object? sender, EventArgs e)
        {
            CarregarTickets();
        }

        private void BtnAtualizar_Click(object? sender, EventArgs e)
        {
            txtClienteIdFiltro.Text = string.Empty;
            if (cboStatusFiltro.Items.Count > 0)
                cboStatusFiltro.SelectedIndex = 0;

            CarregarTickets();
        }

        // ==========================
        // Novo Ticket
        // ==========================

        private void CboTipoProblema_SelectedIndexChanged(object? sender, EventArgs e)
        {
            AtualizarCampoTituloOutros();
        }

        private void AtualizarCampoTituloOutros()
        {
            bool ehOutro = cboTipoProblema.SelectedItem != null &&
                           cboTipoProblema.SelectedItem.ToString() == "Outro (digitar)";

            txtNovoTituloOutros.Enabled = ehOutro;
            txtNovoTituloOutros.ReadOnly = !ehOutro;

            if (!ehOutro)
                txtNovoTituloOutros.Text = string.Empty;
        }

        private void BtnCriarTicket_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtNovoClienteId.Text, out int clienteId))
            {
                MessageBox.Show("Informe um Cliente Id válido.");
                return;
            }

            if (cboTipoProblema.SelectedItem == null)
            {
                MessageBox.Show("Selecione um tipo de problema.");
                return;
            }

            string tipoSelecionado = cboTipoProblema.SelectedItem.ToString() ?? "";

            string titulo;
            if (tipoSelecionado == "Outro (digitar)")
            {
                if (string.IsNullOrWhiteSpace(txtNovoTituloOutros.Text))
                {
                    MessageBox.Show("Digite o título do problema em 'Título (se Outro)'.");
                    return;
                }

                titulo = txtNovoTituloOutros.Text.Trim();
            }
            else
            {
                titulo = tipoSelecionado;
            }

            byte? prioridade = null;
            if (cboPrioridade.SelectedIndex == 0) prioridade = 1;   // Alta
            else if (cboPrioridade.SelectedIndex == 1) prioridade = 2; // Média
            else if (cboPrioridade.SelectedIndex == 2) prioridade = 3; // Baixa

            var ticket = new Ticket
            {
                ClienteId = clienteId,
                Titulo = titulo,
                Descricao = txtNovoDescricao.Text.Trim(),
                StatusId = 1, // Aberto
                Prioridade = prioridade,
                Origem = "DESKTOP",
                UsuarioResponsavelId = _usuarioLogadoId
            };

            int novoId = _ticketService.CriarTicket(ticket);

            _logService.RegistrarAcao(_usuarioLogadoId,
                $"Ticket #{novoId} criado",
                $"ClienteId={ticket.ClienteId}; Titulo={ticket.Titulo}");

            MessageBox.Show($"Ticket #{novoId} criado com sucesso!");

            txtNovoClienteId.Clear();
            txtNovoTituloOutros.Clear();
            txtNovoDescricao.Clear();
            cboPrioridade.SelectedIndex = 1;
            if (cboTipoProblema.Items.Count > 0)
                cboTipoProblema.SelectedIndex = 0;

            CarregarTickets();
        }

        // ==========================
        // Atualizar status
        // ==========================

        private int? ObterTicketIdSelecionado()
        {
            if (dgvTickets.CurrentRow == null)
                return null;

            var valor = dgvTickets.CurrentRow.Cells["TicketId"].Value;
            if (valor == null)
                return null;

            if (int.TryParse(valor.ToString(), out int id))
                return id;

            return null;
        }

        private void BtnAtender_Click(object? sender, EventArgs e)
        {
            AtualizarStatusSelecionado(2, "Em Atendimento");
        }

        private void BtnResolver_Click(object? sender, EventArgs e)
        {
            AtualizarStatusSelecionado(3, "Resolvido");
        }

        private void BtnCancelar_Click(object? sender, EventArgs e)
        {
            AtualizarStatusSelecionado(4, "Cancelado");
        }

        private void AtualizarStatusSelecionado(int novoStatusId, string statusTexto)
        {
            var ticketId = ObterTicketIdSelecionado();
            if (!ticketId.HasValue)
            {
                MessageBox.Show("Selecione um ticket na lista.");
                return;
            }

            _ticketService.AtualizarStatus(ticketId.Value, novoStatusId, _usuarioLogadoId);

            _logService.RegistrarAcao(_usuarioLogadoId,
                $"Ticket #{ticketId.Value} atualizado para {statusTexto}",
                null);

            MessageBox.Show($"Ticket #{ticketId.Value} marcado como {statusTexto}.");
            CarregarTickets();
        }
    }
}
