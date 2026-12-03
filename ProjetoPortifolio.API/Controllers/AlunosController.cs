using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoPortifolio.API.Data;
using ProjetoPortifolio.API.Models;

namespace ProjetoPortifolio.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlunosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AlunosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Aluno>>> GetAlunos()
        {
            return await _context.Aluno.ToListAsync();
        }
        [HttpPost]
        public async Task<ActionResult<Aluno>> PostAluno(Aluno aluno)
        {
            _context.Aluno.Add(aluno);
            await _context.SaveChangesAsync();
            return Ok("Aluno Cadastrado com sucesso.");
        }
        [HttpPut]
        public async Task<ActionResult<Aluno>> AlterarAluno(int id, Aluno aluno)
        {
            var alunoAtual = await _context.Aluno.FindAsync(id);
            if (alunoAtual == null)
            {
                return NotFound();
            }
            alunoAtual.Nome = aluno.Nome;
            alunoAtual.Turma = aluno.Turma;
            alunoAtual.sobreMim = aluno.sobreMim;
            alunoAtual.areasEexperiencia = aluno.areasEexperiencia;
            alunoAtual.Tecnologias = aluno.Tecnologias;
            alunoAtual.Certificados = aluno.Certificados;
            alunoAtual.ferramentasConhecidas = aluno.ferramentasConhecidas;

            await _context.SaveChangesAsync();

            return Ok("Aluno editado com sucesso.");
        }
        [HttpDelete]
        public async Task<ActionResult<Aluno>> DeleteAluno(int id)
        {
            var aluno = await _context.Aluno.FindAsync(id);
            if (aluno == null)
            {
                return NotFound();
            }

            _context.Aluno.Remove(aluno);
            await _context.SaveChangesAsync();

            return Ok("Aluno Deletado com sucesso.");
        }
    }
}

