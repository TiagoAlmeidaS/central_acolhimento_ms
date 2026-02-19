using CentralAcolhimento.Domain.Entities;
using CentralAcolhimento.Domain.Enums;
using CentralAcolhimento.Application.Repositories;

namespace CentralAcolhimento.Application.UseCases.Membros;

public record CriarMembroCommand(
    string Nome,
    string Whatsapp,
    string Bairro,
    PerfilServico PerfilServico,
    int LimiteAcolhimento,
    Guid? UserId = null);

public class CriarMembroHandler
{
    private readonly IMembroRepository _repository;

    public CriarMembroHandler(IMembroRepository repository) => _repository = repository;

    public async Task<Membro> HandleAsync(CriarMembroCommand command, CancellationToken ct = default)
    {
        var membro = new Membro
        {
            Id = Guid.NewGuid(),
            Nome = command.Nome,
            Whatsapp = command.Whatsapp,
            Bairro = command.Bairro,
            PerfilServico = command.PerfilServico,
            LimiteAcolhimento = command.LimiteAcolhimento,
            UserId = command.UserId
        };
        return await _repository.InserirAsync(membro, ct);
    }
}
