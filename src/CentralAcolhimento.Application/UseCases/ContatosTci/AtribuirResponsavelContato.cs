using CentralAcolhimento.Domain.Entities;
using CentralAcolhimento.Application.Repositories;

namespace CentralAcolhimento.Application.UseCases.ContatosTci;

/// <summary>
/// Atribui um membro como responsável pelo contato, respeitando o limite de acolhimento do membro.
/// </summary>
public record AtribuirResponsavelContatoCommand(Guid ContatoId, Guid MembroId);

public class AtribuirResponsavelContatoResult
{
    public bool Sucesso { get; init; }
    public string? MensagemErro { get; init; }
    public ContatoTci? Contato { get; init; }
}

public class AtribuirResponsavelContatoHandler
{
    private readonly IContatoTciRepository _contatoRepository;
    private readonly IMembroRepository _membroRepository;

    public AtribuirResponsavelContatoHandler(
        IContatoTciRepository contatoRepository,
        IMembroRepository membroRepository)
    {
        _contatoRepository = contatoRepository;
        _membroRepository = membroRepository;
    }

    public async Task<AtribuirResponsavelContatoResult> HandleAsync(AtribuirResponsavelContatoCommand command, CancellationToken ct = default)
    {
        var contato = await _contatoRepository.ObterPorIdAsync(command.ContatoId, ct);
        if (contato is null)
            return new AtribuirResponsavelContatoResult { Sucesso = false, MensagemErro = "Contato não encontrado." };

        var membro = await _membroRepository.ObterPorIdAsync(command.MembroId, ct);
        if (membro is null)
            return new AtribuirResponsavelContatoResult { Sucesso = false, MensagemErro = "Membro não encontrado." };

        var acolhimentosAtuais = await _membroRepository.ContarAcolhimentosAtuaisAsync(command.MembroId, ct);
        if (acolhimentosAtuais >= membro.LimiteAcolhimento)
            return new AtribuirResponsavelContatoResult
            {
                Sucesso = false,
                MensagemErro = $"Membro já atingiu o limite de acolhimento ({membro.LimiteAcolhimento})."
            };

        var atualizado = new ContatoTci
        {
            Id = contato.Id,
            Nome = contato.Nome,
            Whatsapp = contato.Whatsapp,
            StatusVida = contato.StatusVida,
            ResponsavelId = command.MembroId
        };
        var resultado = await _contatoRepository.AtualizarAsync(atualizado, ct);
        return new AtribuirResponsavelContatoResult { Sucesso = true, Contato = resultado };
    }
}
