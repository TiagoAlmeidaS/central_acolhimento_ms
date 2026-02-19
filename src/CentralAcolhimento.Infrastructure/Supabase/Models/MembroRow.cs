using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace CentralAcolhimento.Infrastructure.Supabase.Models;

/// <summary>
/// Modelo Postgrest para a tabela public.membros (snake_case no DB).
/// </summary>
[Table("membros")]
public class MembroRow : BaseModel
{
    [PrimaryKey("id", false)]
    public Guid Id { get; set; }

    [Column("nome")]
    public string Nome { get; set; } = string.Empty;

    [Column("whatsapp")]
    public string Whatsapp { get; set; } = string.Empty;

    [Column("bairro")]
    public string Bairro { get; set; } = string.Empty;

    [Column("perfil_servico")]
    public string PerfilServico { get; set; } = "CasaAberta";

    [Column("limite_acolhimento")]
    public int LimiteAcolhimento { get; set; } = 3;

    [Column("user_id")]
    public Guid? UserId { get; set; }
}
