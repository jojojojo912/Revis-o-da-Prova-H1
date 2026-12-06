using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Service.Services;

public class JogoService(IJogoRepository repository) : IJogoService
{
    public IReadOnlyList<Jogo> GetAll() => repository.GetAll();
    public Jogo? GetById(int id) => repository.GetById(id);
    public IReadOnlyList<Jogo> GetByGenero(string genero) => repository.GetByGenero(genero);
    public IReadOnlyList<Jogo> GetAtivos() => repository.GetAtivos();

    public int Add(Jogo jogo)
    {
        Validate(jogo);
        if (repository.ExistsByTitulo(jogo.Titulo.Trim()))
            throw new InvalidOperationException("Já existe um jogo cadastrado com este título.");
        jogo.Titulo = jogo.Titulo.Trim();
        return repository.Add(jogo);
    }

    public bool Update(int id, Jogo jogo)
    {
        Validate(jogo);
        if (repository.GetById(id) is null) return false;
        if (repository.ExistsByTitulo(jogo.Titulo.Trim(), id))
            throw new InvalidOperationException("Já existe um jogo cadastrado com este título.");
        jogo.Id = id;
        jogo.Titulo = jogo.Titulo.Trim();
        return repository.Update(jogo);
    }

    public bool Delete(int id) => repository.Delete(id);

    private static void Validate(Jogo jogo)
    {
        ArgumentNullException.ThrowIfNull(jogo);
        if (string.IsNullOrWhiteSpace(jogo.Titulo) || string.IsNullOrWhiteSpace(jogo.Genero) || string.IsNullOrWhiteSpace(jogo.Desenvolvedora))
            throw new ArgumentException("Título, gênero e desenvolvedora são obrigatórios.");
        if (jogo.AnoLancamento < 1950 || jogo.AnoLancamento > DateTime.UtcNow.Year + 2)
            throw new ArgumentException("Ano de lançamento inválido.");
        if (jogo.Preco < 0) throw new ArgumentException("O preço não pode ser negativo.");
    }
}
