using System;
using System.Drawing;
using System.Windows.Forms;
using SomelTechDesktop.Services.Api;

namespace SomelTechDesktop.Views
{
    public class FrmSuporteIA : Form
    {
        private readonly SupportApiClient _api;

        private long? _sessaoId = null;   // guarda a sessão da IA
        private long? _clienteId = null;  // se não tiver login no desktop, pode deixar null

        private TextBox txtChat = null!;
        private TextBox txtMensagem = null!;
        private Button btnEnviar = null!;

        public FrmSuporteIA()
        {
            // 🔴 TROCAR pela URL real do seu projeto Web (porta do SomelTechProject)
            _api = new SupportApiClient("https://localhost:7263");

            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "SomelTech - Suporte IA";
            Width = 800;
            Height = 600;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            // Caixa de chat (histórico)
            txtChat = new TextBox
            {
                Left = 10,
                Top = 10,
                Width = 760,
                Height = 450,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 9),
            };

            // Caixa de mensagem (entrada do usuário)
            txtMensagem = new TextBox
            {
                Left = 10,
                Top = 470,
                Width = 650,
                Height = 60,
                Multiline = true,
                Font = new Font("Segoe UI", 9),
            };

            // Botão Enviar
            btnEnviar = new Button
            {
                Text = "Enviar",
                Left = 670,
                Top = 470,
                Width = 100,
                Height = 60
            };
            btnEnviar.Click += btnEnviar_Click;

            Controls.Add(txtChat);
            Controls.Add(txtMensagem);
            Controls.Add(btnEnviar);
        }

        private async void btnEnviar_Click(object? sender, EventArgs e)
        {
            var texto = txtMensagem.Text.Trim();
            if (string.IsNullOrWhiteSpace(texto))
                return;

            // Mostra mensagem do usuário
            AppendChat("Você", texto);
            txtMensagem.Clear();

            try
            {
                var resp = await _api.EnviarMensagemAsync(_clienteId, _sessaoId, texto);

                if (resp != null)
                {
                    // Atualiza a sessão (para manter o histórico no backend)
                    _sessaoId = resp.SessaoId;

                    // Mostra resposta da IA
                    AppendChat("SomelTech IA", resp.Resposta);
                }
                else
                {
                    AppendChat("SomelTech IA", "Não consegui entender a resposta da API.");
                }
            }
            catch (Exception ex)
            {
                AppendChat("ERRO", ex.Message);
            }
        }

        private void AppendChat(string autor, string mensagem)
        {
            var linha = $"{autor}: {mensagem}";

            if (string.IsNullOrWhiteSpace(txtChat.Text))
            {
                txtChat.Text = linha;
            }
            else
            {
                txtChat.AppendText(Environment.NewLine + Environment.NewLine + linha);
            }
        }
    }
}
