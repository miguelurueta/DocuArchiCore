# Endurecimiento del Worker — 2026-11-05

Se continúa el cambio en el proyecto principal. Esta etapa modifica MiApp.Services (Worker/proveedor/recuperación/salud), la composición Email de DocuArchi.Api y pruebas/documentación/CI de DocuArchiCore. No modifica endpoints, esquema de negocio, gabinete ni flags de activación.

Resultado final de la suite con MySQL 8.0.45 desechable: **204 aprobadas, 0 fallidas, 2 omitidas, 206 total**. Las omitidas requieren host/base externos: Scrum244ApiE2eTests.EnviarCorreo_EndpointReal_PropagaTrazabilidad y Scrum245LiveDatabaseTests.VerifyPersistedSenderAndNoDuplicateOutbox. Node: **23 pruebas aprobadas, 0 fallidas**. Las suites finales no usaron banderas de generación de inventario.

Compilaron sin errores DocuArchiCore, DocuArchi.Api y AzureServiceBusProbe. Se conservaron advertencias existentes de dependencias/nulabilidad/plataforma; no se declara un sistema libre de vulnerabilidades. OpenSpec estricto pasó.

## Brechas corregidas y evidencia

| Brecha | Cambio / prueba |
|---|---|
| Falla y ausencia confundidas | outbox_read_failed frente a outbox_not_found, sin proveedor y con límite local; MissingAndUnavailableOutboxHaveDistinctBoundedOutcomes. |
| Reintentos renovables | Presupuesto basado en Intento persistido y entregas; recuperación no republica REINTENTO agotado. Casos MaxRetries 0/1/3 y DeliveryCount reiniciado. |
| Exclusión distribuida | Dos Repository/Dapper reales leen la misma versión sobre MySQL; solo uno gana CAS, hay una llamada al proveedor y replay ENVIADO no reenvía. La barrera solo sincroniza lecturas; no simula Dapper ni el UPDATE. |
| Proveedor bloqueado y resultado incierto | Certimail y validaciones locales son definitivos; timeout/excepción de posible aceptación se pone en cuarentena, sin reenvío. Compatibilidad de constructor/Deconstruct y fallback heredado comprobada. |
| Ciclo de vida compartido | Scopes distintos por callback; descarte en éxito, fallo y cancelación; tokens y cierre independiente acotado. |
| Confirmación insegura | Pruebas de fallos Complete/Abandon/DeadLetter verifican un solo settlement; no se fuerza DLQ local tras fallo de una escritura requerida. |
| Configuración y salud | Concurrencia/prefetch separados, opciones inválidas rechazadas, matriz de flags y registro repetido sin duplicados. Salud no envía ni consume. |
| Diagnóstico y métricas | Hosted logs rechazan canarios; métricas usan stage/outcome; duración por etapas y traceparent disponible sin cambiar V1. |
| Documentación divergente | Inventario compilado de Worker/contratos, cinco diagramas y parser Mermaid; negativas de ausencia, sintaxis, símbolo, firma y propietario; CI existente extendida a SCRUM-246. |

## Evidencias y comandos

[Manifiesto, SHAs locales y hashes](Evidencias/worker-hardening/manifest.json), [TRX MySQL](Evidencias/worker-hardening/email-mysql.trx), [Node](Evidencias/worker-hardening/node-final.log), [inventario E2E](Evidencias/worker-hardening/e2e-inventory.log). El inventario E2E genérico no identifica un escenario específico automatizado para SCRUM-246; no se presenta como transporte Azure real.

Comandos usados: `dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj`, runner `Run-LocalMySql.ps1` con MySQL local temporal, `npm.cmd --prefix Tools/documentation-tests test`, `dotnet build` de los tres proyectos citados y `openspec.cmd validate scrum-246-envio-correo-decide-llama-proveedor-emai --strict`. El runner conserva resultados en una base/carpeta temporal y detiene su propio servidor.

## Pendientes concretos

- Azure aislado: cola y DLQ exclusivas, Send+Listen, comprobación MaxDeliveryCount y pruebas reales de renovación/pérdida de lock. El SDK simulado no acredita transporte real.
- Revisión final ligada a commits, SHAs remotos inmutables, reconstrucción completa, CI remota y publicación. Los HEADs guardados son baselines locales con modificaciones sin commit.
- Entorno/alias destino, DDL exclusivamente Email, almacenamiento compartido con permisos, antivirus aprobado, retención/limpieza y actualización de todos los Workers antes de habilitar adjuntos.
- Destinatario de prueba y recepción comprobada. No se envía correo real ni se instala antivirus sin definir el entorno.

La integración documental por trámite sigue diferida por decisión del usuario; Certimail real requiere su contrato oficial. La revisión API de la ampliación previa de adjuntos permanece pendiente del cierre completo; esta etapa es asíncrona y de DI.
