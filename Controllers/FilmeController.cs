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
    public class FilmeController : ControllerBase
    {
        private static List<Filme> filmes = new List<Filme> {
                new Filme { Id = 1, Titulo = "O Poderoso Chefão", Duracao = "2h 55m" },
                new Filme { Id = 2, Titulo = "Forrest Gump", Duracao = "2h 22m" },
                new Filme { Id = 3, Titulo = "A Origem", Duracao = "2h 28m" },
                new Filme { Id = 4, Titulo = "O Senhor dos Anéis: O Retorno do Rei", Duracao = "3h 21m" },
                new Filme { Id = 5, Titulo = "Pulp Fiction", Duracao = "2h 34m" }
            };

        [HttpGet("lista-de-filmes")]
        public IActionResult ListadeFilmes()
        {
            return Ok(filmes);
        }

            [HttpPost("Adicionar-filme")]
            public IActionResult CadastrarFilme(Filme novoFilme)
            {
                filmes.Add(novoFilme);
                return Ok(filmes);
            }

            [HttpPut("Atualizar-filme/{id}")]
            public IActionResult AtualizarFilme(int id, Filme filmeAtualizado)
            {
                var filme = filmes.FirstOrDefault(f => f.Id == id);
                if (filme == null)
                {
                    return NotFound("Filme não encontrado.");
                }
                filme.Titulo = filmeAtualizado.Titulo;
                filme.Duracao = filmeAtualizado.Duracao;
                return Ok(filme);
            }

             [HttpDelete("Deletar-filme/{id}")]
            public IActionResult DeletarFilme(int id)
            {
                var filme = filmes.FirstOrDefault(f => f.Id == id);
                if (filme == null)
                {
                    return NotFound("Filme não encontrado.");
                }
                filmes.Remove(filme);
                return NoContent();
            }



            
    }
}