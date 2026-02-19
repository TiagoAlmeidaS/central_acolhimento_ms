using CentralAcolhimento.Domain.Entities;
using CentralAcolhimento.Application.Repositories;

namespace CentralAcolhimento.Application.UseCases.ContatosTci;

public record ListarContatosTciQuery;

public class ListarContatosTciHandler
{
    private readonly IContatoTciRepository _repository;

    public ListarContatosTciHandler(IContatoTciRepository repository) => _repository = repository;

    public async Task<IReadOnlyList<ContatoTci>> HandleAsync(ListarContatosTciQuery query, CancellationToken ct = default)
        => await _repository.ListarAsync(ct);
}
