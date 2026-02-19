using CentralAcolhimento.Domain.Entities;
using CentralAcolhimento.Domain.Enums;
using CentralAcolhimento.Application.Repositories;
using CentralAcolhimento.Infrastructure.Supabase.Models;
using Supabase;
using Supabase.Postgrest;

namespace CentralAcolhimento.Infrastructure.Supabase;

public class SupabaseContatoTciRepository : IContatoTciRepository
{
    private readonly global::Supabase.Client _client;

    public SupabaseContatoTciRepository(global::Supabase.Client client) => _client = client;

    public async Task<ContatoTci?> ObterPorIdAsync(Guid id, CancellationToken ct = default)
    {
        var result = await _client.From<ContatoTciRow>()
            .Where(x => x.Id == id)
            .Limit(1)
            .Get(ct);
        var row = result.Models.FirstOrDefault();
        return row is null ? null : ToEntity(row);
    }

    public async Task<IReadOnlyList<ContatoTci>> ListarAsync(CancellationToken ct = default)
    {
        var result = await _client.From<ContatoTciRow>().Select("*").Get(ct);
        return result.Models.Select(ToEntity).ToList();
    }

    public async Task<ContatoTci> InserirAsync(ContatoTci contato, CancellationToken ct = default)
    {
        var row = ToRow(contato);
        row.Id = Guid.NewGuid();
        var result = await _client.From<ContatoTciRow>().Insert(row, new QueryOptions { Returning = QueryOptions.ReturnType.Representation }, ct);
        var inserted = result.Models.FirstOrDefault();
        if (inserted is null)
            throw new InvalidOperationException("Insert did not return the created contato.");
        return ToEntity(inserted);
    }

    public async Task<ContatoTci?> AtualizarAsync(ContatoTci contato, CancellationToken ct = default)
    {
        var row = ToRow(contato);
        var result = await _client.From<ContatoTciRow>()
            .Where(x => x.Id == contato.Id)
            .Set(x => x.Nome, row.Nome)
            .Set(x => x.Whatsapp, row.Whatsapp)
            .Set(x => x.StatusVida, row.StatusVida)
            .Set(x => x.ResponsavelId, row.ResponsavelId)
            .Update(null, ct);
        var updated = result.Models?.FirstOrDefault();
        return updated is null ? null : ToEntity(updated);
    }

    private static ContatoTci ToEntity(ContatoTciRow row) => new()
    {
        Id = row.Id,
        Nome = row.Nome,
        Whatsapp = row.Whatsapp,
        StatusVida = Enum.TryParse<StatusVida>(row.StatusVida, out var sv) ? sv : StatusVida.Novo,
        ResponsavelId = row.ResponsavelId
    };

    private static ContatoTciRow ToRow(ContatoTci c) => new()
    {
        Id = c.Id,
        Nome = c.Nome,
        Whatsapp = c.Whatsapp,
        StatusVida = c.StatusVida.ToString(),
        ResponsavelId = c.ResponsavelId
    };
}
