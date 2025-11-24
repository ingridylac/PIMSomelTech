using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using SomelTechDesktop.Services;

namespace SomelTechDesktop.Views
{
    public class LoginForm : Form
    {
        private readonly DbService _db;

        private TextBox txtEmail = null!;
        private TextBox txtSenha = null!;
        private Button btnEntrar = null!;
        private Label lblStatus = null!;

        public LoginForm(DbService db)
        {
            _db = db;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Login - SomelTech Desktop";
            this.Width = 400;
            this.Height = 250;
            this.StartPosition = FormStartPosition.CenterScreen;

            var lblTitulo = new Label
            {
                Text = "SomelTech - Acesso Administrativo",
                AutoSize = true,
                Left = 40,
                Top = 20
            };

            var lblEmail = new Label
            {
                Text = "Email:",
                Left = 40,
                Top = 60,
                Width = 80
            };

            txtEmail = new TextBox
            {
                Left = 120,
                Top = 55,
                Width = 200
            };

            var lblSenha = new Label
            {
                Text = "Senha:",
                Left = 40,
                Top = 95,
                Width = 80
            };

            txtSenha = new TextBox
            {
                Left = 120,
                Top = 90,
                Width = 200,
                PasswordChar = '*'
            };

            btnEntrar = new Button
            {
                Text = "Entrar",
                Left = 120,
                Top = 130,
                Width = 100
            };
            btnEntrar.Click += BtnEntrar_Click;

            lblStatus = new Label
            {
                Text = "",
                Left = 40,
                Top = 170,
                Width = 300,
                ForeColor = System.Drawing.Color.Red
            };

            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);
            this.Controls.Add(lblSenha);
            this.Controls.Add(txtSenha);
            this.Controls.Add(btnEntrar);
            this.Controls.Add(lblStatus);
        }

        private void BtnEntrar_Click(object? sender, EventArgs e)
        {
            var email = txtEmail.Text.Trim();
            var senha = txtSenha.Text.Trim();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            {
                lblStatus.Text = "Informe email e senha.";
                return;
            }

            try
            {
                using var conn = _db.GetConnection();
                conn.Open();

                using var cmd = new SqlCommand(@"
                    SELECT UsuarioId,
                           Nome,
                           Email,
                           Perfil AS Cargo,  -- Perfil ('ADMIN','SUPORTE','CLIENTE')
                           Ativo
                      FROM Usuarios
                     WHERE Email = @Email
                       AND SenhaHash = HASHBYTES('SHA2_256', CONVERT(VARCHAR(50), @Senha));
                ", conn);

                cmd.Parameters.AddWithValue("@Email", email);

                // Força o parâmetro @Senha a ser VARCHAR (compatível com HASHBYTES anterior)
                var paramSenha = cmd.Parameters.Add("@Senha", System.Data.SqlDbType.VarChar, 50);
                paramSenha.Value = senha;

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    bool ativo = reader.GetBoolean(4);
                    if (!ativo)
                    {
                        lblStatus.Text = "Usuário inativo.";
                        return;
                    }

                    // UsuarioId é BIGINT no banco → GetInt64
                    long usuarioIdLong = reader.GetInt64(0);
                    int usuarioId = (int)usuarioIdLong;

                    string nome = reader.GetString(1);
                    string cargo = reader.GetString(3); // vem de Perfil AS Cargo

                    this.Hide();
                    var main = new MainMenuForm(_db, usuarioId, nome, cargo);
                    main.FormClosed += (s, args) => this.Close();
                    main.Show();
                }
                else
                {
                    lblStatus.Text = "Usuário ou senha inválidos.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar no banco: " + ex.Message);
            }
        }
    }
}
