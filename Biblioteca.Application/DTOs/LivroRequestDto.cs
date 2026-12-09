namespace Biblioteca.Application.DTOs;

public sealed record LivroRequestDto(
    string Titulo,
    string Autor,
    int AnoPublicacao,
    bool Disponivel);
