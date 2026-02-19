using CentralAcolhimento.Domain.Entities;

namespace CentralAcolhimento.Application.Repositories;

public interface IMembroRepository
{
    Task<Membro?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Membro>> ListarAsync(string? bairro = null, CancellationToken ct = default);
    Task<Membro> InserirAsync(Membro membro, CancellationToken ct = default);
    Task<Membro?> AtualizarAsync(Membro membro, CancellationToken ct = default);
    Task<int> ContarAcolhimentosAtuaisAsync(Guid membroId, CancellationToken ct = default);
}
