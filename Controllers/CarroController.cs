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
    public class CarroController : ControllerBase
    {
            private static List<Carro> carros = new List<Carro> {
                    new Carro { Id = 1, Marca = "Toyota", Modelo = "Corolla", Ano = 2020 },
                    new Carro { Id = 2, Marca = "Honda", Modelo = "Civic", Ano = 2019 },
                    new Carro { Id = 3, Marca = "Ford", Modelo = "Mustang", Ano = 2021 },
                    new Carro { Id = 4, Marca = "Chevrolet", Modelo = "Camaro", Ano = 2018 },
                    new Carro { Id = 5, Marca = "Tesla", Modelo = "Model S", Ano = 2022 }
                };


            [HttpGet("lista-de-carros")]
            public IActionResult ListadeCarros()    
            {
                return Ok(carros);
            }

                [HttpPost("Adicionar-carro")]   
                public IActionResult CadastrarCarro(Carro novoCarro)
                {
                    carros.Add(novoCarro);
                    return Ok(carros);
                }

                [HttpPut("Atualizar-carro/{id}")]
                public IActionResult AtualizarCarro(int id, Carro carroAtualizado)
                {
                    var carro = carros.FirstOrDefault(c => c.Id == id);
                    if (carro == null)
                    {
                        return NotFound("Carro não encontrado.");
                    }
                    carro.Marca = carroAtualizado.Marca;
                    carro.Modelo = carroAtualizado.Modelo;
                    carro.Ano = carroAtualizado.Ano;
                    return Ok(carro);
                }

                 [HttpDelete("Deletar-carro/{id}")]
                 public IActionResult DeletarCarro(int id)
                 {
                     var carro = carros.FirstOrDefault(c => c.Id == id);
                     if (carro == null)
                     {
                         return NotFound("Carro não encontrado.");
                     }
                     carros.Remove(carro);
                     return NoContent();
                 }
    }
}