# ADR-0003: Usar SQL Server LocalDB nos testes de integração no lugar de Testcontainers

- **Status**: Proposto
- **Data**: 18/12/2026
- **Decisores**: mantenedores do serviço
- **Relacionado**: Princípio X da constituição; job `factory/004-configurar-persist-ncia-no` (issue #10)

## Contexto e problema

A issue #10 cria o contexto de dados do serviço no SQL Server, a unidade de trabalho, o Outbox, o isolamento por
locatário e o mapeamento dos erros do SQL Server. Esses comportamentos só se provam contra um SQL Server de verdade:
atomicidade da transação, índice único, chave estrangeira e filtro global de consulta. O Princípio X manda rodar o
banco dos testes de integração em contêiner (Testcontainers), mas o autor da issue pediu para não depender de Docker
nas máquinas que rodam os testes e indicou o SQL Server LocalDB, já instalado nelas.

## Fatores de decisão

- Testes de banco contra o SQL Server real, não contra um provedor em memória.
- Nenhuma dependência de Docker nas máquinas de desenvolvimento e da fábrica.
- Um teste de banco nunca é ignorado em silêncio: sem servidor, o build quebra.
- Trocar a origem do servidor depois sem reescrever os testes.

## Opções consideradas

1. SQL Server LocalDB por padrão, com a connection string do servidor substituível por variável de ambiente.
2. Testcontainers (`Testcontainers.MsSql`): rejeitado pelo autor, porque exige Docker.
3. Provedor em memória ou SQLite: rejeitado. Não reproduz os erros 2601, 2627 e 547, as transações nem o SQL gerado
   para o SQL Server.

## Decisão

- Os testes de banco ficam em `tests/Irrigacao.Integracao.Tests` e acessam o banco só pela fixture compartilhada
  `Dados/BancoDeTestes` (e `BancoSemEsquema`, para o teste das migrações).
- A fixture lê a connection string do servidor da variável de ambiente `IRRIGACAO_TESTS_SQLSERVER`. Sem ela, usa
  `Server=(localdb)\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=true`, que não tem credencial.
- Cada fixture cria um banco com nome único (`IrrigacaoTestes_<guid>`) e o remove ao final.
- Sem servidor acessível, a fixture lança um erro em português que nomeia a variável. Os testes falham; nenhum é
  ignorado.
- O LocalDB só existe no Windows. Em outro sistema, `IRRIGACAO_TESTS_SQLSERVER` aponta para um SQL Server acessível.
- O Princípio X continua citando Testcontainers até uma pessoa emendar `docs/constituicao.md`; este ADR registra o
  desvio até lá.
- Para voltar ao Testcontainers, troca-se só a origem do servidor na fixture (`BancoDeTestes.Servidor`) pela
  connection string do contêiner; os testes não mudam.

## Consequências

### Positivas

- Os testes rodam sem Docker, contra o mesmo motor de banco da produção.
- Uma máquina sem banco quebra o build em vez de esconder a falta de cobertura.

### Negativas

- O padrão só funciona no Windows; em Linux ou num pipeline sem LocalDB é preciso configurar a variável.
- A versão do LocalDB da máquina pode divergir da versão do SQL Server da produção.
- Desvio do Princípio X até a emenda da constituição.

## Verificação

- `tests/Irrigacao.Integracao.Tests/Dados/BancoDeTestes.cs` é o único lugar que lê `IRRIGACAO_TESTS_SQLSERVER`.
- Com `IRRIGACAO_TESTS_SQLSERVER=Server=tcp:127.0.0.1,1;Connect Timeout=2`, `dotnet test` falha nos testes de banco
  com a mensagem que nomeia a variável, sem testes ignorados.

## Referências

- `docs/constituicao.md`, Princípio X.
- Spec do job `factory/004-configurar-persist-ncia-no` (issue #10).
- `tests/Irrigacao.Integracao.Tests/Dados/BancoDeTestes.cs`, `tests/Irrigacao.Integracao.Tests/ApiFactory.cs`.
