using Biblioteca.Application.DTOs;

namespace Biblioteca.Application.Services;

public interface ILivroService
{
    IReadOnlyCollection<LivroResponseDto> Listar();
    LivroResponseDto ObterPorId(int id);
    LivroResponseDto Cadastrar(LivroRequestDto request);
    void Atualizar(int id, LivroRequestDto request);
    void Excluir(int id);
}
