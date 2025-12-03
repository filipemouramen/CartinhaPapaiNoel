namespace CartinhaPapaiNoel.Domain.Entidades
{
    public class Cartinha
    {
        public Cartinha() { }

        public Cartinha(string nomeCrianca, string rua, int numero, string bairro, string cidade, string estado, int cep, int idade, string mensagemCartinha)
        {
            NomeCrianca = nomeCrianca;
            Rua = rua;
            Numero = numero;
            Bairro = bairro;
            Cidade = cidade;
            Estado = estado;
            Cep = cep;
            Idade = idade;
            MensagemCartinha = mensagemCartinha;
        }

        public int Id { get; set; } 
        public string NomeCrianca { get; set; }
        public string Rua { get; set; }
        public int Numero { get; set; }
        public string Bairro { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }
        public int Cep { get; set; }
        public int Idade { get; set; } 
        public string MensagemCartinha { get; set; }
    }
}