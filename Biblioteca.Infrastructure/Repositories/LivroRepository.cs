using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Repositories;

namespace Biblioteca.Infrastructure.Repositories;

public sealed class LivroRepository : ILivroRepository
{
    private readonly List<Livro> _livros = [];
    private readonly Lock _lock = new();
    private int _proximoId = 1;

    public IReadOnlyCollection<Livro> Listar()
    {
        lock (_lock) return _livros.ToArray();
    }

    public Livro? ObterPorId(int id)
    {
        lock (_lock) return _livros.FirstOrDefault(l => l.Id == id);
    }

    public Livro Adicionar(Livro livro)
    {
        lock (_lock)
        {
            livro.DefinirId(_proximoId++);
            _livros.Add(livro);
            return livro;
        }
    }

    public void Atualizar(Livro livro)
    {
        lock (_lock)
        {
            var indice = _livros.FindIndex(l => l.Id == livro.Id);
            if (indice >= 0) _livros[indice] = livro;
        }
    }

    public void Remover(int id)
    {
        lock (_lock)
        {
            var livro = _livros.FirstOrDefault(l => l.Id == id);
            if (livro is not null) _livros.Remove(livro);
        }
    }

    public bool ExisteTituloEAutor(string titulo, string autor, int? ignorarId = null)
    {
        lock (_lock)
        {
            return _livros.Any(l =>
                l.Id != ignorarId &&
                string.Equals(l.Titulo.Trim(), titulo.Trim(), StringComparison.OrdinalIgnoreCase) &&
                string.Equals(l.Autor.Trim(), autor.Trim(), StringComparison.OrdinalIgnoreCase));
        }
    }
}
