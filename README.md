
# NixCore — Sistema de Controle Financeiro Pessoal

## Sobre o projeto

O NixCore é um sistema web desenvolvido para auxiliar no controle financeiro pessoal, permitindo organizar categorias e registrar movimentações financeiras.

O projeto foi desenvolvido como parte do Projeto Integrador do curso de Engenharia de Software.

## Tecnologias utilizadas

- C#
- .NET 10
- ASP.NET Core MVC
- Entity Framework Core
- SQLite
- HTML
- CSS
- Bootstrap
- JavaScript

## Funcionalidades

- Cadastro e gerenciamento de categorias.
- Registro de lançamentos financeiros.
- Associação de lançamentos às categorias.
- Validação de dados.
- Armazenamento local com SQLite.

## Arquitetura

O sistema utiliza o padrão MVC (Model-View-Controller), com separação de responsabilidades entre:

- Models
- Views
- Controllers
- Interfaces
- Services
- Data
- DependencyInjection

## Banco de dados

O NixCore utiliza SQLite para armazenamento local dos dados.

O banco é criado no diretório `App_Data`, conforme a configuração da aplicação.

## Como executar o projeto

1. Clone o repositório.
2. Abra o terminal na pasta do projeto.
3. Restaure as dependências:

```bash
dotnet restore
```

4. Aplique as migrations:

```bash
dotnet ef database update
```

5. Execute a aplicação:

```bash
dotnet run
```

## Autoria

Desenvolvido por **Emanuelle Julio**.
