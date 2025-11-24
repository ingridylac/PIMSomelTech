using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SomelTechDesktop.Services;
using SomelTechDesktop.Models;

namespace SomelTechDesktop.Views
{
    public class Cliente360Form : Form
    {
        private readonly DbService _db;
        private readonly EquipmentService _equipService;

        // Busca cliente
        private TextBox txtClienteIdBusca = null!;
        private Button btnCarregar = null!;
        private Button btnFechar = null!;

        // TabControl principal
        private TabControl tabMain = null!;
        private TabPage tabVisaoGeral = null!;
        private TabPage tabAssinaturas = null!;
        private TabPage tabFaturas = null!;
        private TabPage tabTickets = null!;
        private TabPage tabEquipamentos = null!;
        private TabPage tabHistorico = null!;
        private TabPage tabEditar = null!;

        // Visão geral
        private Label lblNome = null!;
        private Label lblEmail = null!;
        private Label lblTelefone = null!;
        private Label lblStatus = null!;
        private Label lblCriadoEm = null!;

        // Assinaturas
        private DataGridView dgvAssinaturas = null!;

        // Faturas
        private DataGridView dgvFaturas = null!;

        // Tickets
        private DataGridView dgvTickets = null!;
        private Button btnAbrirTicket = null!;

        // Equipamentos
        private DataGridView dgvEquipamentos = null!;
        private TextBox txtEquipTipo = null!;
        private TextBox txtEquipModelo = null!;
        private TextBox txtEquipSerial = null!;
        private TextBox txtEquipLogin = null!;
        private TextBox txtEquipSenha = null!;
        private TextBox txtEquipObs = null!;
        private Button btnEquipNovo = null!;
        private Button btnEquipSalvar = null!;
        private Button btnEquipExcluir = null!;

        private long? _clienteIdAtual;
        private string _nomeClienteAtual = "";

        private long? _equipSelecionadoId = null;
        private List<EquipamentoCliente> _equipamentosAtual = new();

        public Cliente360Form(DbService db)
        {
            _db = db;
            _equipService = new EquipmentService(db);

            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Cliente 360° - SomelTech";
            Width = 1000;
            Height = 720;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            FormBorderStyle = FormBorderStyle.FixedDialog;

            // Barra de busca
            var lblBusca = new Label
            {
                Text = "ClienteId:",
                Left = 20,
                Top = 20,
                AutoSize = true
            };

            txtClienteIdBusca = new TextBox
            {
                Left = 90,
                Top = 15,
                Width = 80
            };

            btnCarregar = new Button
            {
                Text = "Carregar",
                Left = 180,
                Top = 13,
                Width = 90
            };
            btnCarregar.Click += BtnCarregar_Click;

            // Botão fechar
            btnFechar = new Button
            {
                Text = "Fechar",
                Left = 820,
                Top = 13,
                Width = 140
            };
            btnFechar.Click += (s, e) => Close();

            // TabControl
            tabMain = new TabControl
            {
                Left = 20,
                Top = 50,
                Width = 940,
                Height = 620
            };

            tabVisaoGeral = new TabPage("Visão Geral");
            tabAssinaturas = new TabPage("Assinaturas");
            tabFaturas = new TabPage("Faturas");
            tabTickets = new TabPage("Tickets");
            tabEquipamentos = new TabPage("Equipamentos");
            tabHistorico = new TabPage("Histórico");
            tabEditar = new TabPage("Editar Cliente");

            tabMain.TabPages.AddRange(new[]
            {
                tabVisaoGeral,
                tabAssinaturas,
                tabFaturas,
                tabTickets,
                tabEquipamentos,
                tabHistorico,
                tabEditar
            });

            ConfigurarTabVisaoGeral();
            ConfigurarTabAssinaturas();
            ConfigurarTabFaturas();
            ConfigurarTabTickets();
            ConfigurarTabEquipamentos();
            ConfigurarTabHistorico();
            ConfigurarTabEditar();

            Controls.Add(lblBusca);
            Controls.Add(txtClienteIdBusca);
            Controls.Add(btnCarregar);
            Controls.Add(btnFechar);
            Controls.Add(tabMain);
        }

        // ============================
        // VISÃO GERAL
        // ============================
        private void ConfigurarTabVisaoGeral()
        {
            var grpDados = new GroupBox
            {
                Text = "Dados do Cliente",
                Left = 10,
                Top = 10,
                Width = 900,
                Height = 120
            };

            lblNome = new Label
            {
                Text = "Nome: -",
                Left = 15,
                Top = 25,
                AutoSize = true
            };

            lblEmail = new Label
            {
                Text = "Email: -",
                Left = 15,
                Top = 50,
                AutoSize = true
            };

            lblTelefone = new Label
            {
                Text = "Telefone: -",
                Left = 15,
                Top = 75,
                AutoSize = true
            };

            lblStatus = new Label
            {
                Text = "Status: -",
                Left = 450,
                Top = 25,
                AutoSize = true
            };

            lblCriadoEm = new Label
            {
                Text = "Criado em: -",
                Left = 450,
                Top = 50,
                AutoSize = true
            };

            grpDados.Controls.Add(lblNome);
            grpDados.Controls.Add(lblEmail);
            grpDados.Controls.Add(lblTelefone);
            grpDados.Controls.Add(lblStatus);
            grpDados.Controls.Add(lblCriadoEm);

            tabVisaoGeral.Controls.Add(grpDados);
        }

        // ============================
        // ASSINATURAS
        // ============================
        private void ConfigurarTabAssinaturas()
        {
            var lbl = new Label
            {
                Text = "Assinaturas do Cliente",
                Left = 10,
                Top = 10,
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            dgvAssinaturas = new DataGridView
            {
                Left = 10,
                Top = 30,
                Width = 900,
                Height = 520,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            tabAssinaturas.Controls.Add(lbl);
            tabAssinaturas.Controls.Add(dgvAssinaturas);
        }

        // ============================
        // FATURAS
        // ============================
        private void ConfigurarTabFaturas()
        {
            var lbl = new Label
            {
                Text = "Faturas do Cliente",
                Left = 10,
                Top = 10,
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            dgvFaturas = new DataGridView
            {
                Left = 10,
                Top = 30,
                Width = 900,
                Height = 520,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            tabFaturas.Controls.Add(lbl);
            tabFaturas.Controls.Add(dgvFaturas);
        }

        // ============================
        // TICKETS
        // ============================
        private void ConfigurarTabTickets()
        {
            var lbl = new Label
            {
                Text = "Tickets (Chamados) do Cliente",
                Left = 10,
                Top = 10,
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            dgvTickets = new DataGridView
            {
                Left = 10,
                Top = 30,
                Width = 900,
                Height = 470,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            btnAbrirTicket = new Button
            {
                Text = "Abrir ticket para este cliente",
                Left = 10,
                Top = 510,
                Width = 250,
                Height = 40
            };
            btnAbrirTicket.Click += BtnAbrirTicket_Click;

            tabTickets.Controls.Add(lbl);
            tabTickets.Controls.Add(dgvTickets);
            tabTickets.Controls.Add(btnAbrirTicket);
        }

        // ============================
        // EQUIPAMENTOS
        // ============================
        private void ConfigurarTabEquipamentos()
        {
            var lblTitulo = new Label
            {
                Text = "Equipamentos vinculados ao cliente",
                Left = 10,
                Top = 10,
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            dgvEquipamentos = new DataGridView
            {
                Left = 10,
                Top = 30,
                Width = 520,
                Height = 520,
                ReadOnly = true,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            ConfigurarGridEquipamentos();
            dgvEquipamentos.SelectionChanged += DgvEquipamentos_SelectionChanged;

            var grpDet = new GroupBox
            {
                Text = "Detalhes do equipamento",
                Left = 540,
                Top = 30,
                Width = 360,
                Height = 400
            };

            int lblX = 15, txtX = 130, y = 30, hGap = 35;

            grpDet.Controls.Add(new Label { Text = "Tipo:", Left = lblX, Top = y, AutoSize = true });
            txtEquipTipo = new TextBox { Left = txtX, Top = y - 3, Width = 200 };
            grpDet.Controls.Add(txtEquipTipo);

            y += hGap;
            grpDet.Controls.Add(new Label { Text = "Modelo:", Left = lblX, Top = y, AutoSize = true });
            txtEquipModelo = new TextBox { Left = txtX, Top = y - 3, Width = 200 };
            grpDet.Controls.Add(txtEquipModelo);

            y += hGap;
            grpDet.Controls.Add(new Label { Text = "Serial:", Left = lblX, Top = y, AutoSize = true });
            txtEquipSerial = new TextBox { Left = txtX, Top = y - 3, Width = 200 };
            grpDet.Controls.Add(txtEquipSerial);

            y += hGap;
            grpDet.Controls.Add(new Label { Text = "Login PPPoE:", Left = lblX, Top = y, AutoSize = true });
            txtEquipLogin = new TextBox { Left = txtX, Top = y - 3, Width = 200 };
            grpDet.Controls.Add(txtEquipLogin);

            y += hGap;
            grpDet.Controls.Add(new Label { Text = "Senha PPPoE:", Left = lblX, Top = y, AutoSize = true });
            txtEquipSenha = new TextBox { Left = txtX, Top = y - 3, Width = 200 };
            grpDet.Controls.Add(txtEquipSenha);

            y += hGap;
            grpDet.Controls.Add(new Label { Text = "Observações:", Left = lblX, Top = y, AutoSize = true });
            txtEquipObs = new TextBox
            {
                Left = txtX,
                Top = y - 3,
                Width = 200,
                Height = 100,
                Multiline = true
            };
            grpDet.Controls.Add(txtEquipObs);

            btnEquipNovo = new Button
            {
                Text = "Novo",
                Left = 540,
                Top = 450,
                Width = 90
            };
            btnEquipNovo.Click += BtnEquipNovo_Click;

            btnEquipSalvar = new Button
            {
                Text = "Salvar",
                Left = 640,
                Top = 450,
                Width = 90
            };
            btnEquipSalvar.Click += BtnEquipSalvar_Click;

            btnEquipExcluir = new Button
            {
                Text = "Excluir",
                Left = 740,
                Top = 450,
                Width = 90
            };
            btnEquipExcluir.Click += BtnEquipExcluir_Click;

            tabEquipamentos.Controls.Add(lblTitulo);
            tabEquipamentos.Controls.Add(dgvEquipamentos);
            tabEquipamentos.Controls.Add(grpDet);
            tabEquipamentos.Controls.Add(btnEquipNovo);
            tabEquipamentos.Controls.Add(btnEquipSalvar);
            tabEquipamentos.Controls.Add(btnEquipExcluir);
        }

        private void ConfigurarGridEquipamentos()
        {
            dgvEquipamentos.Columns.Clear();

            dgvEquipamentos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "EquipId",
                HeaderText = "ID",
                Name = "EquipId",
                Width = 50
            });

            dgvEquipamentos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Tipo",
                HeaderText = "Tipo",
                Width = 120
            });

            dgvEquipamentos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Modelo",
                HeaderText = "Modelo",
                Width = 150
            });

            dgvEquipamentos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SerialNumber",
                HeaderText = "Serial",
                Width = 150
            });
        }

        // ============================
        // HISTÓRICO (placeholder)
        // ============================
        private void ConfigurarTabHistorico()
        {
            var lbl = new Label
            {
                Text = "Histórico de atendimentos (em construção - módulo 3)",
                Left = 10,
                Top = 10,
                AutoSize = true
            };

            tabHistorico.Controls.Add(lbl);
        }

        // ============================
        // EDITAR CLIENTE (placeholder)
        // ============================
        private void ConfigurarTabEditar()
        {
            var lbl = new Label
            {
                Text = "Edição de dados do cliente (em construção - módulo 2)",
                Left = 10,
                Top = 10,
                AutoSize = true
            };

            tabEditar.Controls.Add(lbl);
        }

        // ============================
        // CARREGAR CLIENTE
        // ============================
        private void BtnCarregar_Click(object? sender, EventArgs e)
        {
            if (!long.TryParse(txtClienteIdBusca.Text, out long clienteId))
            {
                MessageBox.Show("Informe um ClienteId válido.");
                return;
            }

            CarregarCliente(clienteId);
        }

        private void CarregarCliente(long clienteId)
        {
            try
            {
                using var conn = _db.GetConnection();
                conn.Open();

                // Dados do cliente
                using (var cmdCli = new SqlCommand(@"
                    SELECT Nome, Email, Telefone, Status, CriadoEm
                      FROM Clientes
                     WHERE ClienteId = @Id;
                ", conn))
                {
                    cmdCli.Parameters.AddWithValue("@Id", clienteId);
                    using var reader = cmdCli.ExecuteReader();
                    if (!reader.Read())
                    {
                        MessageBox.Show("Cliente não encontrado.");
                        return;
                    }

                    _clienteIdAtual = clienteId;
                    _nomeClienteAtual = reader.IsDBNull(0) ? "-" : reader.GetString(0);

                    string email = reader.IsDBNull(1) ? "-" : reader.GetString(1);
                    string telefone = reader.IsDBNull(2) ? "-" : reader.GetString(2);
                    bool status = reader.GetBoolean(3);
                    DateTime criadoEm = reader.GetDateTime(4);

                    lblNome.Text = $"Nome: {_nomeClienteAtual}";
                    lblEmail.Text = $"Email: {email}";
                    lblTelefone.Text = $"Telefone: {telefone}";
                    lblStatus.Text = "Status: " + (status ? "Ativo" : "Inativo");
                    lblCriadoEm.Text = $"Criado em: {criadoEm:dd/MM/yyyy HH:mm}";
                }

                // Assinaturas
                using (var cmdAss = new SqlCommand(@"
                    SELECT a.AssinaturaId,
                           p.Nome AS Plano,
                           a.StatusId,
                           a.DataInicio,
                           a.DataFim,
                           a.DiaVencimento
                      FROM Assinaturas a
                      JOIN Planos p ON p.PlanoId = a.PlanoId
                     WHERE a.ClienteId = @Id
                     ORDER BY a.DataInicio DESC;
                ", conn))
                {
                    cmdAss.Parameters.AddWithValue("@Id", clienteId);
                    using var da = new SqlDataAdapter(cmdAss);
                    var dt = new System.Data.DataTable();
                    da.Fill(dt);
                    dgvAssinaturas.DataSource = dt;
                }

                // Faturas
                using (var cmdFat = new SqlCommand(@"
                    SELECT f.FaturaId,
                           f.Competencia,
                           f.Vencimento,
                           f.Valor,
                           f.StatusId
                      FROM Faturas f
                      JOIN Assinaturas a ON a.AssinaturaId = f.AssinaturaId
                     WHERE a.ClienteId = @Id
                     ORDER BY f.Vencimento DESC;
                ", conn))
                {
                    cmdFat.Parameters.AddWithValue("@Id", clienteId);
                    using var da = new SqlDataAdapter(cmdFat);
                    var dt = new System.Data.DataTable();
                    da.Fill(dt);
                    dgvFaturas.DataSource = dt;
                }

                // Tickets
                using (var cmdTic = new SqlCommand(@"
                    SELECT TicketId,
                           Titulo,
                           StatusId,
                           Prioridade,
                           CriadoEm,
                           ResolvidoEm
                      FROM Tickets
                     WHERE ClienteId = @Id
                     ORDER BY CriadoEm DESC;
                ", conn))
                {
                    cmdTic.Parameters.AddWithValue("@Id", clienteId);
                    using var da = new SqlDataAdapter(cmdTic);
                    var dt = new System.Data.DataTable();
                    da.Fill(dt);
                    dgvTickets.DataSource = dt;
                }

                // Equipamentos
                CarregarEquipamentos(clienteId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados do cliente: " + ex.Message);
            }
        }

        // ============================
        // EQUIPAMENTOS - LÓGICA
        // ============================
        private void CarregarEquipamentos(long clienteId)
        {
            try
            {
                _equipamentosAtual = _equipService.GetEquipmentsByClient(clienteId);
                dgvEquipamentos.DataSource = null;
                dgvEquipamentos.DataSource = _equipamentosAtual;
                _equipSelecionadoId = null;
                LimparCamposEquip();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar equipamentos: " + ex.Message);
            }
        }

        private void LimparCamposEquip()
        {
            txtEquipTipo.Text = "";
            txtEquipModelo.Text = "";
            txtEquipSerial.Text = "";
            txtEquipLogin.Text = "";
            txtEquipSenha.Text = "";
            txtEquipObs.Text = "";
        }

        private void DgvEquipamentos_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvEquipamentos.CurrentRow == null)
                return;

            int index = dgvEquipamentos.CurrentRow.Index;
            if (index < 0 || index >= _equipamentosAtual.Count)
                return;

            var eq = _equipamentosAtual[index];
            _equipSelecionadoId = eq.EquipId;

            txtEquipTipo.Text = eq.Tipo ?? "";
            txtEquipModelo.Text = eq.Modelo ?? "";
            txtEquipSerial.Text = eq.SerialNumber ?? "";
            txtEquipLogin.Text = eq.LoginPPPoE ?? "";
            txtEquipSenha.Text = eq.SenhaPPPoE ?? "";
            txtEquipObs.Text = eq.Observacoes ?? "";
        }

        private void BtnEquipNovo_Click(object? sender, EventArgs e)
        {
            _equipSelecionadoId = null;
            LimparCamposEquip();
        }

        private void BtnEquipSalvar_Click(object? sender, EventArgs e)
        {
            if (!_clienteIdAtual.HasValue)
            {
                MessageBox.Show("Carregue um cliente primeiro.");
                return;
            }

            var equip = new EquipamentoCliente
            {
                ClienteId = _clienteIdAtual.Value,
                Tipo = txtEquipTipo.Text.Trim(),
                Modelo = txtEquipModelo.Text.Trim(),
                SerialNumber = txtEquipSerial.Text.Trim(),
                LoginPPPoE = txtEquipLogin.Text.Trim(),
                SenhaPPPoE = txtEquipSenha.Text.Trim(),
                Observacoes = txtEquipObs.Text.Trim()
            };

            try
            {
                if (_equipSelecionadoId.HasValue)
                {
                    equip.EquipId = _equipSelecionadoId.Value;
                    _equipService.UpdateEquipment(equip);
                    MessageBox.Show("Equipamento atualizado com sucesso.");
                }
                else
                {
                    long novo = _equipService.AddEquipment(equip);
                    _equipSelecionadoId = novo;
                    MessageBox.Show("Equipamento cadastrado com sucesso.");
                }

                CarregarEquipamentos(_clienteIdAtual.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar equipamento: " + ex.Message);
            }
        }

        private void BtnEquipExcluir_Click(object? sender, EventArgs e)
        {
            if (!_equipSelecionadoId.HasValue)
            {
                MessageBox.Show("Selecione um equipamento para excluir.");
                return;
            }

            if (MessageBox.Show("Confirma excluir este equipamento?", "Confirmação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _equipService.DeleteEquipment(_equipSelecionadoId.Value);
                MessageBox.Show("Equipamento removido.");

                if (_clienteIdAtual.HasValue)
                    CarregarEquipamentos(_clienteIdAtual.Value);

                _equipSelecionadoId = null;
                LimparCamposEquip();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir equipamento: " + ex.Message);
            }
        }

        // ============================
        // ABRIR TICKET
        // ============================
        private void BtnAbrirTicket_Click(object? sender, EventArgs e)
        {
            if (!_clienteIdAtual.HasValue)
            {
                MessageBox.Show("Carregue um cliente primeiro.");
                return;
            }

            using var dlg = new AbrirTicketClienteDialog(_db, _clienteIdAtual.Value, _nomeClienteAtual);
            if (dlg.ShowDialog(this) == DialogResult.OK && _clienteIdAtual.HasValue)
            {
                CarregarCliente(_clienteIdAtual.Value);
            }
        }
    }

    // =========================================================
    // Dialog para abrir ticket direto do Cliente360
    // =========================================================
    public class AbrirTicketClienteDialog : Form
    {
        private readonly DbService _db;
        private readonly long _clienteId;
        private readonly string _nomeCliente;

        private ComboBox cboTipoProblema = null!;
        private ComboBox cboPrioridade = null!;
        private TextBox txtTituloOutro = null!;
        private TextBox txtDescricao = null!;
        private Button btnCriar = null!;
        private Button btnCancelar = null!;

        public AbrirTicketClienteDialog(DbService db, long clienteId, string nomeCliente)
        {
            _db = db;
            _clienteId = clienteId;
            _nomeCliente = nomeCliente;

            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = $"Novo ticket - Cliente #{_clienteId} - {_nomeCliente}";
            Width = 550;
            Height = 350;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            FormBorderStyle = FormBorderStyle.FixedDialog;

            var lblTipo = new Label
            {
                Text = "Tipo de problema:",
                Left = 15,
                Top = 20,
                AutoSize = true
            };

            cboTipoProblema = new ComboBox
            {
                Left = 150,
                Top = 15,
                Width = 350,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboTipoProblema.Items.AddRange(new object[]
            {
                "Sem conexão",
                "Internet lenta",
                "Oscilação de sinal",
                "Wi-Fi caindo / roteador travando",
                "ONU apagada",
                "Erro em fatura / cobrança",
                "Dúvida sobre plano",
                "Alteração de plano",
                "Instalação / ativação",
                "Cancelamento",
                "Outro (digitar)"
            });
            cboTipoProblema.SelectedIndexChanged += (s, e) => AtualizarCampoTituloOutro();
            cboTipoProblema.SelectedIndex = 0;

            var lblTituloOutro = new Label
            {
                Text = "Título (se outro):",
                Left = 15,
                Top = 55,
                AutoSize = true
            };

            txtTituloOutro = new TextBox
            {
                Left = 150,
                Top = 50,
                Width = 350
            };

            var lblPrioridade = new Label
            {
                Text = "Prioridade:",
                Left = 15,
                Top = 85,
                AutoSize = true
            };

            cboPrioridade = new ComboBox
            {
                Left = 150,
                Top = 80,
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboPrioridade.Items.AddRange(new object[]
            {
                "Alta",
                "Média",
                "Baixa"
            });
            cboPrioridade.SelectedIndex = 1;

            var lblDescricao = new Label
            {
                Text = "Descrição detalhada:",
                Left = 15,
                Top = 115,
                AutoSize = true
            };

            txtDescricao = new TextBox
            {
                Left = 15,
                Top = 135,
                Width = 485,
                Height = 110,
                Multiline = true
            };

            btnCriar = new Button
            {
                Text = "Criar ticket",
                Left = 300,
                Top = 260,
                Width = 100
            };
            btnCriar.Click += BtnCriar_Click;

            btnCancelar = new Button
            {
                Text = "Cancelar",
                Left = 400,
                Top = 260,
                Width = 100
            };
            btnCancelar.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            Controls.Add(lblTipo);
            Controls.Add(cboTipoProblema);
            Controls.Add(lblTituloOutro);
            Controls.Add(txtTituloOutro);
            Controls.Add(lblPrioridade);
            Controls.Add(cboPrioridade);
            Controls.Add(lblDescricao);
            Controls.Add(txtDescricao);
            Controls.Add(btnCriar);
            Controls.Add(btnCancelar);

            AtualizarCampoTituloOutro();
        }

        private void AtualizarCampoTituloOutro()
        {
            bool ehOutro = cboTipoProblema.SelectedItem?.ToString() == "Outro (digitar)";

            txtTituloOutro.Enabled = ehOutro;
            txtTituloOutro.ReadOnly = !ehOutro;

            if (!ehOutro)
                txtTituloOutro.Text = "";
        }

        private void BtnCriar_Click(object? sender, EventArgs e)
        {
            string tipo = cboTipoProblema.SelectedItem?.ToString() ?? "";
            string titulo = tipo == "Outro (digitar)" ? txtTituloOutro.Text.Trim() : tipo;

            if (string.IsNullOrWhiteSpace(titulo))
            {
                MessageBox.Show("Informe o título do problema.");
                return;
            }

            byte prioridade = (byte)(cboPrioridade.SelectedIndex + 1);

            try
            {
                var ticketService = new TicketService(_db);

                var ticket = new Ticket
                {
                    ClienteId = (int)_clienteId,
                    Titulo = titulo,
                    Descricao = txtDescricao.Text.Trim(),
                    StatusId = 1,
                    Prioridade = prioridade,
                    Origem = "DESKTOP",
                    UsuarioResponsavelId = null
                };

                int novoId = ticketService.CriarTicket(ticket);

                MessageBox.Show($"Ticket #{novoId} criado com sucesso!");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao criar ticket: " + ex.Message);
            }
        }
    }
}
