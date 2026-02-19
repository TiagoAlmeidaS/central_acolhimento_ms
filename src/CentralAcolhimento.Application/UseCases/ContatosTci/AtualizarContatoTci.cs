using CentralAcolhimento.Domain.Entities;
using CentralAcolhimento.Domain.Enums;
using CentralAcolhimento.Application.Repositories;

namespace CentralAcolhimento.Application.UseCases.ContatosTci;

public record AtualizarContatoTciCommand(
    Guid Id,
    string Nome,
    string Whatsapp,
    StatusVida StatusVida,
    Guid? ResponsavelId = null);

public class AtualizarContatoTciHandler
{
    private readonly IContatoTciRepository _repository;

    public AtualizarContatoTciHandler(IContatoTciRepository repository) => _repository = repository;

    public async Task<ContatoTci?> HandleAsync(AtualizarContatoTciCommand command, CancellationToken ct = default)
    {
        var existente = await _repository.ObterPorIdAsync(command.Id, ct);
        if (existente is null) return null;

        var atualizado = new ContatoTci
        {
            Id = command.Id,
            Nome = command.Nome,
            Whatsapp = command.Whatsapp,
            StatusVida = command.StatusVida,
            ResponsavelId = command.ResponsavelId
        };
        return await _repository.AtualizarAsync(atualizado, ct);
    }
}
