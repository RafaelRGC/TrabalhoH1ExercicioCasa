# Biblioteca — API REST

Projeto acadêmico da atividade de Spec-Driven Development (SDD), desenvolvido em C# com .NET 10 e ASP.NET Core Web API.

## Requisitos atendidos

- CRUD de livros.
- Validação de título, autor e ano de publicação.
- Identificador gerado automaticamente e não editável pela API.
- Bloqueio de duplicidade de título + autor sem diferenciar maiúsculas/minúsculas.
- HTTP 400 para dados inválidos, 404 para livro inexistente e 409 para duplicidade.
- Lista vazia retorna HTTP 200.
- Dados mantidos entre requisições por repositório Singleton em memória.
- Controllers, DTOs, injeção de dependência, DDD simplificado e Repository Pattern.
- OpenAPI disponível em ambiente Development em `/openapi/v1.json`.

## Estrutura

```text
Biblioteca/
├── Biblioteca.sln
├── Biblioteca.API/              # Controllers, configuração e DI
├── Biblioteca.Application/      # Serviços, DTOs e casos de uso
├── Biblioteca.Domain/           # Entidade, regras e interface do repositório
├── Biblioteca.Infrastructure/   # Repositório em memória
├── .specify/
│   └── memory/constitution.md
├── specs/001-gerenciar-livros/
│   ├── spec.md
│   ├── plan.md
│   └── tasks.md
└── respostas.md
```

## Como abrir e executar

1. Instale o .NET 10 SDK.
2. Extraia a pasta do projeto.
3. Abra `Biblioteca.sln` no Visual Studio 2022 atualizado com suporte ao .NET 10, ou abra a pasta no VS Code.
4. Defina `Biblioteca.API` como projeto de inicialização.
5. Execute a aplicação.

Pelo terminal, na pasta que contém `Biblioteca.sln`:

```bash
dotnet restore Biblioteca.sln
dotnet build Biblioteca.sln
dotnet run --project Biblioteca.API/Biblioteca.API.csproj
```

A aplicação usa as URLs definidas em `Biblioteca.API/Properties/launchSettings.json`:
- `https://localhost:7142`
- `http://localhost:5142`

Em ambiente Development, o documento OpenAPI fica em `https://localhost:7142/openapi/v1.json` (ou na URL HTTP correspondente).

## Endpoints

| Método | Rota | Sucesso |
|---|---|---|
| GET | `/api/livros` | 200 OK |
| GET | `/api/livros/{id}` | 200 OK |
| POST | `/api/livros` | 201 Created |
| PUT | `/api/livros/{id}` | 204 No Content |
| DELETE | `/api/livros/{id}` | 204 No Content |

### Exemplo de JSON para POST e PUT

```json
{
  "titulo": "Dom Casmurro",
  "autor": "Machado de Assis",
  "anoPublicacao": 1899,
  "disponivel": true
}
```

O campo `id` não é recebido no DTO de entrada: ele é criado pelo repositório.

## Regras e armazenamento

Os títulos e autores são obrigatórios e não podem ser compostos apenas por espaços. O ano deve ser maior que zero e não pode ultrapassar o ano corrente. A combinação título/autor é única, sem distinção entre maiúsculas e minúsculas, inclusive ao atualizar um livro. Os dados ficam somente na memória do processo: permanecem entre requisições, mas são perdidos quando a aplicação é reiniciada. Não há banco de dados nem Entity Framework, conforme o enunciado.

## Git e GitHub

Para registrar o desenvolvimento em etapas, inicialize o repositório e faça commits separados, por exemplo:

```bash
git init
git add .
git commit -m "docs: registra constitution e especificacao SDD"
git add .
git commit -m "feat: implementa dominio e repositorio de livros"
git add .
git commit -m "feat: implementa servicos e endpoints da API"
git add .
git commit -m "docs: adiciona README e respostas da atividade"
```

Depois crie um repositório vazio no GitHub e siga as instruções exibidas pelo GitHub para conectar o repositório local e enviar os commits (`git push -u origin main`).

> Observação acadêmica: o histórico de commits deve refletir o trabalho realmente realizado. Os comandos acima são um exemplo de sequência para executar localmente; não representam commits já publicados.
