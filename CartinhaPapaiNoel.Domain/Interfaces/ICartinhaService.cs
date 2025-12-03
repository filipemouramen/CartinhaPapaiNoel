using CartinhaPapaiNoel.Domain.Entidades;
using System.Collections.Generic;

namespace CartinhaPapaiNoel.Domain.Interfaces
{
    public interface ICartinhaService
    {
        void RegistrarCartinha(Cartinha cartinha); 
        List<Cartinha> ObterTodasCartinhas();
    }
}