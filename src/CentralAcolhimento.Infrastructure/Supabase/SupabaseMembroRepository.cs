using CentralAcolhimento.Domain.Entities;
using CentralAcolhimento.Domain.Enums;
using CentralAcolhimento.Application.Repositories;
using CentralAcolhimento.Infrastructure.Supabase.Models;
using Supabase;
using Supabase.Postgrest;

namespace CentralAcolhimento.Infrastructure.Supabase;

public class SupabaseMembroRepository : IMembroRepository
{
    private readonly global::Supabase.Client _client;

    public SupabaseMembroRepository(global::Supabase.Client client) => _client = client;

    public async Task<Membro?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
    {
        var result = await _client.From<MembroRow>()
            .Where(x => x.Id == id)
            .Limit(1)
            .Get(ct);
        var row = result.Models.FirstOrDefault();
        return row is null ? null : ToEntity(row);
    }

    public async Task<IReadOnlyList<Membro>> ListarAsync(string? bairro = null, CancellationToken ct = default)
    {
        var query = _client.From<MembroRow>().Select("*");
        if (!string.IsNullOrWhiteSpace(bairro))
            query = query.Where(x => x.Bairro == bairro.Trim());
        var result = await query.Get(ct);
        return result.Models.Select(ToEntity).ToList();
    }

    public async Task<Membro> InserirAsync(Membro membro, CancellationToken ct = default)
    {
        var row = ToRow(membro);
        row.Id = Guid.NewGuid(); // Postgrest may require PK on insert; DB also has gen_random_uuid()
        var result = await _client.From<MembroRow>().Insert(row, new QueryOptions { Returning = QueryOptions.ReturnType.Representation }, ct);
        var inserted = result.Models.FirstOrDefault();
        if (inserted is null)
            throw new InvalidOperationException("Insert did not return the created membro.");
        return ToEntity(inserted);
    }

    public async Task<Membro?> AtualizarAsync(Membro membro, CancellationToken ct = default)
    {
        var row = ToRow(membro);
        var result = await _client.From<MembroRow>()
            .Where(x => x.Id == membro.Id)
            .Set(x => x.Nome, row.Nome)
            .Set(x => x.Whatsapp, row.Whatsapp)
            .Set(x => x.Bairro, row.Bairro)
            .Set(x => x.PerfilServico, row.PerfilServico)
            .Set(x => x.LimiteAcolhimento, row.LimiteAcolhimento)
            .Set(x => x.UserId, row.UserId)
            .Update(null, ct);
        var updated = result.Models?.FirstOrDefault();
        return updated is null ? null : ToEntity(updated);
    }

    public async Task<int> ContarAcolhimentosAtuaisAsync(Guid membroId, CancellationToken ct = default)
    {
        var result = await _client.From<ContatoTciRow>()
            .Select("id")
            .Where(x => x.ResponsavelId == membroId)
            .Get(ct);
        return result.Models?.Count ?? 0;
    }

    private static Membro ToEntity(MembroRow row) => new()
    {
        Id = row.Id,
        Nome = row.Nome,
        Whatsapp = row.Whatsapp,
        Bairro = row.Bairro ?? string.Empty,
        PerfilServico = Enum.TryParse<PerfilServico>(row.PerfilServico, out var ps) ? ps : PerfilServico.CasaAberta,
        LimiteAcolhimento = row.LimiteAcolhimento,
        UserId = row.UserId
    };

    private static MembroRow ToRow(Membro m) => new()
    {
        Id = m.Id,
        Nome = m.Nome,
        Whatsapp = m.Whatsapp,
        Bairro = m.Bairro,
        PerfilServico = m.PerfilServico.ToString(),
        LimiteAcolhimento = m.LimiteAcolhimento,
        UserId = m.UserId
    };
}
