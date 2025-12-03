using CartinhaPapaiNoel.Domain.Entidades;
using CartinhaPapaiNoel.Domain.Interfaces;
using System;
using System.Collections.Generic;

namespace CartinhaPapaiNoel.Application.Service
{
    public class CartinhaService : ICartinhaService
    {
        private readonly ICartinhaRepository _cartinhaRepository;

        public CartinhaService(ICartinhaRepository cartinhaRepository)
        {
            _cartinhaRepository = cartinhaRepository;
        }

        public void RegistrarCartinha(Cartinha cartinha)
        {
            if (cartinha.Idade >= 15)
            {
                throw new Exception("Desculpe, o Papai Noel só recebe cartinhas de crianças com menos de 15 anos.");
            }

            if (cartinha.MensagemCartinha.Length > 500)
            {
                throw new Exception("A cartinha não pode ter mais de 500 caracteres.");
            }

            _cartinhaRepository.AdicionarCartinha(cartinha);
        }

        public List<Cartinha> ObterTodasCartinhas()
        {
            return _cartinhaRepository.ListarCartinhas();
        }
    }
}