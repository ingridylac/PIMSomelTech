using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SomelTechProject.Data;
using SomelTechProject.Models;
using SomelTechProject.Services;

namespace SomelTechProject.Controllers
{
    public class SupportController : Controller
    {
        private readonly SomelTechContext _ctx;
        private readonly IIAService _ia;

        public SupportController(
            SomelTechContext ctx,
            IIAService ia)
        {
            _ctx = ctx;
            _ia = ia;
        }

        // =========================================================
        // PÁGINA PRINCIPAL - Chat IA + FAQ
        // =========================================================
        [HttpGet]
        public async Task<IActionResult> Index(string? termo = null, string? tab = null)
        {
            var baseQuery = _ctx.FAQ.AsNoTracking().Where(f => f.Ativa);

            var populares = await baseQuery
                .OrderByDescending(f => f.Ordem)
                .ThenBy(f => f.Categoria)
                .Take(6)
                .ToListAsync();

            var lista = baseQuery;

            if (!string.IsNullOrWhiteSpace(termo))
            {
                lista = lista.Where(f =>
                    f.Pergunta.Contains(termo) || f.Resposta.Contains(termo));
            }

            ViewBag.Populares = populares;
            ViewBag.Termo = termo ?? "";
            ViewBag.Tab = string.IsNullOrWhiteSpace(tab) ? "chat" : tab.ToLower();

            return View(await lista.ToListAsync());
        }

        // =========================================================
        // CHAT IA - Enviar Mensagem
        // =========================================================
        [HttpPost]
        public async Task<IActionResult> EnviarMensagem(long? sessaoId, string mensagem)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(mensagem))
                    return Json(new { sessaoId = sessaoId ?? 0, resposta = "[ERRO SUPORTE] Mensagem vazia." });

                // =====================================================
                // 1) GARANTIR UM CLIENTE VÁLIDO
                // =====================================================
                long clienteId = 0;
                var claim = User?.Claims?.FirstOrDefault(c => c.Type == "clienteId")?.Value;
                long.TryParse(claim, out clienteId);

                if (clienteId <= 0)
                {
                    // tenta pegar qualquer cliente existente
                    var clienteExistente = await _ctx.Clientes
                        .OrderBy(c => c.ClienteId)
                        .FirstOrDefaultAsync();

                    if (clienteExistente != null)
                    {
                        clienteId = clienteExistente.ClienteId;
                    }
                    else
                    {
                        // se não tiver NENHUM cliente, cria um "visitante"
                        var visitante = new Cliente
                        {
                            Nome = "Visitante Chat IA",
                            TipoPessoa = 'F',
                            CpfCnpj = "CHAT-" + Guid.NewGuid().ToString("N").Substring(0, 11),
                            Email = null,
                            Telefone = null,
                            Sexo = null,
                            Status = true,
                            CriadoEm = DateTime.UtcNow
                        };

                        _ctx.Clientes.Add(visitante);
                        await _ctx.SaveChangesAsync();
                        clienteId = visitante.ClienteId;
                    }
                }

                // =====================================================
                // 2) CRIAR OU RECUPERAR A SESSÃO
                // =====================================================
                IASessao sessao;
                if (sessaoId == null || sessaoId <= 0)
                {
                    sessao = new IASessao
                    {
                        ClienteId = clienteId,
                        Origem = "SUPORTE",
                        CriadoEm = DateTime.UtcNow
                    };
                    _ctx.IASessoes.Add(sessao);
                    await _ctx.SaveChangesAsync();
                }
                else
                {
                    sessao = await _ctx.IASessoes.FindAsync(sessaoId.Value)
                             ?? new IASessao
                             {
                                 ClienteId = clienteId,
                                 Origem = "SUPORTE",
                                 CriadoEm = DateTime.UtcNow
                             };

                    if (sessao.SessaoId == 0)
                    {
                        _ctx.IASessoes.Add(sessao);
                        await _ctx.SaveChangesAsync();
                    }
                }

                // =====================================================
                // 3) SALVAR MENSAGEM DO USUÁRIO
                // =====================================================
                _ctx.IAMensagens.Add(new IAMensagem
                {
                    SessaoId = sessao.SessaoId,
                    Papel = "USER",
                    Conteudo = mensagem,
                    CriadoEm = DateTime.UtcNow
                });
                await _ctx.SaveChangesAsync();

                // Histórico para enviar ao modelo
                var historico = await _ctx.IAMensagens
                    .Where(m => m.SessaoId == sessao.SessaoId)
                    .OrderBy(m => m.CriadoEm)
                    .ToListAsync();

                // =====================================================
                // 4) CHAMAR A IA (GEMINI)
                // =====================================================
                string resposta;
                try
                {
                    resposta = await _ia.ObterRespostaIAAsync(clienteId, mensagem, historico);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ERRO IA (inside): " + ex);
                    resposta = "[ERRO IA] " + ex.Message;
                }

                // =====================================================
                // 5) SALVAR RESPOSTA DA IA
                // =====================================================
                _ctx.IAMensagens.Add(new IAMensagem
                {
                    SessaoId = sessao.SessaoId,
                    Papel = "ASSISTANT",
                    Conteudo = resposta,
                    CriadoEm = DateTime.UtcNow
                });
                await _ctx.SaveChangesAsync();

                return Json(new { sessaoId = sessao.SessaoId, resposta });
            }
            catch (Exception ex)
            {
                // Pega a mensagem interna do erro de banco, se existir
                var inner = ex.InnerException?.Message ?? ex.Message;

                Console.WriteLine("ERRO GERAL SUPORTE: " + ex);

                return Json(new
                {
                    sessaoId = sessaoId ?? 0,
                    resposta = "[ERRO SUPORTE] " + inner
                });
            }

        }
    }
}
