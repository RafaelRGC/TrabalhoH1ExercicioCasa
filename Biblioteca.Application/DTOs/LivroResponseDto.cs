namespace Biblioteca.Application.DTOs;

public sealed record LivroResponseDto(
    int Id,
    string Titulo,
    string Autor,
    int AnoPublicacao,
    bool Disponivel);
