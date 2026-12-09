# Respostas — Atividade Spec-Driven Development

## Questão 1 — Conceitos de SDD

Spec-Driven Development (desenvolvimento orientado por especificações) é uma forma de desenvolver software em que os requisitos e o comportamento esperado são descritos e revisados antes da implementação. A especificação funciona como referência para as decisões de arquitetura, para o planejamento das tarefas e para a geração do código.

Suas principais características são: requisitos claros, critérios de aceitação, princípios de desenvolvimento definidos, planejamento antes da codificação e validação contínua de que a implementação corresponde ao que foi especificado.

A diferença em relação a simplesmente enviar prompts à IA é que, no uso isolado de prompts, as instruções podem ficar espalhadas pela conversa e detalhes importantes podem ser esquecidos ou interpretados de maneiras diferentes. No SDD, as decisões ficam registradas em documentos organizados e relacionados entre si, que orientam o trabalho da IA e permitem revisar o resultado.

Duas vantagens do SDD são:
1. **Mais consistência:** os requisitos, as regras de negócio e a arquitetura ficam documentados e servem de referência durante o desenvolvimento.
2. **Menos retrabalho:** problemas e ambiguidades podem ser identificados na especificação e no planejamento, antes de se tornarem erros no código.

## Questão 2 — GitHub Spec Kit

As etapas do GitHub Spec Kit organizam o desenvolvimento:

- **Constitution:** define os princípios e padrões que devem orientar o projeto, como simplicidade, separação de responsabilidades, arquitetura e qualidade.
- **Specify:** transforma a necessidade do usuário em uma especificação com requisitos, histórias e critérios de aceitação.
- **Plan:** define como a solução será construída, incluindo tecnologias, arquitetura, componentes e dependências.
- **Tasks:** divide o plano em tarefas menores, ordenadas e verificáveis.
- **Implement:** executa as tarefas e gera o código de acordo com os documentos anteriores.

Definir princípios, requisitos e planejamento antes de gerar o código é importante porque reduz interpretações equivocadas, mantém o escopo controlado e dá à IA critérios concretos para orientar a implementação. Também facilita conferir se o código produzido realmente atende ao que foi solicitado.

## Questão 3 — Arquitetura de software

- **Domínio:** contém o núcleo das regras de negócio e os conceitos principais do sistema. Neste projeto, contém a entidade `Livro` e a interface `ILivroRepository`. Não depende das outras camadas.
- **Aplicação:** coordena os casos de uso do sistema. Aqui ficam os serviços e DTOs que recebem os dados, acionam as regras e entregam os resultados.
- **Infraestrutura:** implementa detalhes técnicos, como o armazenamento. Neste projeto, `LivroRepository` implementa `ILivroRepository` usando uma lista em memória.
- **Apresentação (API):** recebe as requisições HTTP, chama os serviços da aplicação e devolve os códigos e conteúdos de resposta. Neste projeto, é representada pelos Controllers.

O SDD ajuda a IA a respeitar essa arquitetura porque os documentos registram as responsabilidades de cada projeto e as dependências permitidas. Ao especificar que a interface do repositório pertence ao domínio e sua implementação fica na infraestrutura, por exemplo, reduz-se o risco de colocar regras de negócio no Controller ou fazer o domínio depender de detalhes técnicos.

O **Repository Pattern** separa a lógica de negócio da forma como os dados são armazenados. O domínio define o contrato `ILivroRepository`, enquanto a infraestrutura fornece a implementação concreta. Assim, a aplicação utiliza a abstração e não precisa conhecer a lista em memória ou uma tecnologia específica de persistência.

## Relato final — dificuldades, correções e uso futuro

Durante a atividade, os principais cuidados foram transformar as regras do enunciado em validações, manter as responsabilidades separadas e conferir os códigos HTTP de cada operação. A implementação foi organizada em quatro projetos e utiliza um repositório Singleton com lista em memória para manter os registros entre requisições enquanto a aplicação estiver em execução.

Uma conferência importante é testar os casos de dados inválidos, livros duplicados e identificadores inexistentes, além do fluxo normal de cadastro, consulta, atualização e exclusão. Eu utilizaria SDD em projetos futuros porque os documentos ajudam a organizar as decisões, controlar o escopo e verificar se o código atende aos requisitos.
