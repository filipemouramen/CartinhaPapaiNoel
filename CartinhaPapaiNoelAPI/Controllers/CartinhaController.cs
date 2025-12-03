using CartinhaPapaiNoel.API.DTOs.Request;
using CartinhaPapaiNoel.Domain.Entidades;
using CartinhaPapaiNoel.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;

namespace CartinhaPapaiNoel.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartinhaController : ControllerBase
    {
        private readonly ICartinhaService _cartinhaService;

        public CartinhaController(ICartinhaService cartinhaService)
        {
            _cartinhaService = cartinhaService;
        }

        [HttpPost]
        public IActionResult Post([FromBody] NovaCartinhaRequest request)
        {
            try
            {
                var novaCartinha = new Cartinha(
                    request.NomeCrianca,
                    request.Rua,
                    request.Numero,
                    request.Bairro,
                    request.Cidade,
                    request.Estado,
                    request.Cep,
                    request.Idade,
                    request.MensagemCartinha
                );

                _cartinhaService.RegistrarCartinha(novaCartinha);

                return Created("","Cartinha enviada com sucesso para o Papai Noel!");
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                var cartinhas = _cartinhaService.ObterTodasCartinhas();
                return Ok(cartinhas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro interno", erro = ex.Message });
            }
        }
    }
}