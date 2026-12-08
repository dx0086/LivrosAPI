using LivrosAPI.Models;
using LivrosAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LivrosAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LivrosController : ControllerBase
{
    private readonly LivroRepository _livroRepository;

    public LivrosController(LivroRepository livroRepository)
    {
        _livroRepository = livroRepository;
    }

    /// <summary>
    /// Lista todos os livros cadastrados no acervo.
    /// </summary>
    /// <returns>Lista completa de livros.</returns>
    /// <response code="200">Retorna a lista de livros cadastrados.</response>
    [HttpGet]
    [ProducesResponseType(typeof(List<Livro>), StatusCodes.Status200OK)]
    public ActionResult Listar()
    {
        return Ok(_livroRepository.Listar());
    }

    /// <summary>
    /// Busca um livro específico pelo seu identificador (ID).
    /// </summary>
    /// <param name="id">ID numérico do livro.</param>
    /// <returns>Dados do livro encontrado.</returns>
    /// <response code="200">Retorna o livro correspondente ao ID informado.</response>
    /// <response code="404">Nenhum livro foi encontrado com o ID informado.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Livro), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public ActionResult BuscarPorId(int id)
    {
        Livro? livro = _livroRepository.BuscarPorId(id);
        if (livro == null)
        {
            return NotFound("Livro não encontrado.");
        }
        return Ok(livro);
    }

    /// <summary>
    /// Cadastra um novo livro no acervo (requer autenticação).
    /// </summary>
    /// <param name="livro">Objeto contendo Título, QuantidadePaginas e Disponibilidade.</param>
    /// <returns>O livro recém-criado com seu ID gerado.</returns>
    /// <response code="201">Livro cadastrado com sucesso.</response>
    /// <response code="400">Dados inválidos (ex.: título vazio ou ausente).</response>
    /// <response code="401">Usuário não autenticado (token JWT ausente ou inválido).</response>
    /// <response code="500">Erro interno ao salvar o livro no banco de dados.</response>
    [Authorize]
    [HttpPost]
    [ProducesResponseType(typeof(Livro), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
    public ActionResult Cadastrar([FromBody] Livro livro)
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

    /// <summary>
    /// Atualiza os dados de um livro existente (requer autenticação).
    /// </summary>
    /// <param name="id">ID do livro que será atualizado.</param>
    /// <param name="livro">Novos dados do livro.</param>
    /// <response code="204">Livro atualizado com sucesso (sem conteúdo no retorno).</response>
    /// <response code="401">Usuário não autenticado.</response>
    /// <response code="404">Livro não encontrado para o ID informado.</response>
    [Authorize]
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public IActionResult Atualizar(int id, [FromBody] Livro livro)
    {
        Livro? livroExistente = _livroRepository.BuscarPorId(id);
        if (livroExistente == null)
        {
            return NotFound("Livro não encontrado.");
        }

        _livroRepository.Atualizar(id, livro);
        return NoContent();
    }

    /// <summary>
    /// Remove um livro do acervo (exclusivo para perfil Administrador).
    /// </summary>
    /// <param name="id">ID do livro a ser excluído.</param>
    /// <response code="204">Livro excluído com sucesso.</response>
    /// <response code="401">Usuário não autenticado.</response>
    /// <response code="403">Acesso negado: o usuário autenticado não possui perfil Administrador.</response>
    /// <response code="404">Livro não encontrado para o ID informado.</response>
    [Authorize(Roles = "Administrador")]
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    public IActionResult Deletar(int id)
    {
        bool deletado = _livroRepository.Deletar(id);
        if (!deletado)
        {
            return NotFound("Livro não encontrado.");
        }

        return NoContent();
    }
}
