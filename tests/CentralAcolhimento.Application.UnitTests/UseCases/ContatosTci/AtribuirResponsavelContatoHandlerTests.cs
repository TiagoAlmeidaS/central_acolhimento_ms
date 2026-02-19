using CentralAcolhimento.Application.Repositories;
using CentralAcolhimento.Application.UseCases.ContatosTci;
using CentralAcolhimento.Domain.Entities;
using CentralAcolhimento.Application.UnitTests.Fakers;
using Moq;
using Xunit;

namespace CentralAcolhimento.Application.UnitTests.UseCases.ContatosTci;

public class AtribuirResponsavelContatoHandlerTests
{
    private readonly Mock<IContatoTciRepository> _contatoRepo;
    private readonly Mock<IMembroRepository> _membroRepo;
    private readonly AtribuirResponsavelContatoHandler _handler;

    public AtribuirResponsavelContatoHandlerTests()
    {
        _contatoRepo = new Mock<IContatoTciRepository>();
        _membroRepo = new Mock<IMembroRepository>();
        _handler = new AtribuirResponsavelContatoHandler(_contatoRepo.Object, _membroRepo.Object);
    }

    [Fact]
    public async Task HandleAsync_QuandoContatoNaoExiste_RetornaErro()
    {
        var contatoId = Guid.NewGuid();
        var membroId = Guid.NewGuid();
        _contatoRepo.Setup(r => r.ObterPorIdAsync(contatoId, It.IsAny<CancellationToken>())).ReturnsAsync((ContatoTci?)null);

        var result = await _handler.HandleAsync(new AtribuirResponsavelContatoCommand(contatoId, membroId));

        Assert.False(result.Sucesso);
        Assert.Equal("Contato não encontrado.", result.MensagemErro);
        _membroRepo.Verify(r => r.ObterPorIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_QuandoMembroNaoExiste_RetornaErro()
    {
        var contato = ContatoTciFaker.Novo();
        var membroId = Guid.NewGuid();
        _contatoRepo.Setup(r => r.ObterPorIdAsync(contato.Id, It.IsAny<CancellationToken>())).ReturnsAsync(contato);
        _membroRepo.Setup(r => r.ObterPorIdAsync(membroId, It.IsAny<CancellationToken>())).ReturnsAsync((Membro?)null);

        var result = await _handler.HandleAsync(new AtribuirResponsavelContatoCommand(contato.Id, membroId));

        Assert.False(result.Sucesso);
        Assert.Equal("Membro não encontrado.", result.MensagemErro);
    }

    [Fact]
    public async Task HandleAsync_QuandoMembroAtingiuLimite_RetornaErro()
    {
        var contato = ContatoTciFaker.Novo();
        var membro = MembroFaker.Novo();
        membro.LimiteAcolhimento = 2;
        _contatoRepo.Setup(r => r.ObterPorIdAsync(contato.Id, It.IsAny<CancellationToken>())).ReturnsAsync(contato);
        _membroRepo.Setup(r => r.ObterPorIdAsync(membro.Id, It.IsAny<CancellationToken>())).ReturnsAsync(membro);
        _membroRepo.Setup(r => r.ContarAcolhimentosAtuaisAsync(membro.Id, It.IsAny<CancellationToken>())).ReturnsAsync(2);

        var result = await _handler.HandleAsync(new AtribuirResponsavelContatoCommand(contato.Id, membro.Id));

        Assert.False(result.Sucesso);
        Assert.Contains("limite de acolhimento", result.MensagemErro);
        _contatoRepo.Verify(r => r.AtualizarAsync(It.IsAny<ContatoTci>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_QuandoValido_AtribuiResponsavelERetornaSucesso()
    {
        var contato = ContatoTciFaker.Novo();
        contato.ResponsavelId = null;
        var membro = MembroFaker.Novo();
        membro.LimiteAcolhimento = 5;
        _contatoRepo.Setup(r => r.ObterPorIdAsync(contato.Id, It.IsAny<CancellationToken>())).ReturnsAsync(contato);
        _membroRepo.Setup(r => r.ObterPorIdAsync(membro.Id, It.IsAny<CancellationToken>())).ReturnsAsync(membro);
        _membroRepo.Setup(r => r.ContarAcolhimentosAtuaisAsync(membro.Id, It.IsAny<CancellationToken>())).ReturnsAsync(1);
        ContatoTci? atualizado = null;
        _contatoRepo
            .Setup(r => r.AtualizarAsync(It.IsAny<ContatoTci>(), It.IsAny<CancellationToken>()))
            .Callback<ContatoTci, CancellationToken>((c, _) => atualizado = c)
            .ReturnsAsync((ContatoTci c, CancellationToken _) => c);

        var result = await _handler.HandleAsync(new AtribuirResponsavelContatoCommand(contato.Id, membro.Id));

        Assert.True(result.Sucesso);
        Assert.NotNull(result.Contato);
        Assert.NotNull(atualizado);
        Assert.Equal(membro.Id, atualizado.ResponsavelId);
        Assert.Equal(contato.Id, result.Contato!.Id);
    }
}
