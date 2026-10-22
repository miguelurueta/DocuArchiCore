## Why

El GET `/api/gestion-expedientes/{idExpediente}` declara 31 propiedades en `ExpedienteDetalleDto`, pero omite doce al consultar/mapear. El resultado entrega null o cero aunque la persistencia tenga datos. Además lee `TIPO_EXPEDIENTE`, mientras el catálogo y edit-model utilizan `RA_TIP_EXPE_ID_TIPO_EXPEDIENTE`. La inspección SQL de solo lectura encontró diferencias entre esas columnas en 278/468 filas y fecha de registro ausente en 101/468; no se consultó la fila del incidente.

## What Changes

- Completar proyección, modelo de lectura privado y mapping del GET existente sin alterar el DTO público.
- Resolver organigrama con la regla de edición y reutilizar un único codec de rowVersion desde una capa permitida.
- Conservar null reales; si fecha_registro falta, detalle devuelve rowVersion null y edición mantiene su protección.
- Preservar códigos y HTTP existentes del GET; añadir diagnóstico seguro en Metadata y correlación del error de lectura conforme ERR-01..08.
- Reutilizar suites y runners reales, comparar todos los campos contra SQL, verificar solo lectura y crear documentación propia SCRUM-429 con referencias a SCRUM-394/402.

## Capabilities

### New Capabilities
- jira-scrum-429: Completitud y diagnóstico compatible del detalle de expediente.

### Modified Capabilities
- None. Se conserva la ruta, las propiedades JSON y las firmas públicas existentes; este delta define el comportamiento corregido del GET.

## Impact

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-429; PR coordinador #723.
- Implementación prevista: MiApp.Repository, MiApp.Services, DocuArchi.Api y Core para pruebas/documentación.
- MiApp.DTOs se consulta y mantiene trazabilidad sin PR vacío; MiApp.Models, Abstractions y React sin implementación.
- Sin DDL ni cambios de datos de negocio, POST/PUT, permisos, retención calculada, almacenamiento o XML. Fixtures de prueba exclusivamente aislados.
- Estado: refinamiento aplicado a artefactos para revisión; no equivale a aprobación de implementación, build o E2E.
- Reglas: `openspec/context/OPSXJ_BACKEND_RULES.md`, `AGENTS.md` y ERR-01..08; se precisan las excepciones heredadas en design.md.
