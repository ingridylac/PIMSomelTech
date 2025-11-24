using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SomelTechProject.Data;
using SomelTechProject.ViewModels.Api;

namespace SomelTechProject.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteApiController : ControllerBase
    {
        private readonly SomelTechContext _ctx;

        public ClienteApiController(SomelTechContext ctx)
        {
            _ctx = ctx;
        }

        // GET: api/clienteapi/{clienteId}/dashboard
        [HttpGet("{clienteId:long}/dashboard")]
        public async Task<ActionResult<ClienteDashboardResponse>> GetDashboard(long clienteId)
        {
            var cliente = await _ctx.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.ClienteId == clienteId);

            if (cliente == null)
                return NotFound("Cliente não encontrado.");

            var assinaturas = await _ctx.Assinaturas
                .AsNoTracking()
                .Include(a => a.Plano).ThenInclude(p => p.PlanType)
                .Include(a => a.Status)
                .Where(a => a.ClienteId == clienteId)
                .OrderByDescending(a => a.AssinaturaId)
                .ToListAsync();

            var faturas = await _ctx.Faturas
                .AsNoTracking()
                .Include(f => f.Status)
                .Include(f => f.Assinatura).ThenInclude(a => a.Plano)
                .Where(f => f.Assinatura!.ClienteId == clienteId)
                .OrderByDescending(f => f.Vencimento)
                .Take(10)
                .ToListAsync();

            var resp = new ClienteDashboardResponse
            {
                ClienteId = cliente.ClienteId,
                Nome = cliente.Nome,
                Email = cliente.Email,
                Telefone = cliente.Telefone,
                Assinaturas = assinaturas.Select(a => new AssinaturaResumo
                {
                    AssinaturaId = a.AssinaturaId,
                    PlanoNome = a.Plano?.Nome ?? "",
                    TipoPlano = a.Plano?.PlanType?.Name ?? "",
                    Status = a.Status?.Name ?? "",
                    DiaVencimento = a.DiaVencimento
                }).ToList(),
                FaturasRecentes = faturas.Select(f => new FaturaResumo
                {
                    FaturaId = f.FaturaId,
                    Competencia = f.Competencia,
                    Vencimento = f.Vencimento,
                    Valor = f.Valor,
                    Status = f.Status?.Name ?? ""
                }).ToList()
            };

            return Ok(resp);
        }
    }
}
