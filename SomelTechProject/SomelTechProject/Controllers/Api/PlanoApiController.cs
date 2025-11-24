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
    public class PlanoApiController : ControllerBase
    {
        private readonly SomelTechContext _ctx;

        public PlanoApiController(SomelTechContext ctx)
        {
            _ctx = ctx;
        }

        // GET: api/planoapi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PlanoResponse>>> GetPlanos()
        {
            var planos = await _ctx.Planos
                .AsNoTracking()
                .Include(p => p.PlanType)
                .Where(p => p.Ativo)
                .OrderBy(p => p.PlanType!.Name)
                .ThenBy(p => p.PrecoMensal)
                .ToListAsync();

            var resp = planos.Select(p => new PlanoResponse
            {
                PlanoId = p.PlanoId,
                Nome = p.Nome,
                Tipo = p.PlanType?.Name ?? "",
                PrecoMensal = p.PrecoMensal,
                Ativo = p.Ativo
            });

            return Ok(resp);
        }
    }
}
