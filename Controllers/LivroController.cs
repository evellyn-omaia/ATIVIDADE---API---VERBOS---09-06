using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc;
using Atividade_API._09._06.models;

namespace Atividade_API._09._06.Controllers
{
    public class LivroController : ControllerBase
    {
        private static List<Livro> livros = new List<Livro>();

        [HttpGet("Lista-livros")]
        public IActionResult ObterTodosLivros()
        {
            return Ok(livros);
        }

        [HttpPost("Adicionar-livro")]
        public IActionResult AdicionarLivro([FromBody] Livro livro)
        {
            livros.Add(livro);
            return CreatedAtAction(nameof(ObterTodosLivros), new { id = livro.Id }, livro);
        }


        [HttpPut("Atualizar-livro/{id}")]
        public IActionResult AtualizarLivro(int id, Livro livroAtualizado)  
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);
            if (livro == null)
            {
                return NotFound("Livro não encontrado.");
            }
            livro.Titulo = livroAtualizado.Titulo;
            livro.Autor = livroAtualizado.Autor;
            return NoContent();
        }

            [HttpDelete("Deletar-livro/{id}")]  
        public IActionResult DeletarLivro(int id)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);
            if (livro == null)
            {
                return NotFound("Livro não encontrado.");
            }
            livros.Remove(livro);
            return NoContent();
        }

    }
}