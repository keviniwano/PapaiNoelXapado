using System.ComponentModel.DataAnnotations;

namespace PapaiNoelApi.Models
{
    public class CartaCartas
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome da criança é obrigatório")]
        [StringLength(255, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 255 caracteres")]
        public string NomeCrianca { get; set; } = string.Empty;

        [Required(ErrorMessage = "O endereço é obrigatório")]
        public Endereco Endereco { get; set; } = new Endereco();

        [Required(ErrorMessage = "Idade é obrigatória")]
        [Range(0, 15, ErrorMessage = "Idade inválida. Não é permitido maiores de 15 anos.")]
        public int Idade { get; set; }

        [Required(ErrorMessage = "Texto da carta é obrigatório")]
        [StringLength(500, ErrorMessage = "Texto da carta deve ter no máximo 500 caracteres")]
        public string TextoCarta { get; set; } = string.Empty;
    }

    public class Endereco
    {
        [Required(ErrorMessage = "Rua é obrigatório")]
        public string Rua { get; set; } = string.Empty;

        [Required(ErrorMessage = "Número é obrigatório")]
        public string Numero { get; set; } = string.Empty;

        [Required(ErrorMessage = "Bairro é obrigatório")]
        public string Bairro { get; set; } = string.Empty;

        [Required(ErrorMessage = "Cidade é obrigatório")]
        public string Cidade { get; set; } = string.Empty;

        [Required(ErrorMessage = "Estado é obrigatório")]
        public string Estado { get; set; } = string.Empty;

        [Required(ErrorMessage = "CEP é obrigatório")]
        public string Cep { get; set; } = string.Empty;
    }
}