using CentralAcolhimento.Domain.Entities;

namespace CentralAcolhimento.Infrastructure.Repositories;

/// <summary>
/// Store em memória compartilhado para repositórios in-memory (permite ContarAcolhimentosAtuaisAsync).
/// </summary>
public class InMemoryStore
{
    public List<Membro> Membros { get; } = new();
    public List<ContatoTci> ContatosTci { get; } = new();
}
