using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc;
using Atividade_API._09._06.models;

namespace Atividade_API._09._06.Controllers
{
    public class FuncionarioController : ControllerBase
    { 
        private static List<Funcionario> funcionarios = new List<Funcionario>
        {
            new Funcionario { Id = 1, Nome = "João Silva", Salario = 3000.00m },
            new Funcionario { Id = 2, Nome = "Maria Oliveira", Salario = 4500.00m },
            new Funcionario { Id = 3, Nome = "Carlos Pereira", Salario = 2500.00m },
            new Funcionario { Id = 4, Nome = "Ana Souza", Salario = 4000.00m },
            new Funcionario { Id = 5, Nome = "Pedro Santos", Salario = 3500.00m }
        };

        [HttpGet("Lista-funcionarios")]
        public IActionResult MostrarFuncionarios()
        {
            return Ok (funcionarios);
        }

        [HttpPost("Adicionar-funcionario")]
        public IActionResult AdicionarFuncionario ([FromBody] Funcionario funcionario)
        {
            funcionarios.Add(funcionario);
            return CreatedAtAction(nameof(MostrarFuncionarios), new { id = funcionario.Id }, funcionario);
        }

        [HttpPut("Atualizar-funcionario/{id}")]
        public IActionResult AtualizarFuncionario(int id, Funcionario funcionarioAtualizado)
        {
            var funcionario = funcionarios.FirstOrDefault(f => f.Id == id);
            if (funcionario == null)
            {
                return NotFound("Funcionário não encontrado.");
            }
            funcionario.Nome = funcionarioAtualizado.Nome;
            funcionario.Salario = funcionarioAtualizado.Salario;
            return NoContent();
        }

        
    }
}