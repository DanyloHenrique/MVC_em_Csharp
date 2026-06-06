# Sistema Acadêmico - Arquitetura De Camadas em C#/.NET 

## Objetivo do Projeto

Como objetivo principal, foi realizado a criação de um projeto para explorar a comunicação entre pacotes no .NET e para isso, o projeto foi estruturado em Arquitetura em Camadas (Layered Architecture) com as camadas: `Model`, `Persistence`, `Service`, `Presentation`.

Além disso, nesse projeto também foi visado a implementação de um banco de dados para persistência dos registros. Para a conexão e manipulação dos dados foi adotado o framework ADO.NET, sendo a forma mais baixo nível de integração com bancos de dados no .NET e assim gerando mais controle e possibilidade de entendimento sobre o fluxo realizado.

Por fim no projeto, foi realizado a o princípio de Inversão de Dependencia (DI) do SOLID, com isso a camada de `Service` passou a depender apenas da interface da camada de `Persistence` e a implementação das classes foi injetada através da camada `Presentation`

## Diagramas

### Diagrama de Pacotes

```mermaid
graph TD
  Model["📦 Model\nEntidades de domínio"]
  Persistence["📦 Persistence\nrepositórios + IRepository"]
  Service["📦 Service\nregras de negócio"]
  Presentation["📦 Presentation\ncontrollers + DI setup"]

  Persistence --> Model
  Service --> Model
  Service -.->|via interface| Persistence
  Presentation --> Model
  Presentation --> Service
  Presentation --> Persistence
```

### Diagrama de Classes da camada de Persistencia

```mermaid
classDiagram
  class IDisciplinaPersistence {
    <<interface>>
    +Inserir(disciplina Disciplina) void
    +BuscarTodos() HashSet~Disciplina~
    +Deleter(id int) void
    +Atualizar(id int, nome string, cargaHoraria int) Disciplina
  }

  class DisciplinaDAL {
    -HashSet~Disciplina~ _disciplina
    +Inserir(disciplina Disciplina) void
    +BuscarTodos() HashSet~Disciplina~
    +Deleter(id int) void
    +Atualizar(id int, nome string, cargaHoraria int) Disciplina
  }

  class DisciplinaPersistence {
    -string _connectionString
    +Inserir(disciplina Disciplina) void
    +BuscarTodos() HashSet~Disciplina~
    +Deleter(id int) void
    +Atualizar(id int, nome string, cargaHoraria int) Disciplina
  }

  IDisciplinaPersistence <|.. DisciplinaDAL : implements
  IDisciplinaPersistence <|.. DisciplinaPersistence : implements
```


## 🛠️ Tecnologias e Ferramentas

- **Runtime:** .NET 10.0 (SDK mais recente)
- **UI:** Blazor Web App com **Bootstrap 5**
- **Persistência:** ADO.NET (`Microsoft.Data.Sqlite`)
- **Banco de Dados:** SQLite
- **Ambiente de Desenvolvimento:** Linux (Ubuntu/Debian) & VS Code

--- 

## 📐 Arquitetura do Sistema & Princípios SOLID

O projeto foi totalmente orientado aos princípios do **SOLID**, com foco especial na **Inversão de Dependência (D)** e no desacoplamento de camadas. O sistema é dividido em 4 projetos distintos dentro da mesma solução:

1. **`Models`**: Contém as entidades de domínio pura da aplicação.
2. **`Persistence`**: Camada de infraestrutura de dados. Possui a interface de contrato `IDisciplinaPersistence` e duas implementações:
- `DisciplinaRepository`: Comunicação direta e de baixo nível usando ADO.NET e queries SQL puras com o SQLite.
- `DisciplinaDAL`: Uma implementação rápida em memória utilizando `HashSet`.
3. **`Service`**: Camada que centraliza as regras de negócio. Ela **não conhece** o banco de dados real; ela depende estritamente do contrato da interface através de construtores primários (*Primary Constructors*).
4. **`Apresentation`**: O projeto Blazor inicializador. Ela atua como o orquestrador do ecossistema, realizando a Injeção de Dependência e gerenciando o estado interativo das telas.

---

## 📁 Estrutura de Pastas do Projeto

```text
📁 07_mvc_em_csharp/
 ├
 ├──📄 appsettings.json   <--- Centralização da Connection String
 ├── 📁 Db/                     <--- Arquivo banco SQLite (.db)
 ├── 📁 Models/                 <--- Entidades de Domínio
 ├── 📁 Service/                <--- Regras de Negócio 
 ├── 📁 Persistence/            <--- Infraestrutura, Interface e ADO.NET
 └── 📁 Apresentation/          <--- Interface Blazor (Projeto Inicial)
      ├── 📁 Components/Pages/  <--- Páginas Razor (Home.razor)
```

---

## Prinsts Da Interface

Modo de criação de nova Disciplina:

![Modo de Criação](images/create.png)

Modo de atualização de uma Disciplina existente:

![Modo de Atualização](images/update.png)

---

## 🚀 Como Executar o Projeto no Linux

Pré-requisitos: 
Certifique-se de ter o SDK do .NET 10 instalado na sua máquina Linux.

### Passo 1: Clonar o repositório

```bash
git clone https://github.com/DanyloHenrique/MVC_em_Csharp.git
```

### Passo 2: Restaurar as dependências e buildar a solução

```bash
dotnet clean
dotnet restore
dotnet build
```

### Passo 3: Rodar o projeto com Hot Reload

Navegue até a pasta do projeto de Apresentação e inicie o servidor de desenvolvimento:

```bash
cd Apresentation
dotnet watch
```