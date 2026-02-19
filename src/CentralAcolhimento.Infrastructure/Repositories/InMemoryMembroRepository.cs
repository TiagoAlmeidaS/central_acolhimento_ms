using CentralAcolhimento.Domain.Entities;
using CentralAcolhimento.Application.Repositories;

namespace CentralAcolhimento.Infrastructure.Repositories;

public class InMemoryMembroRepository : IMembroRepository
{
    private readonly InMemoryStore _store;
    private readonly object _lock = new();

    public InMemoryMembroRepository(InMemoryStore store) => _store = store;

    public Task<Membro?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var m = _store.Membros.FirstOrDefault(x => x.Id == id);
            return Task.FromResult(m);
        }
    }

    public Task<IReadOnlyList<Membro>> ListarAsync(string? bairro = null, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var list = string.IsNullOrWhiteSpace(bairro)
                ? _store.Membros.ToList()
                : _store.Membros.Where(m => string.Equals(m.Bairro, bairro.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
            return Task.FromResult<IReadOnlyList<Membro>>(list);
        }
    }

    public Task<Membro> InserirAsync(Membro membro, CancellationToken ct = default)
    {
        lock (_lock)
        {
            _store.Membros.Add(membro);
            return Task.FromResult(membro);
        }
    }

    public Task<Membro?> AtualizarAsync(Membro membro, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var idx = _store.Membros.FindIndex(x => x.Id == membro.Id);
            if (idx < 0) return Task.FromResult<Membro?>(null);
            _store.Membros[idx] = membro;
            return Task.FromResult<Membro?>(membro);
        }
    }

    public Task<int> ContarAcolhimentosAtuaisAsync(Guid membroId, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var count = _store.ContatosTci.Count(c => c.ResponsavelId == membroId);
            return Task.FromResult(count);
        }
    }
}
