using CentralAcolhimento.Domain.Entities;
using CentralAcolhimento.Domain.Enums;
using CentralAcolhimento.Application.Repositories;

namespace CentralAcolhimento.Application.UseCases.ContatosTci;

public record CriarContatoTciCommand(
    string Nome,
    string Whatsapp,
    StatusVida StatusVida = StatusVida.Novo,
    Guid? ResponsavelId = null);

public class CriarContatoTciHandler
{
    private readonly IContatoTciRepository _repository;

    public CriarContatoTciHandler(IContatoTciRepository repository) => _repository = repository;

    public async Task<ContatoTci> HandleAsync(CriarContatoTciCommand command, CancellationToken ct = default)
    {
        var contato = new ContatoTci
        {
            Id = Guid.NewGuid(),
            Nome = command.Nome,
            Whatsapp = command.Whatsapp,
            StatusVida = command.StatusVida,
            ResponsavelId = command.ResponsavelId
        };
        return await _repository.InserirAsync(contato, ct);
    }
}
