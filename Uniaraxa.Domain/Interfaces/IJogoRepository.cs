using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IJogoRepository
{
    IReadOnlyList<Jogo> GetAll();
    Jogo? GetById(int id);
    int Add(Jogo jogo);
    bool Update(Jogo jogo);
    bool Delete(int id);
    bool ExistsByTitulo(string titulo, int? ignorarId = null);
    IReadOnlyList<Jogo> GetByGenero(string genero);
    IReadOnlyList<Jogo> GetAtivos();
}
