using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace CentralAcolhimento.Infrastructure.Supabase.Models;

/// <summary>
/// Modelo Postgrest para a tabela public.contatos_tci (snake_case no DB).
/// </summary>
[Table("contatos_tci")]
public class ContatoTciRow : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }

    [Column("nome")]
    public string Nome { get; set; } = string.Empty;

    [Column("whatsapp")]
    public string Whatsapp { get; set; } = string.Empty;

    [Column("status_vida")]
    public string StatusVida { get; set; } = "Novo";

    [Column("responsavel_id")]
    public Guid? ResponsavelId { get; set; }
}
