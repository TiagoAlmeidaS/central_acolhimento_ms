using CentralAcolhimento.Domain.Enums;

namespace CentralAcolhimento.Domain.Entities;

/// <summary>
/// Log de interação de cuidado (SSD: Interacoes_Cuidado).
/// </summary>
public class InteracaoCuidado
{
    public Guid Id { get; set; }
    public Guid ContatoId { get; set; }
    public Guid MembroId { get; set; }
    public TipoInteracao Tipo { get; set; }
    public string? RelatoMetabolico { get; set; }
}
