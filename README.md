# SI_Bianca_Franca_2026

Sistema de gestão para papelaria (Blazor Server + Dapper + MySQL).

## Requisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- MySQL 8 (e, se quiser, o MySQL Workbench)
- Visual Studio 2022 (opcional — dá para rodar pelo terminal)

## Como rodar

### 1. Criar o banco

Abra o arquivo `documentacao/script-banco.sql` no MySQL Workbench e execute o script inteiro.

Ele cria o banco `papelariabd`, todas as tabelas e os dados iniciais (usuário Admin, países, estados, cidades, métodos e condições de pagamento, clientes, fornecedores, emitentes, transportadoras e unidades de medida).

### 2. Configurar a conexão

No arquivo `SI_Bianca_Franca_2026/appsettings.json`, troque os valores da conexão pelos do seu MySQL:

```json
"DefaultConnection": "Server=localhost;Database=papelariabd;Uid=root;Pwd=SUA_SENHA;"
```

> Para não deixar a senha no arquivo, você pode usar os *User Secrets* do .NET (dentro da pasta `SI_Bianca_Franca_2026`):
>
> ```
> dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=papelariabd;Uid=root;Pwd=SUA_SENHA;"
> ```

### 3. Executar

- **Visual Studio:** abra o `SI_Bianca_Franca_2026.slnx` e aperte **F5**.
- **Terminal:** dentro da pasta `SI_Bianca_Franca_2026`, rode:

```
dotnet run
```

O sistema abre em `https://localhost:7195` (ou `http://localhost:5019`).

> Os ícones e a fonte são carregados da internet; sem conexão o sistema funciona, mas sem ícones.
