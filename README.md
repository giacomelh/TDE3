# TDE3 — Sistema de Gestão de Loja (.NET MAUI + SQLite)

Aplicação desenvolvida em **C#** e **.NET MAUI 8** com persistência local em **SQLite** para o gerenciamento de clientes, produtos e compras com múltiplos itens. Trabalho Discente Efetivo (TDE 3) da disciplina de Programação Mobile — Ciência da Computação (URI).

## Objetivo

Praticar o desenvolvimento de aplicações em camadas (`Model`, `ModelView`, `View`) utilizando .NET MAUI e banco de dados relacional SQLite local, aplicando validações de regras de negócio no back-end, integridade referencial e operações transacionais.

## Tecnologias utilizadas

- **C#** / **.NET 8** (`net8.0-windows10.0.19041.0`)
- **.NET MAUI** (`Microsoft.Maui.Controls` 8.0.100) + **XAML**
- **SQLite** via `sqlite-net-pcl` (1.9.172) e `SQLiteNetExtensions.Async` (2.1.0)

## Funcionalidades

- **Clientes (`CClienteService` / `ClientePage`):**
  - Cadastro, edição, listagem, exclusão e busca por código ou nome.
  - Validação de nome (até 50 caracteres), RG numérico único (1 a 10 dígitos) e telefone com DDD (10 ou 11 dígitos, formatado automaticamente).
  - Bloqueio de exclusão caso o cliente possua compras registradas.
- **Produtos (`CProdutoService` / `ProdutoPage`):**
  - Cadastro, edição, listagem, exclusão e busca por código ou nome.
  - Validação de nome, tipo, preço maior que zero e estoque não negativo.
  - Bloqueio de exclusão caso o produto esteja vinculado a compras registradas.
- **Compras e Itens (`CCompraService` / `CompraPage`):**
  - Registro, edição, listagem, busca por código e exclusão de compras com múltiplos itens.
  - Agrupamento automático de itens repetidos do mesmo produto na mesma compra.
  - Validação de cliente existente, data não futura e disponibilidade em estoque.
  - Gravação em transação SQLite (`RunInTransactionAsync`) com cálculo automático de valor parcial/total, baixa de estoque na gravação e estorno automático ao estoque em edições e exclusões.

## Capturas de tela

*Capturas de tela ainda não adicionadas ao repositório.*

## Como instalar e executar

### Pré-requisitos

- Windows 10 (build 19041+) ou Windows 11.
- **.NET 8 SDK** com a carga de trabalho `.NET Multi-platform App UI development` (`maui-windows`) ou **Visual Studio 2022+** com suporte a .NET MAUI.

### Executando via linha de comando

```powershell
dotnet restore TDE3.csproj
dotnet build TDE3.csproj -f net8.0-windows10.0.19041.0
dotnet run --project TDE3.csproj -f net8.0-windows10.0.19041.0
```

O banco de dados local `loja.db3` e suas quatro tabelas (`Cliente`, `Produto`, `Compra`, `ItemCompra`) são criados automaticamente na primeira execução dentro de `FileSystem.AppDataDirectory`.

## Organização do projeto

```text
TDE3/
├── Model/
│   └── Modelos.cs            # Entidades SQLite (CCliente, CProduto, CCompra, CItemCompra, CItemView)
├── ModelView/
│   ├── CBancoBase.cs         # Inicialização da conexão SQLite e criação das tabelas
│   ├── CClienteService.cs    # CRUD e validações de clientes
│   ├── CProdutoService.cs    # CRUD e validações de produtos
│   └── CCompraService.cs     # CRUD transacional de compras, itens e controle de estoque
├── View/
│   ├── MenuPage.xaml(.cs)    # Menu principal de navegação
│   ├── ClientePage.xaml(.cs) # Tela de gerenciamento de clientes
│   ├── ProdutoPage.xaml(.cs) # Tela de gerenciamento de produtos
│   └── CompraPage.xaml(.cs)  # Tela de registro e consulta de compras
├── Platforms/Windows/        # Configuração específica da plataforma Windows
├── App.xaml(.cs)
├── AppShell.xaml(.cs)
├── MauiProgram.cs
└── TDE3.csproj
```
