using Bogus;
using CentralAcolhimento.Domain.Entities;
using CentralAcolhimento.Domain.Enums;

namespace CentralAcolhimento.Application.UnitTests.Fakers;

public static class ContatoTciFaker
{
    private static readonly Faker<ContatoTci> Faker = new Faker<ContatoTci>("pt_BR")
        .UseSeed(42)
        .RuleFor(c => c.Id, f => f.Random.Guid())
        .RuleFor(c => c.Nome, f => f.Person.FullName)
        .RuleFor(c => c.Whatsapp, f => f.Phone.PhoneNumber("+5583########"))
        .RuleFor(c => c.StatusVida, f => f.PickRandom<StatusVida>())
        .RuleFor(c => c.ResponsavelId, f => f.Random.Bool(0.4f) ? f.Random.Guid() : null);

    public static ContatoTci Novo() => Faker.Generate();
    public static List<ContatoTci> Novos(int count) => Faker.Generate(count);
}
