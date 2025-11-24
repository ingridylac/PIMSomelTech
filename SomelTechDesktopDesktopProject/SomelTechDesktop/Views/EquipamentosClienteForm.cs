using System;
using System.Linq;
using System.Windows.Forms;
using SomelTechDesktop.Models;
using SomelTechDesktop.Services;

namespace SomelTechDesktop.Views
{
    public class EquipamentosClienteForm : Form
    {
        private readonly EquipmentService _equipService;

        private TextBox txtClienteId = null!;
        private Button btnBuscar = null!;
        private Button btnLimpar = null!;

        private DataGridView dgvEquip = null!;

        private TextBox txtTipo = null!;
        private TextBox txtModelo = null!;
        private TextBox txtSerial = null!;
        private TextBox txtLogin = null!;
        private TextBox txtSenha = null!;
        private TextBox txtObs = null!;

        private Button btnNovo = null!;
        private Button btnSalvar = null!;
        private Button btnExcluir = null!;

        private long? _equipSelecionadoId = null;
        private long? _clienteAtualId = null;

        public EquipamentosClienteForm(DbService db)
        {
            _equipService = new EquipmentService(db);
            InitializeComponent();
        }

        public void CarregarClienteDireto(long clienteId)
        {
            _clienteAtualId = clienteId;
            txtClienteId.Text = clienteId.ToString();
            CarregarEquipamentos(clienteId);
        }

        private void InitializeComponent()
        {
            this.Text = "Equipamentos do Cliente - SomelTech";
            this.Width = 900;
            this.Height = 600;
            this.StartPosition = FormStartPosition.CenterScreen;

            var lblClienteId = new Label
            {
                Text = "Cliente Id:",
                Left = 20,
                Top = 20,
                Width = 70
            };

            txtClienteId = new TextBox
            {
                Left = 95,
                Top = 16,
                Width = 120
            };

            btnBuscar = new Button
            {
                Text = "Buscar",
                Left = 230,
                Top = 15,
                Width = 80
            };
            btnBuscar.Click += BtnBuscar_Click;

            btnLimpar = new Button
            {
                Text = "Limpar",
                Left = 320,
                Top = 15,
                Width = 80
            };
            btnLimpar.Click += BtnLimpar_Click;

            dgvEquip = new DataGridView
            {
                Left = 20,
                Top = 55,
                Width = 520,
                Height = 480,
                ReadOnly = true,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            ConfigurarGrid();
            dgvEquip.SelectionChanged += DgvEquip_SelectionChanged;

            var grpDados = new GroupBox
            {
                Text = "Detalhes",
                Left = 560,
                Top = 20,
                Width = 300,
                Height = 420
            };

            int lblX = 15, txtX = 110, linhaY = 30, saltoY = 35;

            grpDados.Controls.Add(new Label { Text = "Tipo:", Left = lblX, Top = linhaY });
            txtTipo = new TextBox { Left = txtX, Top = linhaY - 3, Width = 160 };
            grpDados.Controls.Add(txtTipo);

            linhaY += saltoY;
            grpDados.Controls.Add(new Label { Text = "Modelo:", Left = lblX, Top = linhaY });
            txtModelo = new TextBox { Left = txtX, Top = linhaY - 3, Width = 160 };
            grpDados.Controls.Add(txtModelo);

            linhaY += saltoY;
            grpDados.Controls.Add(new Label { Text = "Serial:", Left = lblX, Top = linhaY });
            txtSerial = new TextBox { Left = txtX, Top = linhaY - 3, Width = 160 };
            grpDados.Controls.Add(txtSerial);

            linhaY += saltoY;
            grpDados.Controls.Add(new Label { Text = "Login PPPoE:", Left = lblX, Top = linhaY });
            txtLogin = new TextBox { Left = txtX, Top = linhaY - 3, Width = 160 };
            grpDados.Controls.Add(txtLogin);

            linhaY += saltoY;
            grpDados.Controls.Add(new Label { Text = "Senha PPPoE:", Left = lblX, Top = linhaY });
            txtSenha = new TextBox { Left = txtX, Top = linhaY - 3, Width = 160 };
            grpDados.Controls.Add(txtSenha);

            linhaY += saltoY;
            grpDados.Controls.Add(new Label { Text = "Observações:", Left = lblX, Top = linhaY });
            txtObs = new TextBox
            {
                Left = txtX,
                Top = linhaY - 3,
                Width = 160,
                Height = 120,
                Multiline = true
            };
            grpDados.Controls.Add(txtObs);

            btnNovo = new Button
            {
                Text = "Novo",
                Left = 560,
                Top = grpDados.Bottom + 10,
                Width = 90
            };
            btnNovo.Click += BtnNovo_Click;

            btnSalvar = new Button
            {
                Text = "Salvar",
                Left = 660,
                Top = grpDados.Bottom + 10,
                Width = 90
            };
            btnSalvar.Click += BtnSalvar_Click;

            btnExcluir = new Button
            {
                Text = "Excluir",
                Left = 760,
                Top = grpDados.Bottom + 10,
                Width = 90
            };
            btnExcluir.Click += BtnExcluir_Click;

            this.Controls.Add(lblClienteId);
            this.Controls.Add(txtClienteId);
            this.Controls.Add(btnBuscar);
            this.Controls.Add(btnLimpar);
            this.Controls.Add(dgvEquip);
            this.Controls.Add(grpDados);
            this.Controls.Add(btnNovo);
            this.Controls.Add(btnSalvar);
            this.Controls.Add(btnExcluir);
        }

        private void ConfigurarGrid()
        {
            dgvEquip.Columns.Clear();

            dgvEquip.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "EquipId",
                HeaderText = "ID",
                Width = 60
            });

            dgvEquip.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Tipo",
                HeaderText = "Tipo",
                Width = 100
            });

            dgvEquip.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Modelo",
                HeaderText = "Modelo",
                Width = 120
            });

            dgvEquip.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SerialNumber",
                HeaderText = "Serial",
                Width = 120
            });
        }

        private void BtnBuscar_Click(object? sender, EventArgs e)
        {
            if (!long.TryParse(txtClienteId.Text, out var clienteId))
            {
                MessageBox.Show("Cliente inválido.");
                return;
            }

            _clienteAtualId = clienteId;
            CarregarEquipamentos(clienteId);
        }

        private void BtnLimpar_Click(object? sender, EventArgs e)
        {
            txtClienteId.Clear();
            dgvEquip.DataSource = null;
            _equipSelecionadoId = null;
            LimparCampos();
        }

        private void BtnNovo_Click(object? sender, EventArgs e)
        {
            _equipSelecionadoId = null;
            LimparCampos();
        }

        private void BtnSalvar_Click(object? sender, EventArgs e)
        {
            if (!_clienteAtualId.HasValue)
            {
                MessageBox.Show("Busque um cliente primeiro.");
                return;
            }

            var equip = new EquipamentoCliente
            {
                ClienteId = _clienteAtualId.Value,
                Tipo = txtTipo.Text.Trim(),
                Modelo = txtModelo.Text.Trim(),
                SerialNumber = txtSerial.Text.Trim(),
                LoginPPPoE = txtLogin.Text.Trim(),
                SenhaPPPoE = txtSenha.Text.Trim(),
                Observacoes = txtObs.Text.Trim()
            };

            if (_equipSelecionadoId.HasValue)
            {
                equip.EquipId = _equipSelecionadoId.Value;
                _equipService.UpdateEquipment(equip);
                MessageBox.Show("Atualizado com sucesso.");
            }
            else
            {
                long novo = _equipService.AddEquipment(equip);
                _equipSelecionadoId = novo;
                MessageBox.Show("Cadastrado com sucesso.");
            }

            CarregarEquipamentos(_clienteAtualId.Value);
        }

        private void BtnExcluir_Click(object? sender, EventArgs e)
        {
            if (!_equipSelecionadoId.HasValue)
            {
                MessageBox.Show("Selecione um equipamento.");
                return;
            }

            _equipService.DeleteEquipment(_equipSelecionadoId.Value);
            MessageBox.Show("Removido.");

            if (_clienteAtualId.HasValue)
                CarregarEquipamentos(_clienteAtualId.Value);

            _equipSelecionadoId = null;
            LimparCampos();
        }

        private void DgvEquip_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvEquip.CurrentRow == null) return;

            var row = dgvEquip.CurrentRow;

            if (row.Cells["EquipId"].Value == null) return;

            _equipSelecionadoId = Convert.ToInt64(row.Cells["EquipId"].Value);

            txtTipo.Text = row.Cells["Tipo"]?.Value?.ToString() ?? "";
            txtModelo.Text = row.Cells["Modelo"]?.Value?.ToString() ?? "";
            txtSerial.Text = row.Cells["SerialNumber"]?.Value?.ToString() ?? "";

            if (_clienteAtualId.HasValue)
            {
                var eq = _equipService.GetEquipmentsByClient(_clienteAtualId.Value)
                    .FirstOrDefault(x => x.EquipId == _equipSelecionadoId);

                if (eq != null)
                {
                    txtLogin.Text = eq.LoginPPPoE ?? "";
                    txtSenha.Text = eq.SenhaPPPoE ?? "";
                    txtObs.Text = eq.Observacoes ?? "";
                }
            }
        }

        private void CarregarEquipamentos(long clienteId)
        {
            var lista = _equipService.GetEquipmentsByClient(clienteId);

            dgvEquip.DataSource = null;
            dgvEquip.DataSource = lista;
        }

        private void LimparCampos()
        {
            txtTipo.Clear();
            txtModelo.Clear();
            txtSerial.Clear();
            txtLogin.Clear();
            txtSenha.Clear();
            txtObs.Clear();
        }
    }
}
