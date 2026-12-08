using System.ComponentModel.DataAnnotations;

namespace LivrosAPI.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "O campo Email é obrigatório")]
    [EmailAddress(ErrorMessage = "O campo Email está em formato inválido")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "O campo Senha é obrigatório")]
    public string Senha { get; set; } = "";
}