using CentralAcolhimento.Domain.Enums;

namespace CentralAcolhimento.Domain.Entities;

/// <summary>
/// Membro da Rede de Cuidado (SSD: Membros).
/// </summary>
public class Membro
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Whatsapp { get; set; } = string.Empty;
    public string Bairro { get; set; } = string.Empty;
    public PerfilServico PerfilServico { get; set; }
    public int LimiteAcolhimento { get; set; }
    public Guid? UserId { get; set; }
}
