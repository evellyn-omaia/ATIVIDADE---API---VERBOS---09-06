using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Atividade_API._09._06.models;

namespace Atividade_API._09._06.Controllers
{
    [ApiController]
    [Route("produtos")]
    public class ProdutosController : ControllerBase
    {

        private static List<Produto> produtos = new List<Produto> {
            new Produto { Id = 1, Nome = "Risoles", Preco = 3.00, Quantidade = 10 },
            new Produto { Id = 2, Nome = "Refri", Preco = 4.00, Quantidade = 20 },
            new Produto { Id = 3, Nome = "Agua", Preco = 1.40, Quantidade = 30 },
            new Produto { Id = 4, Nome = "Torta", Preco = 100.50, Quantidade = 5 },
            new Produto { Id = 5, Nome = "Perfume", Preco = 140.00, Quantidade = 2 },
            new Produto { Id = 6, Nome = "Combo-Xis", Preco = 150.00, Quantidade = 8 },
            new Produto { Id = 7, Nome = "Album da Copa", Preco = 300.00, Quantidade = 1 },
        };

        [HttpGet("lista-de-produtos")]
        public IActionResult ObterTodosProdutos()
        {
            return Ok(produtos);
        }


        [HttpGet("{id}")]
        public IActionResult ObterProdutoPorId(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null)
            {
                return NotFound("Produto não encontrado.");
            }
            return Ok(produto);
        }

        [HttpGet("Precos-maiores-que-100")]
        public IActionResult ProdutosAcimaDe100()
        {
            var ProdutosFiltrados = produtos.Where(p => p.Preco > 100).ToList();
            if (!ProdutosFiltrados.Any())
            {
                return NotFound("Nenhum produto encontrado com preço acima de 100.");
            }
            return Ok(ProdutosFiltrados);
        }

        [HttpGet("Filtrar-por-nome")]
        public IActionResult FiltrarProdutosPorNome(string nome)
        {
            var ProdutosFiltrados = produtos.Where(p => p.Nome.Contains(nome, StringComparison.OrdinalIgnoreCase)).ToList();
            if (!ProdutosFiltrados.Any())
            {
                return NotFound("Nenhum produto encontrado com o nome especificado.");
            }
            return Ok(ProdutosFiltrados);
        }

        [HttpPost("Adicionar-produto")]
        public IActionResult AdicionarProduto([FromBody] Produto produto)
        {
            produtos.Add(produto);
            return CreatedAtAction(nameof(ObterProdutoPorId), new { id = produto.Id }, produto);
        }

        [HttpPut("AtualizarNome-produto")]
        public IActionResult AlterarNomeProduto(int id, string novoNome)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
            {
                return NotFound("Produto não encontrado.");
            }

            produto.Nome = novoNome;

            return Ok(produto);
        }

        [HttpPut("AtualizarPreco-produto")]
        public IActionResult AlterarPrecoProduto(int id, double novoPreco)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
            {
                return NotFound("Produto não encontrado.");
            }

            produto.Preco = novoPreco;

            return Ok(produto);
        }

        [HttpPut("AtualizarQuantidade-produto")]
        public IActionResult AlterarQuantidadeProduto(int id, int novaQuantidade)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);

            if (produto == null)
            {
                return NotFound("Produto não encontrado.");
            }

            produto.Quantidade = novaQuantidade;

            return Ok(produto);
            }

            [HttpDelete("Remover-produto/{id}")]
            public IActionResult RemoverProduto(int id)
            {
                var produto = produtos.FirstOrDefault(p => p.Id == id);
                if (produto == null)
                {
                    return NotFound("Produto não encontrado.");
                }
                produtos.Remove(produto);
                return NoContent();
            }

            [HttpDelete("Remover-Tudo")]
            public IActionResult RemoverTodosProdutos()
            {
                produtos.Clear();
                return NoContent();
            }

    }
}