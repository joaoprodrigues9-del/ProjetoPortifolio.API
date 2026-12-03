using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoPortifolio.API.Data;
using ProjetoPortifolio.API.Models;

namespace ProjetoPortifolio.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjetosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProjetosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Projetos>>> GetProjetos()
        {
            return await _context.Projetos.ToListAsync();
        }
        [HttpPost]
        public async Task<ActionResult<Projetos>> PostProjetos(Projetos projetos)
        {
            _context.Projetos.Add(projetos);
            await _context.SaveChangesAsync();
            return Ok("Projeto Cadastrado com sucesso.");
        }
        [HttpPut]
        public async Task<ActionResult<Projetos>> AlterarProjetos(int id, Projetos projetos)
        {
            var projetosAtual = await _context.Projetos.FindAsync(id);
            if (projetosAtual == null)
            {
                return NotFound();
            }
            projetosAtual.Titulo = projetos.Titulo;
            projetosAtual.alunoResponsavel = projetos.alunoResponsavel;
            projetosAtual.Turma = projetos.Turma;
            projetosAtual.Descricao = projetos.Descricao;
            projetosAtual.tecUtilizadas = projetos.tecUtilizadas;

            await _context.SaveChangesAsync();

            return Ok("Projeto editado com sucesso.");
        }
        [HttpDelete]
        public async Task<ActionResult<Projetos>> DeleteProjeto(int id)
        {
            var projetos = await _context.Projetos.FindAsync(id);
            if (projetos == null)
            {
                return NotFound();
            }

            _context.Projetos.Remove(projetos);
            await _context.SaveChangesAsync();

            return Ok("Projeto Deletado com sucesso.");
        }
    }
}

