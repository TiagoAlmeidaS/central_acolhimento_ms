using CentralAcolhimento.Domain.Entities;
using CentralAcolhimento.Application.Repositories;

namespace CentralAcolhimento.Application.UseCases.Membros;

public record ListarMembrosQuery(string? Bairro = null);

public class ListarMembrosHandler
{
    private readonly IMembroRepository _repository;

    public ListarMembrosHandler(IMembroRepository repository) => _repository = repository;

    public async Task<IReadOnlyList<Membro>> HandleAsync(ListarMembrosQuery query, CancellationToken ct = default)
        => await _repository.ListarAsync(query.Bairro, ct);
}
