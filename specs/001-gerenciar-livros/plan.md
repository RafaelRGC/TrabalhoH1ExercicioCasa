# Plano técnico — Gerenciamento de livros

## Tecnologias

- C# e .NET 10.
- ASP.NET Core Web API com Controllers.
- OpenAPI.
- Git e GitHub Spec Kit.
- Armazenamento em `List<Livro>` na memória, sem banco de dados e sem Entity Framework.

## Organização da solução

### Biblioteca.Domain
Contém `Livro`, suas regras e a interface `ILivroRepository`. Não referencia nenhum outro projeto.

### Biblioteca.Application
Contém DTOs, `ILivroService`, `LivroService` e exceções de aplicação. Referencia Domain.

### Biblioteca.Infrastructure
Contém `LivroRepository`, implementação de `ILivroRepository` com lista em memória. Referencia Domain.

### Biblioteca.API
Contém `LivrosController`, configuração da aplicação, OpenAPI e registro das dependências. Referencia Application e Infrastructure.

## Fluxo de dependências

- Domain não depende de nenhuma outra camada.
- Application depende de Domain.
- Infrastructure depende de Domain.
- API utiliza Application e Infrastructure para configurar a implementação do repositório.

## Decisões de implementação

- Usar DTO de entrada sem Id para impedir alteração do identificador pelo cliente.
- Centralizar validação dos atributos na entidade de domínio.
- Verificar duplicidade no serviço com apoio do repositório.
- Registrar `ILivroRepository` como Singleton para manter os dados entre requisições.
- Proteger operações da lista em memória contra acessos concorrentes.
- Registrar `ILivroService` como Scoped.
- Usar os códigos HTTP especificados no enunciado.
- Expor o documento OpenAPI em ambiente Development.

## Verificação

Executar `dotnet restore`, `dotnet build` e iniciar a API. Testar os cinco endpoints, os casos de dados inválidos, duplicidade, identificador inexistente e listagem vazia.
