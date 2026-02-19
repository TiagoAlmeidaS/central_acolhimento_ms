using CentralAcolhimento.Application.Repositories;
using CentralAcolhimento.Application.UseCases.ContatosTci;
using CentralAcolhimento.Domain.Entities;
using CentralAcolhimento.Domain.Enums;
using CentralAcolhimento.Application.UnitTests.Fakers;
using Moq;
using Xunit;

namespace CentralAcolhimento.Application.UnitTests.UseCases.ContatosTci;

public class AtualizarContatoTciHandlerTests
{
    private readonly Mock<IContatoTciRepository> _repository;
    private readonly AtualizarContatoTciHandler _handler;

    public AtualizarContatoTciHandlerTests()
    {
        _repository = new Mock<IContatoTciRepository>();
        _handler = new AtualizarContatoTciHandler(_repository.Object);
    }

    [Fact]
    public async Task HandleAsync_QuandoExiste_AtualizaERetorna()
    {
        var existente = ContatoTciFaker.Novo();
        var faker = new Bogus.Faker("pt_BR");
        var command = new AtualizarContatoTciCommand(
            existente.Id,
            faker.Person.FullName,
            faker.Phone.PhoneNumber("+5583########"),
            StatusVida.Consolidado,
            Guid.NewGuid());

        _repository.Setup(r => r.ObterPorIdAsync(existente.Id, It.IsAny<CancellationToken>())).ReturnsAsync(existente);
        _repository.Setup(r => r.AtualizarAsync(It.IsAny<ContatoTci>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ContatoTci c, CancellationToken _) => c);

        var result = await _handler.HandleAsync(command);

        Assert.NotNull(result);
        Assert.Equal(existente.Id, result.Id);
        Assert.Equal(command.Nome, result.Nome);
        Assert.Equal(StatusVida.Consolidado, result.StatusVida);
        Assert.Equal(command.ResponsavelId, result.ResponsavelId);
    }

    [Fact]
    public async Task HandleAsync_QuandoNaoExiste_RetornaNull()
    {
        var id = Guid.NewGuid();
        var command = new AtualizarContatoTciCommand(id, "Nome", "+5583999999999", StatusVida.Novo, null);
        _repository.Setup(r => r.ObterPorIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync((ContatoTci?)null);

        var result = await _handler.HandleAsync(command);

        Assert.Null(result);
        _repository.Verify(r => r.AtualizarAsync(It.IsAny<ContatoTci>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
