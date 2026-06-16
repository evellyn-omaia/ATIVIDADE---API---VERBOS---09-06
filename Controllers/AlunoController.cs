using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Atividade_API._09._06.models;

namespace Atividade_API._09._06.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AlunoController : ControllerBase
    {
        private static List<Aluno> alunos = new List<Aluno> {
            new Aluno { Id = 1, Nome = "João", Nota = 9.5 },
            new Aluno { Id = 2, Nome = "Maria", Nota = 8.0 },
            new Aluno { Id = 3, Nome = "Pedro", Nota = 7.5 }
        };

        [HttpGet("lista-de-alunos")]
        public IActionResult ListadeAlunos()
        {
            return Ok(alunos);
        }

        [HttpGet("{id}")]
        public IActionResult buscarAluno(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);
            if (aluno == null)
            {
                return NotFound();
            }
            return Ok(aluno);
        }

        [HttpPost("Adicionar-aluno")]
        public IActionResult CadastrarAluno(Aluno novoAluno)
        {
            alunos.Add(novoAluno);
            return Ok(alunos);
        }

        [HttpPut("Atualizar-aluno/{id}")]
        public IActionResult AtualizarAluno(int id, Aluno alunoAtualizado)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);
            if (aluno == null)
            {
                return NotFound("Aluno não encontrado.");
            }
            aluno.Nome = alunoAtualizado.Nome;
            aluno.Nota = alunoAtualizado.Nota;
            return Ok(aluno);
        }

        [HttpDelete("Deletar-aluno/{id}")]
        public IActionResult DeletarAluno(int id)
        {
            var aluno = alunos.FirstOrDefault(a => a.Id == id);

            if (aluno == null)
            {
                return NotFound("Aluno não encontrado.");
            }

            alunos.Remove(aluno);
            return NoContent();
        }


        
    }
}