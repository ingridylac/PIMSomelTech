using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SomelTechProject.Data;
using SomelTechProject.Models;
using SomelTechProject.Services;
using SomelTechProject.ViewModels.Api;

namespace SomelTechProject.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class SupportApiController : ControllerBase
    {
        private readonly SomelTechContext _ctx;
        private readonly IIAService _ia;

        public SupportApiController(SomelTechContext ctx, IIAService ia)
        {
            _ctx = ctx;
            _ia = ia;
        }

        // POST: api/supportapi/chat
        [HttpPost("chat")]
        public async Task<ActionResult<ChatResponse>> Chat([FromBody] ChatRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Mensagem))
                return BadRequest("Mensagem obrigatória.");

            // agora é long? (pode ser null)
            long? clienteId = req.ClienteId;

            // ============================
            // 1) Criar ou recuperar sessão
            // ============================
            IASessao sessao;

            if (!req.SessaoId.HasValue || req.SessaoId.Value <= 0)
            {
                // nova sessão
                sessao = new IASessao
                {
                    // ClienteId pode ser null, sem ternário com null em long
                    ClienteId = clienteId,
                    Origem = "API",
                    CriadoEm = DateTime.UtcNow
                };

                _ctx.IASessoes.Add(sessao);
                await _ctx.SaveChangesAsync();
            }
            else
            {
                // tentar recuperar sessão existente
                sessao = await _ctx.IASessoes.FindAsync(req.SessaoId.Value);

                if (sessao == null)
                {
                    // se não existir, cria uma nova
                    sessao = new IASessao
                    {
                        ClienteId = clienteId,
                        Origem = "API",
                        CriadoEm = DateTime.UtcNow
                    };

                    _ctx.IASessoes.Add(sessao);
                    await _ctx.SaveChangesAsync();
                }
            }

            // ============================
            // 2) Salvar mensagem do usuário
            // ============================
            _ctx.IAMensagens.Add(new IAMensagem
            {
                SessaoId = sessao.SessaoId,
                Papel = "USER",
                Conteudo = req.Mensagem,
                CriadoEm = DateTime.UtcNow
            });
            await _ctx.SaveChangesAsync();

            // ============================
            // 3) Montar histórico da sessão
            // ============================
            var historico = await _ctx.IAMensagens
                .Where(m => m.SessaoId == sessao.SessaoId)
                .OrderBy(m => m.CriadoEm)
                .ToListAsync();

            // ============================
            // 4) Chamar a IA
            // ============================
            string resposta;
            try
            {
                // IMPORTANTE: a assinatura do serviço deve ser:
                // Task<string> ObterRespostaIAAsync(long? clienteId, string pergunta, List<IAMensagem> historico)
                resposta = await _ia.ObterRespostaIAAsync(clienteId, req.Mensagem, historico);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ERRO IA API] " + ex);
                resposta = "Não foi possível obter resposta da IA agora. Tente novamente mais tarde.";
            }

            // ============================
            // 5) Salvar resposta da IA
            // ============================
            _ctx.IAMensagens.Add(new IAMensagem
            {
                SessaoId = sessao.SessaoId,
                Papel = "ASSISTANT",
                Conteudo = resposta,
                CriadoEm = DateTime.UtcNow
            });
            await _ctx.SaveChangesAsync();

            // ============================
            // 6) Retornar para o mobile/desktop
            // ============================
            return Ok(new ChatResponse
            {
                SessaoId = sessao.SessaoId,
                Resposta = resposta
            });
        }
    }
}
