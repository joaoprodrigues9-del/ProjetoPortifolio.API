using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoPortifolio.API.Data;
using ProjetoPortifolio.API.Models;

namespace ProjetoPortifolio.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TurmasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TurmasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Turma>>> GetTurmas()
        {
            return await _context.Turma.ToListAsync();
        }
        [HttpPost]
        public async Task<ActionResult<Turma>> PostTurma(Turma turma)
        {
            _context.Turma.Add(turma);
            await _context.SaveChangesAsync();
            return Ok("Turma Cadastrada com sucesso.");
        }
        [HttpPut]
        public async Task<ActionResult<Turma>> AlterarTurma(int id, Turma turma)
        {
            var turmaAtual = await _context.Turma.FindAsync(id);
            if (turmaAtual == null)
            {
                return NotFound();
            }
            turmaAtual.Nome = turma.Nome;
            turmaAtual.Disciplina = turma.Disciplina;

            await _context.SaveChangesAsync();

            return Ok("Turma editada com sucesso.");
        }
        [HttpDelete]
        public async Task<ActionResult<Turma>> DeleteTurma(int id)
        {
            var turma = await _context.Turma.FindAsync(id);
            if (turma == null)
            {
                return NotFound();
            }

            _context.Turma.Remove(turma);
            await _context.SaveChangesAsync();

            return Ok("Turma Deletada com sucesso.");
        }
    }
}

