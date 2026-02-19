using CentralAcolhimento.Domain.Entities;
using CentralAcolhimento.Application.Repositories;

namespace CentralAcolhimento.Application.UseCases.ContatosTci;

public record ObterContatoTciQuery(Guid Id);

public class ObterContatoTciHandler
{
    private readonly IContatoTciRepository _repository;

    public ObterContatoTciHandler(IContatoTciRepository repository) => _repository = repository;

    public async Task<ContatoTci?> HandleAsync(ObterContatoTciQuery query, CancellationToken ct = default)
        => await _repository.ObterPorIdAsync(query.Id, ct);
}
