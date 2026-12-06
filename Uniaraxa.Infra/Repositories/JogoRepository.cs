using Dapper;
using Microsoft.Data.Sqlite;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Infra.Repositories;

public class JogoRepository(string connectionString) : IJogoRepository
{
    private const string Columns = "Id, Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo";
    private SqliteConnection OpenConnection() => new(connectionString);

    public IReadOnlyList<Jogo> GetAll()
    {
        using var db = OpenConnection();
        return db.Query<Jogo>($"SELECT {Columns} FROM Jogo ORDER BY Id;").AsList();
    }

    public Jogo? GetById(int id)
    {
        using var db = OpenConnection();
        return db.QuerySingleOrDefault<Jogo>($"SELECT {Columns} FROM Jogo WHERE Id = @Id;", new { Id = id });
    }

    public int Add(Jogo jogo)
    {
        using var db = OpenConnection();
        return db.ExecuteScalar<int>("""
            INSERT INTO Jogo (Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo)
            VALUES (@Titulo, @Genero, @AnoLancamento, @Desenvolvedora, @Preco, @Ativo);
            SELECT last_insert_rowid();
            """, jogo);
    }

    public bool Update(Jogo jogo)
    {
        using var db = OpenConnection();
        return db.Execute("""
            UPDATE Jogo SET Titulo = @Titulo, Genero = @Genero, AnoLancamento = @AnoLancamento,
                Desenvolvedora = @Desenvolvedora, Preco = @Preco, Ativo = @Ativo WHERE Id = @Id;
            """, jogo) > 0;
    }

    public bool Delete(int id)
    {
        using var db = OpenConnection();
        return db.Execute("DELETE FROM Jogo WHERE Id = @Id;", new { Id = id }) > 0;
    }

    public bool ExistsByTitulo(string titulo, int? ignorarId = null)
    {
        using var db = OpenConnection();
        return db.ExecuteScalar<bool>("""
            SELECT EXISTS (SELECT 1 FROM Jogo WHERE Titulo = @Titulo COLLATE NOCASE AND (@IgnorarId IS NULL OR Id <> @IgnorarId));
            """, new { Titulo = titulo, IgnorarId = ignorarId });
    }

    public IReadOnlyList<Jogo> GetByGenero(string genero)
    {
        using var db = OpenConnection();
        return db.Query<Jogo>($"SELECT {Columns} FROM Jogo WHERE Genero = @Genero COLLATE NOCASE ORDER BY Titulo;", new { Genero = genero }).AsList();
    }

    public IReadOnlyList<Jogo> GetAtivos()
    {
        using var db = OpenConnection();
        return db.Query<Jogo>($"SELECT {Columns} FROM Jogo WHERE Ativo = 1 ORDER BY Titulo;").AsList();
    }
}
