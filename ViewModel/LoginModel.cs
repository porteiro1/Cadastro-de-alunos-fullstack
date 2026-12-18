using System.ComponentModel.DataAnnotations;

namespace apiAluno.ViewModel
{
    public class LoginModel
    {
        [Required(ErrorMessage ="o email é obrigatorio")]
        [EmailAddress(ErrorMessage ="formato do email invalido")]
        public string email { get; set; }
        [Required(ErrorMessage ="a senha é obrigatoria")]
        [StringLength(20, ErrorMessage ="a senha deve ter no minimo 2 caracteres no maximo 20 caracteres")]
        [DataType(DataType.Password)]
        public string password { get; set; }
    }
}
