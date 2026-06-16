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
    public class JogosController : ControllerBase
    {

        private static List<Jogos> jogos = new List<Jogos> {
                    new Jogos { Id = 1, Nome = "The Legend of Zelda: Breath of the Wild", Plataforma = "Nintendo Switch", Genero = "Ação/Aventura" },
                    new Jogos { Id = 2, Nome = "God of War", Plataforma = "PlayStation 4", Genero = "Ação/Aventura" },
                    new Jogos { Id = 3, Nome = "Red Dead Redemption 2", Plataforma = "PlayStation 4, Xbox One, PC", Genero = "Ação/Aventura" },
                    new Jogos { Id = 4, Nome = "Minecraft", Plataforma = "Multiplataforma", Genero = "Sandbox" },
                    new Jogos { Id = 5, Nome = "Fortnite", Plataforma = "Multiplataforma", Genero = "Battle Royale" }
                };

        [HttpGet("lista-de-jogos")]
        public IActionResult ListadeJogos()
        {
            return Ok(jogos);
        }
        [HttpPost("Adicionar-jogo")]
        public IActionResult CadastrarJogos(Jogos novoJogo)
        {
            jogos.Add(novoJogo);
            return Ok(jogos);
        }

        [HttpPut("Atualizar-jogo/{id}")]
        public IActionResult AtualizarJogos(int id, Jogos jogoAtualizado)
        {
            var jogo = jogos.FirstOrDefault(j => j.Id == id);
            if (jogo == null)
            {
                return NotFound("Jogo não encontrado.");
            }
            jogo.Nome = jogoAtualizado.Nome;
            jogo.Plataforma = jogoAtualizado.Plataforma;
            jogo.Genero = jogoAtualizado.Genero;
            return Ok(jogo);
        }

        [HttpDelete("Deletar-jogo/{id}")]
        public IActionResult DeletarJogos(int id)
        {
            var jogo = jogos.FirstOrDefault(j => j.Id == id);
            if (jogo == null)
            {
                return NotFound("Jogo não encontrado.");
            }
            jogos.Remove(jogo);
            return NoContent();
        }
    }
}