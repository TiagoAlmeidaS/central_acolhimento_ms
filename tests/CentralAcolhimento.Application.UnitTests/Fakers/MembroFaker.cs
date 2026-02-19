using Bogus;
using CentralAcolhimento.Domain.Entities;
using CentralAcolhimento.Domain.Enums;

namespace CentralAcolhimento.Application.UnitTests.Fakers;

public static class MembroFaker
{
    private static readonly Faker<Membro> Faker = new Faker<Membro>("pt_BR")
        .UseSeed(42)
        .RuleFor(m => m.Id, f => f.Random.Guid())
        .RuleFor(m => m.Nome, f => f.Person.FullName)
        .RuleFor(m => m.Whatsapp, f => f.Phone.PhoneNumber("+5583########"))
        .RuleFor(m => m.Bairro, f => f.Address.StreetName())
        .RuleFor(m => m.PerfilServico, f => f.PickRandom<PerfilServico>())
        .RuleFor(m => m.LimiteAcolhimento, f => f.Random.Int(1, 5))
        .RuleFor(m => m.UserId, f => f.Random.Bool(0.3f) ? f.Random.Guid() : null);

    public static Membro Novo() => Faker.Generate();
    public static List<Membro> Novos(int count) => Faker.Generate(count);
}
