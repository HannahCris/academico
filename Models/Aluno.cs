using System.ComponentModel.DataAnnotations;

namespace Academico.Models
{
    public class Aluno
    {
        public int AlunoID { get; set; }

        [Required(ErrorMessage = "Informe o nome do aluno.")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "O nome deve ter entre {2} e {1} caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Display(Name = "E-mail")]
        [Required(ErrorMessage = "Informe o e-mail.")]
        [EmailAddress(ErrorMessage = "Digite um e-mail válido, como nome@dominio.com.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o telefone com DDD.")]
        [RegularExpression(@"^\(\d{2}\)\s\d{4,5}-\d{4}$",
            ErrorMessage = "Use o formato (24) 99999-9999.")]
        public string Telefone { get; set; } = string.Empty;

        [Display(Name = "Endereço")]
        [Required(ErrorMessage = "Informe o endereço.")]
        [StringLength(150, ErrorMessage = "O endereço pode ter até {1} caracteres.")]
        public string Endereco { get; set; } = string.Empty;

        [StringLength(60, ErrorMessage = "O complemento pode ter até {1} caracteres.")]
        public string? Complemento { get; set; }

        [Required(ErrorMessage = "Informe o bairro.")]
        public string Bairro { get; set; } = string.Empty;

        [Display(Name = "Município")]
        [Required(ErrorMessage = "Informe o município.")]
        public string Municipio { get; set; } = string.Empty;

        [Display(Name = "UF")]
        [Required(ErrorMessage = "Selecione o estado.")]
        [StringLength(2, MinimumLength = 2)]
        public string Uf { get; set; } = string.Empty;

        [Display(Name = "CEP")]
        [Required(ErrorMessage = "Informe o CEP.")]
        [RegularExpression(@"^\d{5}-\d{3}$", ErrorMessage = "Use o formato 00000-000.")]
        public string Cep { get; set; } = string.Empty;
    }
}
