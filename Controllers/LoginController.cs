using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LivrosAPI.Models;
using LivrosAPI.Repositories;
using LivrosAPI.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace LivrosAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LoginController : ControllerBase
{
    private readonly UsuarioRepository _usuarioRepository;
    private readonly IConfiguration _configuration;

    public LoginController(UsuarioRepository usuarioRepository, IConfiguration config)
    {
        _usuarioRepository = usuarioRepository;
        _configuration = config;
    }

    /// <summary>
    /// Autentica um usuário e gera um token JWT.
    /// </summary>
    /// <param name="login">Credenciais de acesso (Email e Senha).</param>
    /// <returns>Token JWT válido por 30 minutos.</returns>
    /// <response code="200">Autenticação realizada com sucesso; retorna o token JWT.</response>
    /// <response code="401">E-mail ou senha inválidos.</response>
    /// <response code="500">Erro interno ao processar a autenticação.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
    public IActionResult Login([FromBody] LoginViewModel login)
    {
        try
        {
            Usuario? usuario = _usuarioRepository.Login(login.Email, login.Senha);

            if (usuario == null)
            {
                return Unauthorized("Email ou senha inválidos.");
            }

            Claim[] claims =
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Tipo)
            };

            var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Chave"]!));
            var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Emissor"],
                audience: _configuration["Jwt:Audiencia"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credenciais
            );

            return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
        }
        catch (Exception erro)
        {
            Console.WriteLine(erro.Message);
            return StatusCode(500, "Erro ao processar a requisição.");
        }
    }
}