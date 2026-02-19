using CentralAcolhimento.Application.Repositories;
using CentralAcolhimento.Application.UseCases.Membros;
using CentralAcolhimento.Application.UnitTests.Fakers;
using Moq;
using Xunit;

namespace CentralAcolhimento.Application.UnitTests.UseCases.Membros;

public class ObterMembroHandlerTests
{
    private readonly Mock<IMembroRepository> _repository;
    private readonly ObterMembroHandler _handler;

    public ObterMembroHandlerTests()
    {
        _repository = new Mock<IMembroRepository>();
        _handler = new ObterMembroHandler(_repository.Object);
    }

    [Fact]
    public async Task HandleAsync_QuandoExiste_RetornaMembro()
    {
        var membro = MembroFaker.Novo();
        _repository
            .Setup(r => r.ObterPorIdAsync(membro.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(membro);

        var result = await _handler.HandleAsync(new ObterMembroQuery(membro.Id));

        Assert.NotNull(result);
        Assert.Equal(membro.Id, result.Id);
        Assert.Equal(membro.Nome, result.Nome);
    }

    [Fact]
    public async Task HandleAsync_QuandoNaoExiste_RetornaNull()
    {
        var id = Guid.NewGuid();
        _repository
            .Setup(r => r.ObterPorIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Domain.Entities.Membro?)null);

        var result = await _handler.HandleAsync(new ObterMembroQuery(id));

        Assert.Null(result);
    }
}
