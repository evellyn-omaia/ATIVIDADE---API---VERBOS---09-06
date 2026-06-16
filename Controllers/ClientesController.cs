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
    public class ClientesController : ControllerBase
    {
        private static List<Cliente> clientes = new List<Cliente> {
            new Cliente { Id = 1, Nome = "João", Avaliacao = "Excelente" },
            new Cliente { Id = 2, Nome = "Maria", Avaliacao = "Bom" },
            new Cliente { Id = 3, Nome = "Pedro", Avaliacao = "Regular" },
            new Cliente { Id = 4, Nome = "Ana", Avaliacao = "Excelente" },
            new Cliente { Id = 5, Nome = "Carlos", Avaliacao = "Bom" },
            new Cliente { Id = 6, Nome = "Lucia", Avaliacao = "Regular" },
            new Cliente { Id = 7, Nome = "Rafael", Avaliacao = "Excelente" },

        };

        [HttpGet("lista-de-clientes")]
        public IActionResult ListadeClientes()
        {
            return Ok(clientes);
        }

        [HttpPost("Adicionar-cliente")]
        public IActionResult CadastrarCliente( Cliente novoCliente)
        {
            clientes.Add(novoCliente);
            return Ok(clientes);
        }

        [HttpPut("Atualizar-cliente/{id}")]
        public IActionResult AtualizarCliente(int id, Cliente clienteAtualizado)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);
            if (cliente == null)
            {
                return NotFound("Cliente não encontrado.");
            }
            cliente.Nome = clienteAtualizado.Nome;
            cliente.Avaliacao = clienteAtualizado.Avaliacao;
            return Ok(cliente);
        }

        [HttpDelete("Deletar-cliente/{id}")]
        public IActionResult DeletarCliente(int id)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);
            if (cliente == null)
            {
                return NotFound("Cliente não encontrado.");
            }
            clientes.Remove(cliente);
            return NoContent();
        }
    }
}