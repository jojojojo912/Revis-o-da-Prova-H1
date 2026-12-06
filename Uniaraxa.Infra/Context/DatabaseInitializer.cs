using Dapper;
using Microsoft.Data.Sqlite;

namespace Uniaraxa.Infra.Context;

public sealed class DatabaseInitializer(string connectionString)
{
    public void Initialize()
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        connection.Execute("""
            CREATE TABLE IF NOT EXISTS Jogo (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Titulo TEXT NOT NULL COLLATE NOCASE UNIQUE,
                Genero TEXT NOT NULL,
                AnoLancamento INTEGER NOT NULL,
                Desenvolvedora TEXT NOT NULL,
                Preco NUMERIC NOT NULL CHECK (Preco >= 0),
                Ativo INTEGER NOT NULL DEFAULT 1 CHECK (Ativo IN (0, 1))
            );
            """);
    }
}
