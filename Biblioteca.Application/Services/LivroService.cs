using Biblioteca.Application.DTOs;
using Biblioteca.Application.Exceptions;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Repositories;

namespace Biblioteca.Application.Services;

public sealed class LivroService(ILivroRepository repository) : ILivroService
{
    public IReadOnlyCollection<LivroResponseDto> Listar() =>
        repository.Listar().Select(Mapear).ToArray();

    public LivroResponseDto ObterPorId(int id)
    {
        var livro = repository.ObterPorId(id)
            ?? throw new NotFoundException($"Livro com identificador {id} não foi encontrado.");
        return Mapear(livro);
    }

    public LivroResponseDto Cadastrar(LivroRequestDto request)
    {
        var livro = Livro.Criar(request.Titulo, request.Autor, request.AnoPublicacao, request.Disponivel);
        if (repository.ExisteTituloEAutor(livro.Titulo, livro.Autor))
            throw new ConflictException("Já existe um livro cadastrado com esse título e autor.");
        return Mapear(repository.Adicionar(livro));
    }

    public void Atualizar(int id, LivroRequestDto request)
    {
        var livro = repository.ObterPorId(id)
            ?? throw new NotFoundException($"Livro com identificador {id} não foi encontrado.");

        // Verifica a duplicidade antes de alterar o objeto já armazenado.
        if (repository.ExisteTituloEAutor(request.Titulo, request.Autor, id))
            throw new ConflictException("Já existe outro livro cadastrado com esse título e autor.");

        livro.Atualizar(request.Titulo, request.Autor, request.AnoPublicacao, request.Disponivel);
        repository.Atualizar(livro);
    }

    public void Excluir(int id)
    {
        if (repository.ObterPorId(id) is null)
            throw new NotFoundException($"Livro com identificador {id} não foi encontrado.");
        repository.Remover(id);
    }

    private static LivroResponseDto Mapear(Livro livro) =>
        new(livro.Id, livro.Titulo, livro.Autor, livro.AnoPublicacao, livro.Disponivel);
}
