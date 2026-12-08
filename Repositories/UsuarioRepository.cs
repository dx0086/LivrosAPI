using LivrosAPI.Models;
using LivrosAPI.Contexts;

namespace LivrosAPI.Repositories;

public class UsuarioRepository
{
    private readonly ChapterContext _context;

    public UsuarioRepository(ChapterContext context)
    {
        _context = context;
    }

    public Usuario? Login(string email, string senha)
    {
        return _context.Usuarios.FirstOrDefault(u => u.Email == email && u.Senha == senha);
    }
}