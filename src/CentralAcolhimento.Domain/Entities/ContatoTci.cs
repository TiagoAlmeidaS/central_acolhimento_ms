using CentralAcolhimento.Domain.Enums;

namespace CentralAcolhimento.Domain.Entities;

/// <summary>
/// Convidado/contato TCI (SSD: Contatos_TCI).
/// </summary>
public class ContatoTci
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Whatsapp { get; set; } = string.Empty;
    public StatusVida StatusVida { get; set; }
    public Guid? ResponsavelId { get; set; }
}
