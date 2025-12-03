using System.ComponentModel.DataAnnotations;

namespace CartinhaPapaiNoel.API.DTOs.Request
{
    public class NovaCartinhaRequest
    {
        [Required(ErrorMessage = "O nome é obrigatório")]
        [StringLength(255, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 255 caracteres")]
        public string NomeCrianca { get; set; }

        [Required]
        public string Rua { get; set; }

        [Required]
        public int Numero { get; set; }

        [Required]
        public string Bairro { get; set; }

        [Required]
        public string Cidade { get; set; }

        [Required]
        [StringLength(2, ErrorMessage = "Use a sigla do estado (Ex: SP)")]
        public string Estado { get; set; }

        [Required]
        public int Cep { get; set; }

        [Required]
        public int Idade { get; set; }

        [Required]
        [StringLength(500, ErrorMessage = "A cartinha deve ter no máximo 500 caracteres")]
        public string MensagemCartinha { get; set; }
    }
}