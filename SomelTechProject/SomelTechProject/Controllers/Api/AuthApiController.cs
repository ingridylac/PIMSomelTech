using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SomelTechProject.Data;
using SomelTechProject.ViewModels.Api;

namespace SomelTechProject.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthApiController : ControllerBase
    {
        private readonly SomelTechContext _ctx;

        public AuthApiController(SomelTechContext ctx)
        {
            _ctx = ctx;
        }

        private static byte[] HashPassword(string plain)
        {
            using var sha = SHA256.Create();
            return sha.ComputeHash(Encoding.UTF8.GetBytes(plain));
        }

        private static bool HashEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null) return false;
            if (a.Length != b.Length) return false;
            var diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }

        // POST: api/authapi/login
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Senha))
                return BadRequest("E-mail e senha são obrigatórios.");

            var user = await _ctx.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == req.Email && u.Ativo);

            if (user == null || !HashEquals(user.SenhaHash, HashPassword(req.Senha)))
                return Unauthorized("Credenciais inválidas.");

            var resp = new LoginResponse
            {
                UsuarioId = user.UsuarioId,
                ClienteId = user.ClienteId,
                Nome = user.Nome,
                Email = user.Email,
                Perfil = user.Perfil
            };

            return Ok(resp);
        }
    }
}
