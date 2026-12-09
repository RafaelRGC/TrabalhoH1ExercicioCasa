# Constituição do projeto Biblioteca

## Princípios

1. **Simplicidade:** implementar somente o escopo solicitado no enunciado.
2. **Separação de responsabilidades:** cada projeto deve respeitar a responsabilidade definida para sua camada.
3. **Domínio independente:** o projeto Domain não pode depender de Application, Infrastructure ou API.
4. **DDD simplificado:** regras e invariantes da entidade Livro ficam no domínio.
5. **Repository Pattern:** a abstração `ILivroRepository` pertence ao domínio; a implementação concreta pertence à infraestrutura.
6. **Injeção de dependência:** a API configura as implementações e os tempos de vida dos serviços.
7. **Validação:** dados inválidos devem resultar em HTTP 400; duplicidade em HTTP 409; recurso inexistente em HTTP 404.
8. **HTTP consistente:** seguir os códigos de sucesso definidos no enunciado.
9. **Documentação:** manter README e documentos SDD atualizados.
10. **Escopo fechado:** não implementar empréstimos, usuários, autenticação, banco de dados, Entity Framework ou interface gráfica.

## Arquitetura obrigatória

- `Biblioteca.Domain`: entidade Livro, regras de negócio e `ILivroRepository`.
- `Biblioteca.Application`: serviços, DTOs e casos de uso.
- `Biblioteca.Infrastructure`: implementação do repositório com lista em memória.
- `Biblioteca.API`: Controllers, configuração, OpenAPI e injeção de dependência.

## Qualidade e validação

- Título e autor não podem ser nulos, vazios ou compostos somente por espaços.
- Ano de publicação deve ser maior que zero e não superior ao ano atual.
- Id é gerado automaticamente e não pode ser alterado pelo cliente.
- A combinação título/autor deve ser única, ignorando maiúsculas e minúsculas.
- O repositório deve manter os dados entre requisições durante a execução do processo.
