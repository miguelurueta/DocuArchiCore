# Publicación SCRUM-421 — bloqueo externo de CI

Fecha: 2026-10-19. El comando `opsxj:orchestrate:publish -- SCRUM-421 -NonInteractive` pasó los gates locales y publicó la primera dependencia real:

| Repositorio | Estado | Commit de implementación / PR |
|---|---|---|
| MiApp.Models | PR abierto; CI no inició por facturación/límite de cuenta | `a093b3358a8d4683ded2c57332e1574db6fc9ffe`; https://github.com/miguelurueta/MiApp.Models/pull/131 |
| MiApp.Repository | Commit local verificado; publicación pendiente de Models | `bc91825e32079046147adb4f2761b54866da8af4` |
| MiApp.Services | Commit local verificado; publicación pendiente de Models/Repository | `b3f0624f89d5dbda698f766ef11d11c9111439bc` |
| DocuArchiCore | PR coordinador actualizado; CI no inició por el mismo impedimento | https://github.com/miguelurueta/DocuArchiCore/pull/705 |
| DocuArchi.Api / MiApp.DTOs | Trazabilidad; sin PR vacío ni cambios funcionales SCRUM-421 | Composición y contrato verificados localmente |

Las ramas de Repository/Services se trasladaron sobre los squash merges ya integrados de SCRUM-419; comparación de árboles antes/después sin diferencias. Se evita volver a incluir esa implementación en SCRUM-421.

## Evidencia remota

- Models run `39271080636`, check `118123219828`: GitHub informa que el job no inició porque fallaron pagos recientes o debe incrementarse el límite de gasto de la cuenta.
- Core run `39271103170`, check `118123298017`, y tooling check `118123297393`: mismo mensaje de infraestructura. No se produjo un resultado de compilación/tests remotos.
- Evidencia consultada mediante `gh api repos/miguelurueta/<repo>/check-runs/<id>/annotations`; el estado es FAILURE del servicio, **no PASS ni un diagnóstico de fallo del código**.

Verificación local permanece: 433 aprobadas / 0 fallidas / 8 omitidas; 113 focales aprobadas; reconstrucción build/API PASS con advertencias documentadas. Detalle en `07-Pruebas.md`.

## Continuación

Restablecer GitHub Actions en Billing & plans y reejecutar los checks fallidos. Después revisar/integrar Models y continuar la publicación secuencial Repository → Services → coordinador conforme al plan. No se ejecutaron merges, no se cambiaron repositorios privados a públicos, no se omitieron gates ni se archivó el cambio. Las tareas 8.1/8.2 permanecen abiertas mientras falte publicar y entregar la secuencia completa.

`-Resume` es lectura remota y no publica ni integra por sí mismo. El orquestador inicial actualizó sync.md pero dejó las referencias de PR del JSON sin reconciliar; se registraron las referencias observadas de Models #131 y Core #705, sin inventar resultados de validación ni SHA de merge.
