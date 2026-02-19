using CentralAcolhimento.Domain.Entities;
using CentralAcolhimento.Application.Repositories;

namespace CentralAcolhimento.Application.UseCases.Membros;

public record ObterMembroQuery(Guid Id);

public class ObterMembroHandler
{
    private readonly IMembroRepository _repository;

    public ObterMembroHandler(IMembroRepository repository) => _repository = repository;

    public async Task<Membro?> HandleAsync(ObterMembroQuery query, CancellationToken ct = default)
        => await _repository.ObterPorIdAsync(query.Id, ct);
}
