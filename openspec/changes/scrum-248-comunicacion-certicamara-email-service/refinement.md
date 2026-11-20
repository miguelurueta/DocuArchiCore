# Inicio de implementacion SCRUM-248

Fecha: 2026-11-20. Rama coordinadora: scrum-248-comunicacion-certicamara-email-service. Tipo: proceso backend asincrono sobre motor existente; sin nueva API ni frontend.

## Revision de base

| Repo | HEAD inspeccionado | Responsabilidad y rutas existentes |
|---|---|---|
| DocuArchiCore | 95642552baad21d9d769aad19568a8635cf8e432 | OpenSpec, tests/EmailRepository.Tests y Docs/Email/Despacho/Core/SCRUM-248-proveedor-certimail/ |
| MiApp.Services | 70004eeb1f24926c9d9d3788bbc70f9e5258df5a | Service/Email/CertimailEmailProvider.cs; IEmailProvider.cs; Queue/ProcesadorMensajeCorreo.cs |
| MiApp.Repository | 363fa02822a0175834afcb2ffc904e9adc51cf26 | Repositorio/Email/IRepositorioCorreo.cs y RepositorioCorreo.cs |
| MiApp.Models | 673f1303713e4e5af1d7863bd018ae65d64b4110 | Models/Email/RaEmailOutbox.cs y RaEmailEvidenciaCertificada.cs |
| MiApp.DTOs | 832aa42183e3f6f966ce532f516fd372bf1e7ab8 | DTOs/Email/Queue/EmailQueueMessageV1.cs; conservar contrato |
| DocuArchi.Api | 4bda047f6f59d810d1ca9d7930f66a948101721a | Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs; sin nuevos endpoints |

Los satelites permanecen en main y sin cambios rastreados al iniciar la inspeccion. Estos HEAD son locales; no se declara sincronizacion remota nueva. La clasificacion automatica traceability_only describe el estado inicial, no una autorizacion para modificar/publicar satelites. Antes de editar sus fuentes se debe actualizar de forma consistente el plan de impacto y orchestration-state.json y preparar ramas de implementacion.

## Hallazgos comprobados

- CertimailEmailProvider.SendAsync(RaEmailOutbox, CancellationToken) devuelve CERTIMAIL_INTEGRATION_BLOCKED y PermanentFailure=true; no transporta mensajes.
- EmailProviderResult e IEmailProvider son contratos existentes; EmailProviderResolver comparte archivo con el proveedor. No reemplazarlos ni duplicar el Worker.
- ProcesadorMensajeCorreo reclama ENVIANDO con actualizacion condicional, resuelve el proveedor y conserva ENVIO_INCIERTO ante resultado desconocido o aceptacion seguida de fallo de persistencia.
- RegistrarEvidenciaCertificadaAsync delega en InsertAsync; ActualizarEvidenciaCertificadaAsync en UpdateAsync; ObtenerEvidenciasPorMessageIdAsync es una consulta paginada. Ninguno demuestra reserva atomica de evidencia junto a Outbox.
- El modelo admite CertimailMessageId y fechas/documentos legales nulos. No se deben fabricar para habilitar envio.
- tests/EmailRepository.Tests/Database/schema.sql contiene indices ordinarios de evidencia y una FK a Outbox, pero no una clave unica de operacion/destinatario. Es una fixture de pruebas, no DDL contrastado del ambiente real.
- AddEmailDispatchEngine ya registra un IEmailProvider Certimail y el resolver; no tiene un health check Certimail. La salud ACS y Worker se mantienen.
- La busqueda local en Docs/Email y Docs/Architecture/GestionRespuesta encontro referencias internas; no un contrato oficial verificable del servicio contratado.

## Dependencias que bloquean el transporte

1. Manual/especificacion oficial con fuente y version: transporte contratado, host/puerto o URL, TLS/autenticacion, autorizacion de emisor, limites y cuotas.
2. Regla exacta de destinatario certificado: sufijo confirmado, To/Cc/Bcc, normalizacion y deduplicacion. .rcs2.biz no esta confirmado.
3. Respuesta de aceptacion/rechazo, identificadores por mensaje/destinatario, aceptacion parcial si existe e idempotencia remota documentada.
4. DDL real de ra_email_outbox y ra_email_evidencia_certificada, indices, motor/collation/version y aislamiento por alias/empresa. No se solicita crear un modelo nuevo; se requiere contrastar el existente.

El transporte debe seguir cerrado hasta resolver estos puntos. Timeout/perdida de ACK no equivalen a rechazo seguro. La recuperacion de evidencia tras aceptacion no puede consistir en reenviar. PENDIENTE/ENVIADO no acreditan entrega, apertura ni sello juridico.

## Arquitectura y rutas

Se leyo Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md. Aplican openspec/context/OPSXJ_BACKEND_RULES.md, DapperCrudEngine + QueryOptions, interfaces y DI modular en la extension existente; no SQL en servicios ni persistencia en transporte. No se crean Controllers, DTOs de cola o modelos nuevos para resolver este ticket. Las rutas nuevas de mapper/wrapper/salud se definiran al confirmar contrato y dependencias.

En traspasos a satelites incluir AGENTS.md del coordinador y las normas LEG-01..08 (Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), DOC-01..08 (Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) y ERR-01..08 (Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md). No se heredan automaticamente. No cambiar Program.cs con registros individuales. apiErrorReview.scope previsto: not_applicable, porque no se modifican endpoints ni manejo HTTP; revaluar si el alcance cambia. Esta revision inicial no es aprobacion arquitectonica final.

## Pruebas y documentacion

Se revisaron referencias vigentes de SCRUM-245/246 y SCRUM-247. Sus diagramas se conservan. La documentacion del delta ira en Docs/Email/Despacho/Core/SCRUM-248-proveedor-certimail/. No crear documento frontend o endpoints para cumplir una plantilla.

Inventario ejecutado: npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-248 --format json. Exit code 0, modo local_read_only, tres referencias documentales y specificCoverageFound=false. No encontro escenario E2E Certimail. Decision: pruebas de proveedor/Worker simuladas y MySQL desechable para concurrencia tras confirmar contrato/DDL; E2E externo bloqueado hasta contar ademas con credenciales privadas y destinatarios/remitente autorizados. El inventario no ejecuta envios.

La regresion focal de base se registra por separado con su resultado real. No se acredita build de solucion completa, validacion documental final, integracion Certimail o persistencia concurrente nueva mediante esa regresion.
