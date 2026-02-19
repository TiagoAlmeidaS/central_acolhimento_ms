using Microsoft.Extensions.Hosting;

namespace CentralAcolhimento.Infrastructure.Supabase;

/// <summary>
/// Inicializa o cliente Supabase (InitializeAsync) na subida da aplicação.
/// </summary>
public class SupabaseInitializerHostedService : IHostedService
{
    private readonly global::Supabase.Client _client;

    public SupabaseInitializerHostedService(global::Supabase.Client client) => _client = client;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await _client.InitializeAsync();
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
