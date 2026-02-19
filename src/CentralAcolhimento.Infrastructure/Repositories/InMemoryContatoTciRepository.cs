using CentralAcolhimento.Domain.Entities;
using CentralAcolhimento.Application.Repositories;

namespace CentralAcolhimento.Infrastructure.Repositories;

public class InMemoryContatoTciRepository : IContatoTciRepository
{
    private readonly InMemoryStore _store;
    private readonly object _lock = new();

    public InMemoryContatoTciRepository(InMemoryStore store) => _store = store;

    public Task<ContatoTci?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var c = _store.ContatosTci.FirstOrDefault(x => x.Id == id);
            return Task.FromResult(c);
        }
    }

    public Task<IReadOnlyList<ContatoTci>> ListarAsync(CancellationToken ct = default)
    {
        lock (_lock)
        {
            return Task.FromResult<IReadOnlyList<ContatoTci>>(_store.ContatosTci.ToList());
        }
    }

    public Task<ContatoTci> InserirAsync(ContatoTci contato, CancellationToken ct = default)
    {
        lock (_lock)
        {
            _store.ContatosTci.Add(contato);
            return Task.FromResult(contato);
        }
    }

    public Task<ContatoTci?> AtualizarAsync(ContatoTci contato, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var idx = _store.ContatosTci.FindIndex(x => x.Id == contato.Id);
            if (idx < 0) return Task.FromResult<ContatoTci?>(null);
            _store.ContatosTci[idx] = contato;
            return Task.FromResult<ContatoTci?>(contato);
        }
    }
}
