using CentralAcolhimento.Application.Repositories;
using CentralAcolhimento.Application.UseCases.Membros;
using CentralAcolhimento.Application.UseCases.ContatosTci;
using CentralAcolhimento.Infrastructure.Repositories;
using CentralAcolhimento.Infrastructure.Supabase;
using CentralAcolhimento.Domain.Enums;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var supabaseUrl = builder.Configuration["Supabase:Url"];
var supabaseKey = builder.Configuration["Supabase:ServiceRoleKey"];
var useSupabase = !string.IsNullOrWhiteSpace(supabaseUrl) && !string.IsNullOrWhiteSpace(supabaseKey);

if (useSupabase)
{
    builder.Services.AddSingleton<global::Supabase.Client>(_ =>
        new global::Supabase.Client(supabaseUrl!, supabaseKey!));
    builder.Services.AddHostedService<SupabaseInitializerHostedService>();
    builder.Services.AddScoped<IMembroRepository, SupabaseMembroRepository>();
    builder.Services.AddScoped<IContatoTciRepository, SupabaseContatoTciRepository>();
}
else
{
    builder.Services.AddSingleton<InMemoryStore>();
    builder.Services.AddScoped<IMembroRepository>(sp =>
    {
        var store = sp.GetRequiredService<InMemoryStore>();
        return new InMemoryMembroRepository(store);
    });
    builder.Services.AddScoped<IContatoTciRepository>(sp =>
    {
        var store = sp.GetRequiredService<InMemoryStore>();
        return new InMemoryContatoTciRepository(store);
    });
}

// Handlers
builder.Services.AddScoped<CriarMembroHandler>();
builder.Services.AddScoped<ObterMembroHandler>();
builder.Services.AddScoped<ListarMembrosHandler>();
builder.Services.AddScoped<AtualizarMembroHandler>();
builder.Services.AddScoped<CriarContatoTciHandler>();
builder.Services.AddScoped<ObterContatoTciHandler>();
builder.Services.AddScoped<ListarContatosTciHandler>();
builder.Services.AddScoped<AtualizarContatoTciHandler>();
builder.Services.AddScoped<AtribuirResponsavelContatoHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseCors();
app.UseHttpsRedirection();

// --- Membros ---
app.MapPost("/api/membros", async (CriarMembroRequest req, CriarMembroHandler handler, CancellationToken ct) =>
{
    var cmd = new CriarMembroCommand(req.Nome, req.Whatsapp, req.Bairro, (PerfilServico)req.PerfilServico, req.LimiteAcolhimento, req.UserId);
    var membro = await handler.HandleAsync(cmd, ct);
    return Results.Created($"/api/membros/{membro.Id}", membro);
});

app.MapGet("/api/membros/{id:guid}", async (Guid id, ObterMembroHandler handler, CancellationToken ct) =>
{
    var membro = await handler.HandleAsync(new ObterMembroQuery(id), ct);
    return membro is null ? Results.NotFound() : Results.Ok(membro);
});

app.MapGet("/api/membros", async (string? bairro, ListarMembrosHandler handler, CancellationToken ct) =>
{
    var list = await handler.HandleAsync(new ListarMembrosQuery(bairro), ct);
    return Results.Ok(list);
});

app.MapPut("/api/membros/{id:guid}", async (Guid id, AtualizarMembroRequest req, AtualizarMembroHandler handler, CancellationToken ct) =>
{
    var cmd = new AtualizarMembroCommand(id, req.Nome, req.Whatsapp, req.Bairro, (PerfilServico)req.PerfilServico, req.LimiteAcolhimento, req.UserId);
    var membro = await handler.HandleAsync(cmd, ct);
    return membro is null ? Results.NotFound() : Results.Ok(membro);
});

// --- Contatos TCI ---
app.MapPost("/api/contatos-tci", async (CriarContatoTciRequest req, CriarContatoTciHandler handler, CancellationToken ct) =>
{
    var cmd = new CriarContatoTciCommand(req.Nome, req.Whatsapp, (StatusVida)req.StatusVida, req.ResponsavelId);
    var contato = await handler.HandleAsync(cmd, ct);
    return Results.Created($"/api/contatos-tci/{contato.Id}", contato);
});

app.MapGet("/api/contatos-tci/{id:guid}", async (Guid id, ObterContatoTciHandler handler, CancellationToken ct) =>
{
    var contato = await handler.HandleAsync(new ObterContatoTciQuery(id), ct);
    return contato is null ? Results.NotFound() : Results.Ok(contato);
});

app.MapGet("/api/contatos-tci", async (ListarContatosTciHandler handler, CancellationToken ct) =>
{
    var list = await handler.HandleAsync(new ListarContatosTciQuery(), ct);
    return Results.Ok(list);
});

app.MapPut("/api/contatos-tci/{id:guid}", async (Guid id, AtualizarContatoTciRequest req, AtualizarContatoTciHandler handler, CancellationToken ct) =>
{
    var cmd = new AtualizarContatoTciCommand(id, req.Nome, req.Whatsapp, (StatusVida)req.StatusVida, req.ResponsavelId);
    var contato = await handler.HandleAsync(cmd, ct);
    return contato is null ? Results.NotFound() : Results.Ok(contato);
});

app.MapPost("/api/contatos-tci/{contatoId:guid}/atribuir-responsavel/{membroId:guid}", async (Guid contatoId, Guid membroId, AtribuirResponsavelContatoHandler handler, CancellationToken ct) =>
{
    var result = await handler.HandleAsync(new AtribuirResponsavelContatoCommand(contatoId, membroId), ct);
    if (!result.Sucesso)
        return Results.BadRequest(new { result.MensagemErro });
    return Results.Ok(result.Contato);
});

app.Run();

// DTOs para request
record CriarMembroRequest(string Nome, string Whatsapp, string Bairro, int PerfilServico, int LimiteAcolhimento, Guid? UserId);
record AtualizarMembroRequest(string Nome, string Whatsapp, string Bairro, int PerfilServico, int LimiteAcolhimento, Guid? UserId);
record CriarContatoTciRequest(string Nome, string Whatsapp, int StatusVida, Guid? ResponsavelId);
record AtualizarContatoTciRequest(string Nome, string Whatsapp, int StatusVida, Guid? ResponsavelId);
