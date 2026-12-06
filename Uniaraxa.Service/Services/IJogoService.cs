using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Service.Services;

public interface IJogoService
{
    IReadOnlyList<Jogo> GetAll();
    Jogo? GetById(int id);
    int Add(Jogo jogo);
    bool Update(int id, Jogo jogo);
    bool Delete(int id);
    IReadOnlyList<Jogo> GetByGenero(string genero);
    IReadOnlyList<Jogo> GetAtivos();
}
