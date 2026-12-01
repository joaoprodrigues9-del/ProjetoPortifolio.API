using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoPortifolio.API.Data;
using ProjetoPortifolio.API.Models;

namespace ProjetoPortifolio.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(Usuario cadastrar)
        {
            var novaUsuario = new Usuario
            {
                nomeExibicao = cadastrar.nomeExibicao,
                Nome = cadastrar.Nome,
                Senha = cadastrar.Senha
            };

            _context.Usuario.Add(novaUsuario);
            await _context.SaveChangesAsync();

            return Ok("Usuário registrado com sucesso.");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(Usuario login)
        {
            var usuario = await _context.Usuario.FirstOrDefaultAsync(u => u.nomeExibicao == login.nomeExibicao && u.Senha == login.Senha);

            if (usuario == null) 
            {
                return NotFound("Credenciais inválidas.");
            }

            return Ok(new { Nome = usuario.nomeExibicao });
        }
    }
}
