using CentralAcolhimento.Application.Repositories;
using CentralAcolhimento.Application.UseCases.Membros;
using CentralAcolhimento.Domain.Entities;
using CentralAcolhimento.Domain.Enums;
using CentralAcolhimento.Application.UnitTests.Fakers;
using Moq;
using Xunit;

namespace CentralAcolhimento.Application.UnitTests.UseCases.Membros;

public class AtualizarMembroHandlerTests
{
    private readonly Mock<IMembroRepository> _repository;
    private readonly AtualizarMembroHandler _handler;

    public AtualizarMembroHandlerTests()
    {
        _repository = new Mock<IMembroRepository>();
        _handler = new AtualizarMembroHandler(_repository.Object);
    }

    [Fact]
    public async Task HandleAsync_QuandoExiste_AtualizaERetorna()
    {
        var existente = MembroFaker.Novo();
        var faker = new Bogus.Faker("pt_BR");
        var command = new AtualizarMembroCommand(
            existente.Id,
            faker.Person.FullName,
            faker.Phone.PhoneNumber("+5583########"),
            faker.Address.StreetName(),
            PerfilServico.Coordenador,
            10,
            null);

        _repository.Setup(r => r.ObterPorIdAsync(existente.Id, It.IsAny<CancellationToken>())).ReturnsAsync(existente);
        _repository.Setup(r => r.AtualizarAsync(It.IsAny<Membro>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Membro m, CancellationToken _) => m);

        var result = await _handler.HandleAsync(command);

        Assert.NotNull(result);
        Assert.Equal(existente.Id, result.Id);
        Assert.Equal(command.Nome, result.Nome);
        Assert.Equal(PerfilServico.Coordenador, result.PerfilServico);
        Assert.Equal(10, result.LimiteAcolhimento);
    }

    [Fact]
    public async Task HandleAsync_QuandoNaoExiste_RetornaNull()
    {
        var id = Guid.NewGuid();
        var command = new AtualizarMembroCommand(id, "Nome", "+5583999999999", "Bairro", PerfilServico.RedeOracao, 2, null);
        _repository.Setup(r => r.ObterPorIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync((Membro?)null);

        var result = await _handler.HandleAsync(command);

        Assert.Null(result);
        _repository.Verify(r => r.AtualizarAsync(It.IsAny<Membro>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
