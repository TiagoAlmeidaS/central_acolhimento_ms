using CentralAcolhimento.Application.Repositories;
using CentralAcolhimento.Application.UseCases.ContatosTci;
using CentralAcolhimento.Application.UnitTests.Fakers;
using Moq;
using Xunit;

namespace CentralAcolhimento.Application.UnitTests.UseCases.ContatosTci;

public class ObterContatoTciHandlerTests
{
    private readonly Mock<IContatoTciRepository> _repository;
    private readonly ObterContatoTciHandler _handler;

    public ObterContatoTciHandlerTests()
    {
        _repository = new Mock<IContatoTciRepository>();
        _handler = new ObterContatoTciHandler(_repository.Object);
    }

    [Fact]
    public async Task HandleAsync_QuandoExiste_RetornaContato()
    {
        var contato = ContatoTciFaker.Novo();
        _repository
            .Setup(r => r.ObterPorIdAsync(contato.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(contato);

        var result = await _handler.HandleAsync(new ObterContatoTciQuery(contato.Id));

        Assert.NotNull(result);
        Assert.Equal(contato.Id, result.Id);
        Assert.Equal(contato.Nome, result.Nome);
    }

    [Fact]
    public async Task HandleAsync_QuandoNaoExiste_RetornaNull()
    {
        var id = Guid.NewGuid();
        _repository
            .Setup(r => r.ObterPorIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Domain.Entities.ContatoTci?)null);

        var result = await _handler.HandleAsync(new ObterContatoTciQuery(id));

        Assert.Null(result);
    }
}
