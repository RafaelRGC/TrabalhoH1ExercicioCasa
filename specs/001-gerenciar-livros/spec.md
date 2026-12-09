# Especificação: Gerenciamento de livros

## Objetivo

Disponibilizar uma API REST para gerenciar os livros do acervo de uma biblioteca, com uma única entidade de negócio: Livro.

## Entidade

| Campo | Tipo | Regra |
|---|---|---|
| Id | int | Identificador único, gerado automaticamente |
| Titulo | string | Obrigatório, não pode conter apenas espaços |
| Autor | string | Obrigatório, não pode conter apenas espaços |
| AnoPublicacao | int | Maior que zero e menor ou igual ao ano atual |
| Disponivel | bool | Indica se o livro está disponível |

## Requisitos funcionais

- RF01: cadastrar um livro.
- RF02: listar todos os livros.
- RF03: consultar um livro pelo identificador.
- RF04: atualizar os dados de um livro existente.
- RF05: excluir um livro existente.

## Regras de negócio

- RN01: título e autor são obrigatórios e não podem conter apenas espaços.
- RN02: ano de publicação deve ser maior que zero e não superior ao ano atual.
- RN03: identificador é gerado pelo sistema e não pode ser alterado pelo cliente.
- RN04: não permitir combinação repetida de título e autor, ignorando maiúsculas e minúsculas.
- RN05: a regra de duplicidade também vale ao atualizar, desconsiderando o próprio registro.
- RN06: consulta, atualização ou exclusão de livro inexistente retorna HTTP 404.
- RN07: dados inválidos retornam HTTP 400.
- RN08: duplicidade retorna HTTP 409.
- RN09: listagem sem registros retorna HTTP 200 com lista vazia.

## Histórias e critérios de aceitação

### História 1 — Cadastrar livro
Como operador da biblioteca, quero cadastrar um livro para incluí-lo no acervo.
- Dado um título, autor, ano válido e disponibilidade, quando enviar POST, então recebo 201 Created e o livro criado.
- Se título/autor forem inválidos ou o ano estiver fora do intervalo, recebo 400.
- Se já existir título e autor equivalentes sem diferenciar caixa, recebo 409.
- O identificador é criado pelo sistema.

### História 2 — Listar livros
Como operador, quero listar o acervo.
- GET retorna 200 e uma coleção.
- Sem registros, retorna 200 com coleção vazia.

### História 3 — Consultar livro
Como operador, quero consultar um livro pelo id.
- Id existente retorna 200 com os dados.
- Id inexistente retorna 404.

### História 4 — Atualizar livro
Como operador, quero atualizar um livro existente.
- Id existente e dados válidos retornam 204.
- Id inexistente retorna 404.
- Dados inválidos retornam 400.
- Duplicidade com outro livro retorna 409.
- O id original permanece inalterado.

### História 5 — Excluir livro
Como operador, quero excluir um livro do acervo.
- Id existente retorna 204.
- Id inexistente retorna 404.

## Endpoints

| Método | Caminho | Resposta de sucesso |
|---|---|---|
| GET | `/api/livros` | 200 OK |
| GET | `/api/livros/{id}` | 200 OK |
| POST | `/api/livros` | 201 Created |
| PUT | `/api/livros/{id}` | 204 No Content |
| DELETE | `/api/livros/{id}` | 204 No Content |

## Fora do escopo

Empréstimos, usuários, autenticação, persistência em banco de dados, Entity Framework e interface gráfica.
