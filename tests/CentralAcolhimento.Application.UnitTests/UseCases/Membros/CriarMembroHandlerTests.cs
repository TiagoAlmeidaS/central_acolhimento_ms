using CentralAcolhimento.Application.Repositories;
using CentralAcolhimento.Application.UseCases.Membros;
using CentralAcolhimento.Domain.Entities;
using CentralAcolhimento.Domain.Enums;
using CentralAcolhimento.Application.UnitTests.Fakers;
using Moq;
using Xunit;

namespace CentralAcolhimento.Application.UnitTests.UseCases.Membros;

public class CriarMembroHandlerTests
{
    private readonly Mock<IMembroRepository> _repository;
    private readonly CriarMembroHandler _handler;

    public CriarMembroHandlerTests()
    {
        _repository = new Mock<IMembroRepository>();
        _handler = new CriarMembroHandler(_repository.Object);
    }

    [Fact]
    public async Task HandleAsync_DeveInserirMembroERetornarComId()
    {
        var faker = new Bogus.Faker("pt_BR");
        var nome = faker.Person.FullName;
        var whatsapp = faker.Phone.PhoneNumber("+5583########");
        var bairro = faker.Address.StreetName();
        var command = new CriarMembroCommand(nome, whatsapp, bairro, PerfilServico.CasaAberta, 3, null);

        Membro? capturado = null;
        _repository
            .Setup(r => r.InserirAsync(It.IsAny<Membro>(), It.IsAny<CancellationToken>()))
            .Callback<Membro, CancellationToken>((m, _) => capturado = m)
            .ReturnsAsync((Membro m, CancellationToken _) => m);

        var result = await _handler.HandleAsync(command);

        Assert.NotNull(capturado);
        Assert.NotEqual(Guid.Empty, capturado.Id);
        Assert.Equal(nome, capturado.Nome);
        Assert.Equal(whatsapp, capturado.Whatsapp);
        Assert.Equal(bairro, capturado.Bairro);
        Assert.Equal(PerfilServico.CasaAberta, capturado.PerfilServico);
        Assert.Equal(3, capturado.LimiteAcolhimento);
        Assert.Null(capturado.UserId);
        _repository.Verify(r => r.InserirAsync(It.IsAny<Membro>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ComDadosFake_DevePersistirCorretamente()
    {
        var membroFake = MembroFaker.Novo();
        var command = new CriarMembroCommand(
            membroFake.Nome,
            membroFake.Whatsapp,
            membroFake.Bairro,
            membroFake.PerfilServico,
            membroFake.LimiteAcolhimento,
            membroFake.UserId);

        _repository
            .Setup(r => r.InserirAsync(It.IsAny<Membro>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Membro m, CancellationToken _) => m);

        var result = await _handler.HandleAsync(command);

        Assert.NotNull(result);
        Assert.Equal(membroFake.Nome, result.Nome);
        Assert.Equal(membroFake.Whatsapp, result.Whatsapp);
        Assert.Equal(membroFake.PerfilServico, result.PerfilServico);
    }
}
