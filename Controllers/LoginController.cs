using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LivrosAPI.Models;
using LivrosAPI.Repositories;
using LivrosAPI.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace LivroApPI.controllers;

[ApiController]
[Route("api/[controller]")]
public class LoginController : ControllerBase
{
    private readonly UsuarioRepository _usuarioRepository;
    private readonly IConfiguration _configuration;

    public LoginController(UsuarioRepository usuarioRepository, IConfiguration config)
    {
        _usuarioRepository = usuarioRepository;
        _configuration = config;
    }

    [HttpPost]
    public IActionResult Login(LoginViewModel login)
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
                expires: DateTime.Now.AddMinutes(30),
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
