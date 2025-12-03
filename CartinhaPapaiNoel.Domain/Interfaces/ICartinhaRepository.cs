using CartinhaPapaiNoel.Domain.Entidades;
using System.Collections.Generic;

namespace CartinhaPapaiNoel.Domain.Interfaces
{
    public interface ICartinhaRepository
    {
        void AdicionarCartinha(Cartinha cartinha);
        List<Cartinha> ListarCartinhas();
    }
}