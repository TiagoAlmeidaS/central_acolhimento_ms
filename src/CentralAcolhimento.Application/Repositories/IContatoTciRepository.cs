using CentralAcolhimento.Domain.Entities;

namespace CentralAcolhimento.Application.Repositories;

public interface IContatoTciRepository
{
    Task<ContatoTci?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<ContatoTci>> ListarAsync(CancellationToken ct = default);
    Task<ContatoTci> InserirAsync(ContatoTci contato, CancellationToken ct = default);
    Task<ContatoTci?> AtualizarAsync(ContatoTci contato, CancellationToken ct = default);
}
