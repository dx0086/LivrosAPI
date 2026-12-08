using LivrosAPI.Models;
using LivrosAPI.Contexts;

namespace LivrosAPI.Repositories;

public class LivroRepository
{
    private readonly ChapterContext _context;

    public LivroRepository(ChapterContext context)
    {
        _context = context;
    }

    public List<Livro> Listar()
    {
        return _context.Livros.ToList();
    }

    public Livro? BuscarPorId(int id)
    {
        return _context.Livros.Find(id);
    }

    public void Cadastrar(Livro livro)
    {
        if(string.IsNullOrEmpty(livro.Titulo))
        {
            throw new ArgumentException("Digite um título para o livro.");
        }
        livro.Id = 0; // Garante que o ID seja gerado automaticamente pelo banco de dados.
        _context.Livros.Add(livro);
        _context.SaveChanges();
    }

    public void Atualizar(int id , Livro livro)
    {
        Livro? livroBanco = _context.Livros.Find(id);
        if (livroBanco != null)
        {
            livroBanco.Titulo = livro.Titulo;
            livroBanco.QuantidadePaginas = livro.QuantidadePaginas;
            livroBanco.Disponibilidade = livro.Disponibilidade;
            
            _context.Livros.Update(livroBanco);
            _context.SaveChanges();
        }
    }

    public bool Deletar(int id)
    {
        Livro? livro = _context.Livros.Find(id);
        if (livro == null) return false;
        
        _context.Livros.Remove(livro);
        _context.SaveChanges();
        return true;
        
    }
}