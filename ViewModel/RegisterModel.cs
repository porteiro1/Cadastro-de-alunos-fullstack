using System.ComponentModel.DataAnnotations;

namespace apiAluno.ViewModel
{
    public class RegisterModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "confirmar senha")]
        [Compare("Password", ErrorMessage ="as senhas nao sao iguais")]
        public string ConfirmPassword { get; set; }
    }
}
