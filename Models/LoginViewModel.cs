using System.ComponentModel.DataAnnotations;

namespace app_tarefas.Models
{
    public class LoginViewModel
    {
    [Required(ErrorMessage = "O campo Email é obrigatório.")]
    [EmailAddress(ErrorMessage = "Digite um email válido.")]
    [MinLength(3, ErrorMessage = "O email deve ter pelo menos 3 caracteres.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "O campo Senha é obrigatório.")]
    [MinLength(6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
    }
}
