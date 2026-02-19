using CentralAcolhimento.Application.Repositories;
using CentralAcolhimento.Application.UseCases.ContatosTci;
using CentralAcolhimento.Application.UnitTests.Fakers;
using Moq;
using Xunit;

namespace CentralAcolhimento.Application.UnitTests.UseCases.ContatosTci;

public class ListarContatosTciHandlerTests
{
    private readonly Mock<IContatoTciRepository> _repository;
    private readonly ListarContatosTciHandler _handler;

    public ListarContatosTciHandlerTests()
    {
        _repository = new Mock<IContatoTciRepository>();
        _handler = new ListarContatosTciHandler(_repository.Object);
    }

    [Fact]
    public async Task HandleAsync_RetornaListaDoRepositorio()
    {
        var lista = ContatoTciFaker.Novos(4);
        _repository
            .Setup(r => r.ListarAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(lista);

        var result = await _handler.HandleAsync(new ListarContatosTciQuery());

        Assert.NotNull(result);
        Assert.Equal(4, result.Count);
    }

    [Fact]
    public async Task HandleAsync_QuandoVazio_RetornaListaVazia()
    {
        _repository
            .Setup(r => r.ListarAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Domain.Entities.ContatoTci>());

        var result = await _handler.HandleAsync(new ListarContatosTciQuery());

        Assert.NotNull(result);
        Assert.Empty(result);
    }
}
