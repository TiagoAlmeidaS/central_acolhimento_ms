using CentralAcolhimento.Application.Repositories;
using CentralAcolhimento.Application.UseCases.Membros;
using CentralAcolhimento.Application.UnitTests.Fakers;
using Moq;
using Xunit;

namespace CentralAcolhimento.Application.UnitTests.UseCases.Membros;

public class ListarMembrosHandlerTests
{
    private readonly Mock<IMembroRepository> _repository;
    private readonly ListarMembrosHandler _handler;

    public ListarMembrosHandlerTests()
    {
        _repository = new Mock<IMembroRepository>();
        _handler = new ListarMembrosHandler(_repository.Object);
    }

    [Fact]
    public async Task HandleAsync_RetornaListaDoRepositorio()
    {
        var lista = MembroFaker.Novos(5);
        _repository
            .Setup(r => r.ListarAsync(It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(lista);

        var result = await _handler.HandleAsync(new ListarMembrosQuery());

        Assert.NotNull(result);
        Assert.Equal(5, result.Count);
    }

    [Fact]
    public async Task HandleAsync_QuandoVazio_RetornaListaVazia()
    {
        _repository
            .Setup(r => r.ListarAsync(It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Domain.Entities.Membro>());

        var result = await _handler.HandleAsync(new ListarMembrosQuery());

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task HandleAsync_ComBairro_ChamaRepositorioComBairro()
    {
        var bairro = "Sapé";
        var lista = MembroFaker.Novos(2);
        _repository
            .Setup(r => r.ListarAsync(bairro, It.IsAny<CancellationToken>()))
            .ReturnsAsync(lista);

        var result = await _handler.HandleAsync(new ListarMembrosQuery(bairro));

        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        _repository.Verify(r => r.ListarAsync(bairro, It.IsAny<CancellationToken>()), Times.Once);
    }
}
