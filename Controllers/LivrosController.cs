using LivrosAPI.Models;
using LivrosAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LivrosAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LivrosController : ControllerBase
{
    private readonly LivroRepository _livroRepository;

    public LivrosController(LivroRepository livroRepository)
    {
        _livroRepository = livroRepository;
    }
[HttpGet]
    public ActionResult Listar()
    {
        return Ok(_livroRepository.Listar());
    }

    [HttpGet("{id}")]
    public ActionResult BuscarPorId(int id)
    {
        Livro? livro = _livroRepository.BuscarPorId(id);
        if (livro == null)
        {
            return NotFound("Livro não encontrado.");
        }
        return Ok(livro);
    }

    [Authorize]
    [HttpPost]
    public ActionResult Cadastrar(Livro livro)
    {
        try
        {
            _livroRepository.Cadastrar(livro);
            return CreatedAtAction(nameof(BuscarPorId), new { id = livro.Id }, livro);
        }
        catch (ArgumentException erro)
        {
            return BadRequest(erro.Message);
        }
        catch (Exception erro)
        {
            return StatusCode(500, $"Ocorreu um erro ao cadastrar o livro: {erro.Message}");
        }
    }

    [Authorize]
    [HttpPut("{id}")]
    public IActionResult Atualizar(int id, Livro livro)
    {

        _livroRepository.Atualizar(id, livro);
        return StatusCode(204);
    }

    [Authorize(Roles = "Administrador")]
    [HttpDelete("{id}")]
    public bool Deletar(int id)
    {
        Livro? livro = _livroRepository.BuscarPorId(id);
        if (livro == null)
        {
            return false;
        }

        _livroRepository.Deletar(id);
        return true;
    }

}
