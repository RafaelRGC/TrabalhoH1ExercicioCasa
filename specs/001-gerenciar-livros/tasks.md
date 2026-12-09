# Tarefas de implementação

- [x] T001 Criar solução Biblioteca e os quatro projetos.
- [x] T002 Configurar referências entre projetos conforme a arquitetura.
- [x] T003 Criar entidade Livro e suas regras de validação.
- [x] T004 Criar interface ILivroRepository no domínio.
- [x] T005 Implementar LivroRepository com lista em memória.
- [x] T006 Criar DTOs de entrada e saída.
- [x] T007 Criar exceções para recurso inexistente e conflito.
- [x] T008 Criar serviço de aplicação com casos de uso do CRUD.
- [x] T009 Criar Controller com os cinco endpoints REST.
- [x] T010 Configurar injeção de dependência e repositório Singleton.
- [x] T011 Configurar OpenAPI.
- [x] T012 Criar README com instruções e exemplos.
- [x] T013 Registrar respostas teóricas e relato final em respostas.md.

## Conferência manual antes da entrega

- [ ] Executar `dotnet restore` e `dotnet build` usando o .NET 10 SDK.
- [ ] Testar POST válido (201), GET lista (200), GET por id (200), PUT (204) e DELETE (204).
- [ ] Testar título/autor vazios e ano inválido (400).
- [ ] Testar duplicidade no cadastro e na atualização (409).
- [ ] Testar id inexistente no GET, PUT e DELETE (404).
- [ ] Confirmar GET de lista vazia (200 com `[]`).
- [ ] Revisar os documentos e publicar o repositório no GitHub.
