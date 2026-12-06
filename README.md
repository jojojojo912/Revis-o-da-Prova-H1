# API Catálogo de Jogos

API REST em .NET 8 organizada em Domain, Service, Infra e API. Usa SQLite, Dapper, Repository Pattern e Swagger.

## Executar

Na pasta da solução:

```bash
dotnet restore
dotnet run --project Uniaraxa.API
```

O banco `jogos.db` e a tabela `Jogo` são criados automaticamente. Swagger: `/swagger`.

## Rotas

| Método | Rota | Resultado |
|---|---|---|
| GET | `/api/jogos` | Lista todos os jogos |
| GET | `/api/jogos/{id}` | Busca por ID |
| POST | `/api/jogos` | Cadastra; retorna 201 |
| PUT | `/api/jogos/{id}` | Atualiza; retorna 204 |
| DELETE | `/api/jogos/{id}` | Exclui; retorna 204 |
| GET | `/api/jogos/genero/{genero}` | Filtra por gênero |
| GET | `/api/jogos/ativos` | Lista jogos ativos |

Títulos são únicos sem distinção entre maiúsculas/minúsculas. Duplicidade retorna 409; dados inválidos retornam 400; IDs inexistentes retornam 404.

Importe `postman/Catalogo-Jogos.postman_collection.json` no Postman para executar as chamadas de exemplo.
