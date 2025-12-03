using CartinhaPapaiNoel.Domain.Entidades;
using CartinhaPapaiNoel.Domain.Interfaces;
using Microsoft.Data.SqlClient; 
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

namespace CartinhaPapaiNoel.Data.Repository
{
    public class CartinhaRepository : ICartinhaRepository
    {
        private readonly string _connectionString;

        public CartinhaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public void AdicionarCartinha(Cartinha cartinha)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var query = @"INSERT INTO Natal.Cartinhas 
                              (NomeCrianca, Rua, Numero, Bairro, Cidade, Estado, Cep, Idade, MensagemCartinha) 
                              VALUES 
                              (@Nome, @Rua, @Numero, @Bairro, @Cidade, @Estado, @Cep, @Idade, @Mensagem)";

                var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Nome", cartinha.NomeCrianca);
                command.Parameters.AddWithValue("@Rua", cartinha.Rua);
                command.Parameters.AddWithValue("@Numero", cartinha.Numero);
                command.Parameters.AddWithValue("@Bairro", cartinha.Bairro);
                command.Parameters.AddWithValue("@Cidade", cartinha.Cidade);
                command.Parameters.AddWithValue("@Estado", cartinha.Estado);
                command.Parameters.AddWithValue("@Cep", cartinha.Cep);
                command.Parameters.AddWithValue("@Idade", cartinha.Idade);
                command.Parameters.AddWithValue("@Mensagem", cartinha.MensagemCartinha);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public List<Cartinha> ListarCartinhas()
        {
            var lista = new List<Cartinha>();

            using (var connection = new SqlConnection(_connectionString))
            {
                var query = "SELECT * FROM Natal.Cartinhas";
                var command = new SqlCommand(query, connection);

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Cartinha
                        {
                            Id = (int)reader["Id"],
                            NomeCrianca = reader["NomeCrianca"].ToString(),
                            Rua = reader["Rua"].ToString(),
                            Numero = (int)reader["Numero"],
                            Bairro = reader["Bairro"].ToString(),
                            Cidade = reader["Cidade"].ToString(),
                            Estado = reader["Estado"].ToString(),
                            Cep = (int)reader["Cep"],
                            Idade = (int)reader["Idade"],
                            MensagemCartinha = reader["MensagemCartinha"].ToString()
                        });
                    }
                }
            }
            return lista;
        }
    }
}