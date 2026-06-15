# MauiAppMinhasCompras — Parte II

Aplicativo de **lista de compras** desenvolvido em **.NET MAUI**, com cadastro de produtos e persistência em **SQLite**.

## Sobre o aplicativo

O app funciona como uma lista de compras digital: o usuário cadastra produtos informando descrição, quantidade e preço unitário. É possível listar todos os itens, buscar por nome, somar o valor total da compra, editar e excluir produtos.

### Telas

| Tela | Função |
|------|--------|
| **Lista de Produtos** | Exibe todos os produtos, busca, soma total e exclusão |
| **Cadastro de Produto** | Inserir novo produto ou editar existente |

### Funcionalidades

- CRUD completo de produtos com **SQLite**
- Busca dinâmica no banco enquanto o usuário digita (`SearchBar`)
- Cálculo do valor total da lista (quantidade × preço)
- Exclusão com confirmação via swipe ou menu de contexto
- Atualização automática ao retornar à tela (`OnAppearing`)
- Formatação monetária em cultura **pt-BR**

### Estrutura do projeto

```
MauiAppMinhasCompras/
├── Models/
│   └── Produto.cs              # Propriedade calculada Total
├── Views/
│   ├── ListaProdutos.xaml(.cs)
│   └── CadastroProduto.xaml(.cs)
├── Helpers/
│   └── SQLiteDatabaseHelper.cs
├── App.xaml(.cs)               # Cultura pt-BR e singleton do banco
├── AppShell.xaml(.cs)
└── MauiProgram.cs
```

## Tecnologias utilizadas

- .NET MAUI (.NET 10)
- **SQLite** (`sqlite-net-pcl`)
- `ObservableCollection<Produto>` no code-behind
- Navegação empilhada com `Navigation.PushAsync`
- `ListView` com swipe e menu de contexto
- Atributo `[Ignore]` do SQLite para propriedades calculadas

## Como compilar e executar

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Workload MAUI: `dotnet workload install maui`
- Visual Studio 2022 com suporte a MAUI

### Comandos

```bash
# Compilar
dotnet build MauiAppMinhasCompras.slnx

# Executar no Windows
dotnet run --project MauiAppMinhasCompras/MauiAppMinhasCompras.csproj -f net10.0-windows10.0.19041.0

# Executar no Android
dotnet build MauiAppMinhasCompras/MauiAppMinhasCompras.csproj -t:Run -f net10.0-android
```

No Visual Studio, abra `MauiAppMinhasCompras.slnx`, selecione o alvo e pressione **F5**.

## Conteúdos aprendidos

- Persistência local com **SQLite** e operações CRUD assíncronas
- Modelagem de entidades com propriedades calculadas (`Total = Quantidade × Preco`)
- Uso de `ObservableCollection` para listas dinâmicas na interface
- Ciclo de vida de páginas com `OnAppearing` para recarregar dados
- Navegação entre telas com `Navigation.PushAsync` e `PopAsync`
- Busca com consulta SQL `LIKE` no banco de dados
- Formatação de valores monetários com cultura `pt-BR`
- Exclusão de itens com gestos (swipe) e confirmação do usuário
- Configuração de cultura global no `App.xaml.cs`
- Organização em camadas: Models, Views e Helpers
