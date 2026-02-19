# Documentação - Central de Acolhimento (MS)

Este repositório contém o **central_acolhimento_ms**: microserviço .NET 9 responsável pela orquestração das regras de negócio, webhooks e integração com a Evolution API (WhatsApp).

## Índice

- [System Design Document (SSD)](architecture/system-design-document.md) — Visão geral do ecossistema, arquitetura, modelagem de dados, requisitos não funcionais e roadmap. Documento mestre compartilhado com o projeto Web; alterações devem ser refletidas em ambos os repositórios.
- [Design de Autenticação](architecture/auth-design.md) — Login (Google, Email/Senha), perfil (Nome, Localidade: Igreja e Estado) e mapeamento com .NET 9 e Supabase.
- [Casos de Uso e Endpoints](apis/use-cases-e-endpoints.md) — Casos de uso (Membros, Contatos TCI), endpoints da API e testes unitários (Bogus).
- [Persistência (In-Memory e Supabase)](infrastructure/persistence.md) — Configuração de repositórios em memória ou Supabase (PostgreSQL).

## Estrutura futura (estilo Backstage)

Conforme novas APIs e integrações forem implementadas, a documentação será organizada em:

- **apis/** — Catálogo de endpoints expostos e contratos da Web API (em uso: use-cases-e-endpoints.md).
- **services/** — Documentação de serviços internos e integrações (Supabase, Evolution API).
- **adr/** — Architecture Decision Records (decisões de design e arquitetura).
