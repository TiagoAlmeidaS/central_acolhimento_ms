using CentralAcolhimento.Domain.Entities;
using CentralAcolhimento.Domain.Enums;
using CentralAcolhimento.Application.Repositories;

namespace CentralAcolhimento.Application.UseCases.Membros;

public record AtualizarMembroCommand(
    Guid Id,
    string Nome,
    string Whatsapp,
    string Bairro,
    PerfilServico PerfilServico,
    int LimiteAcolhimento,
    Guid? UserId = null);

public class AtualizarMembroHandler
{
    private readonly IMembroRepository _repository;

    public AtualizarMembroHandler(IMembroRepository repository) => _repository = repository;

    public async Task<Membro?> HandleAsync(AtualizarMembroCommand command, CancellationToken ct = default)
    {
        var existente = await _repository.ObterPorIdAsync(command.Id, ct);
        if (existente is null) return null;

        var atualizado = new Membro
        {
            Id = command.Id,
            Nome = command.Nome,
            Whatsapp = command.Whatsapp,
            Bairro = command.Bairro,
            PerfilServico = command.PerfilServico,
            LimiteAcolhimento = command.LimiteAcolhimento,
            UserId = command.UserId
        };
        return await _repository.AtualizarAsync(atualizado, ct);
    }
}
