using CentralAcolhimento.Application.Repositories;
using CentralAcolhimento.Application.UseCases.ContatosTci;
using CentralAcolhimento.Domain.Enums;
using CentralAcolhimento.Application.UnitTests.Fakers;
using Moq;
using Xunit;

namespace CentralAcolhimento.Application.UnitTests.UseCases.ContatosTci;

public class CriarContatoTciHandlerTests
{
    private readonly Mock<IContatoTciRepository> _repository;
    private readonly CriarContatoTciHandler _handler;

    public CriarContatoTciHandlerTests()
    {
        _repository = new Mock<IContatoTciRepository>();
        _handler = new CriarContatoTciHandler(_repository.Object);
    }

    [Fact]
    public async Task HandleAsync_DeveInserirContatoComStatusNovoPorPadrao()
    {
        var contatoFake = ContatoTciFaker.Novo();
        var command = new CriarContatoTciCommand(contatoFake.Nome, contatoFake.Whatsapp);

        _repository
            .Setup(r => r.InserirAsync(It.IsAny<Domain.Entities.ContatoTci>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Domain.Entities.ContatoTci c, CancellationToken _) => c);

        var result = await _handler.HandleAsync(command);

        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(contatoFake.Nome, result.Nome);
        Assert.Equal(StatusVida.Novo, result.StatusVida);
        Assert.Null(result.ResponsavelId);
    }

    [Fact]
    public async Task HandleAsync_ComResponsavelId_PersisteResponsavel()
    {
        var responsavelId = Guid.NewGuid();
        var faker = new Bogus.Faker("pt_BR");
        var command = new CriarContatoTciCommand(
            faker.Person.FullName,
            faker.Phone.PhoneNumber("+5583########"),
            StatusVida.Visitado,
            responsavelId);

        Domain.Entities.ContatoTci? capturado = null;
        _repository
            .Setup(r => r.InserirAsync(It.IsAny<Domain.Entities.ContatoTci>(), It.IsAny<CancellationToken>()))
            .Callback<Domain.Entities.ContatoTci, CancellationToken>((c, _) => capturado = c)
            .ReturnsAsync((Domain.Entities.ContatoTci c, CancellationToken _) => c);

        var result = await _handler.HandleAsync(command);

        Assert.NotNull(capturado);
        Assert.Equal(responsavelId, capturado.ResponsavelId);
        Assert.Equal(StatusVida.Visitado, capturado.StatusVida);
    }
}
