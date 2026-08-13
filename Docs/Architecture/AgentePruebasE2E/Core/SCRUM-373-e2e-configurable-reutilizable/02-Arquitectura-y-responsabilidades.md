# Arquitectura y responsabilidades

## Separación de responsabilidades

| Componente | Responsabilidad | No hace |
| --- | --- | --- |
| `opsxj:orchestrate:new` | Genera la tarea y exige registrar la decisión E2E. | Ejecutar Node, leer configuración local, login, API o BD. |
| `e2e:inventory` | Lee artefactos versionados y recomienda capacidad reutilizable. | Usar red, secretos, `config.local.json` o reportes locales. |
| `scenario:dry` | Valida un escenario y muestra el plan seguro. | Cargar configuración o llamar a la API. |
| `scenario:run` | Hace login, verifica claims y ejecuta pasos autorizados. | Crear usuarios, cambiar permisos o ejecutar mutaciones sin aprobación. |
| `flow:load` / `probe:load` / `scenario:load` | Programa usuarios virtuales y produce métricas. | Afirmar RBAC multiidentidad con token compartido. |

```mermaid
flowchart LR
  O[opsxj:orchestrate:new] --> T[Tarea con evidencia E2E]
  T --> I[e2e:inventory]
  I --> D{Decisión}
  D -->|Runner vivo| L[Runner focal]
  D -->|OpenAPI| F[flow:dry / flow:auto]
  D -->|RBAC o negativo| S[scenario:dry / scenario:run]
  D -->|Carga| C[flow:load / scenario:load]
  C --> P{--auth-per-user}
  P -->|sí| A[Login aislado por VU]
  P -->|no| J[JWT compartido: carga técnica]
  L --> E[Evidencia sanitizada]
  F --> E
  S --> E
  A --> E
  J --> E
```

## Artefactos reutilizados

- `auth.js` y `httpClient.js`: login JWT y transporte HTTP.
- `contractValidator.js`, `masking.js` y `reporter.js`: contrato, sanitización y evidencia.
- `loadRunner.js`, `loadScheduler.js`, `loadGuards.js` y `loadReporter.js`: carga, límites y métricas.
- Runners `*.live.e2e.test.js`: evidencia específica que el inventario encuentra por convención, no por catálogo manual.
