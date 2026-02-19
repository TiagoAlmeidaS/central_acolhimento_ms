# Persistência - central_acolhimento_ms

A API suporta dois modos de persistência: **in-memory** (padrão) e **Supabase** (PostgreSQL).

## In-Memory (padrão)

Se as chaves `Supabase:Url` e `Supabase:ServiceRoleKey` não estiverem configuradas, a aplicação usa repositórios em memória (`InMemoryMembroRepository`, `InMemoryContatoTciRepository`). Os dados são perdidos ao reiniciar o processo. Útil para desenvolvimento e testes locais.

## Supabase (PostgreSQL)

Para persistir em Supabase:

1. **Schema:** Execute no SQL Editor do Supabase o script do repositório Web: `central_acolhimento_web/docs/database/supabase-schema.sql`. Cria as tabelas `profiles`, `membros`, `contatos_tci`, `interacoes_cuidado` e o trigger de sincronização com `auth.users`.

2. **Configuração:** Defina no `appsettings.json` ou em variáveis de ambiente:
   - `Supabase:Url` — URL do projeto (ex.: `https://xxxx.supabase.co`)
   - `Supabase:ServiceRoleKey` — Service Role Key (não a anon key), para acesso server-side às tabelas.

Exemplo em `appsettings.Development.json` (não versionar a key):

```json
{
  "Supabase": {
    "Url": "https://seu-projeto.supabase.co",
    "ServiceRoleKey": "eyJ..."
  }
}
```

3. **Comportamento:** Com ambas as chaves preenchidas, a API registra o cliente Supabase (singleton), um `IHostedService` que chama `InitializeAsync()` na subida, e os repositórios `SupabaseMembroRepository` e `SupabaseContatoTciRepository`. Os contratos da API (endpoints e DTOs) permanecem iguais; apenas a camada de persistência muda.

## Implementação

- **Infrastructure:** `SupabaseMembroRepository`, `SupabaseContatoTciRepository` (implementam `IMembroRepository` e `IContatoTciRepository`), modelos Postgrest `MembroRow` e `ContatoTciRow` mapeados para as tabelas `membros` e `contatos_tci` (snake_case no DB, enums em texto).
- **Api/Program.cs:** Registro condicional conforme presença de `Supabase:Url` e `Supabase:ServiceRoleKey`.
