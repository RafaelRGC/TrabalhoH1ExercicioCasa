namespace Biblioteca.Domain.Entities;

public sealed class Livro
{
    public int Id { get; private set; }
    public string Titulo { get; private set; }
    public string Autor { get; private set; }
    public int AnoPublicacao { get; private set; }
    public bool Disponivel { get; private set; }

    private Livro(int id, string titulo, string autor, int anoPublicacao, bool disponivel)
    {
        Id = id;
        Titulo = titulo;
        Autor = autor;
        AnoPublicacao = anoPublicacao;
        Disponivel = disponivel;
    }

    public static Livro Criar(string titulo, string autor, int anoPublicacao, bool disponivel)
    {
        Validar(titulo, autor, anoPublicacao);
        return new Livro(0, titulo.Trim(), autor.Trim(), anoPublicacao, disponivel);
    }

    public void Atualizar(string titulo, string autor, int anoPublicacao, bool disponivel)
    {
        Validar(titulo, autor, anoPublicacao);
        Titulo = titulo.Trim();
        Autor = autor.Trim();
        AnoPublicacao = anoPublicacao;
        Disponivel = disponivel;
    }

    public void DefinirId(int id)
    {
        if (Id == 0) Id = id;
    }

    private static void Validar(string titulo, string autor, int ano)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("O título é obrigatório e não pode conter apenas espaços.");
        if (string.IsNullOrWhiteSpace(autor))
            throw new ArgumentException("O autor é obrigatório e não pode conter apenas espaços.");
        if (ano <= 0 || ano > DateTime.Now.Year)
            throw new ArgumentException($"O ano de publicação deve ser maior que zero e não superior a {DateTime.Now.Year}.");
    }
}
