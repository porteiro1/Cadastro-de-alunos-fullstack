# Cadastro de Alunos

Aplicação fullstack para cadastro e gerenciamento de alunos, desenvolvida com ASP.NET Core Web API no backend e React no frontend.

O projeto utiliza uma API REST para comunicação entre frontend e backend, com persistência de dados em PostgreSQL e autenticação de usuários.

## Tecnologias utilizadas

### Backend
- C#
- ASP.NET Core 8
- Entity Framework Core
- PostgreSQL
- ASP.NET Identity
- JWT

### Frontend
- React
- JavaScript
- React Router
- Axios
- CSS

## Funcionalidades

- Cadastro de alunos.
- Listagem de alunos.
- Consulta de alunos por ID.
- Autenticação de usuários.
- Navegação entre páginas utilizando React Router.
- Consumo da API REST utilizando Axios.
- Integração entre frontend e backend.
- Persistência de dados no PostgreSQL.

## Estrutura do projeto

```text
Cadastro-de-alunos-fullstack/
├── apiAluno/
│   ├── Controllers/
│   ├── Models/
│   ├── Services/
│   ├── Context/
│   ├── Migrations/
│   └── Program.cs
│
└── frontend/
    ├── public/
    ├── src/
    │   ├── components/
    │   ├── pages/
    │   └── services/
    └── package.json
```

## Como executar

### Pré-requisitos

- .NET 8 SDK
- Node.js
- PostgreSQL

### Backend

Entre na pasta da API:

```bash
cd apiAluno
```

Restaure as dependências:

```bash
dotnet restore
```

Configure a conexão com o PostgreSQL no `appsettings.json`.

Execute as migrações:

```bash
dotnet ef database update
```

Inicie a API:

```bash
dotnet run
```

### Frontend

Instale as dependências:

```bash
npm install
```

Inicie a aplicação:

```bash
npm start
```

## Objetivo

Projeto desenvolvido com o objetivo de aprofundar conhecimentos em desenvolvimento fullstack, trabalhando com criação de APIs REST, autenticação, persistência de dados, componentização, gerenciamento de rotas e integração entre aplicações.

## Autor

Mauá Gionco

[GitHub](https://github.com/porteiro1) | [LinkedIn](https://linkedin.com/in/mauagiunco-dev/)
