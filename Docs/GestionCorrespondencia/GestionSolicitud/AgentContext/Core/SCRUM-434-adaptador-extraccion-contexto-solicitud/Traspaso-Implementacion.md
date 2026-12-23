# Traspaso SCRUM-434 a repos hermanos

Autorización: continuación del flujo solicitada por el usuario. Rutas confirmadas en Jira y diseño OpenSpec. Repos con código: MiApp.Services y DocuArchi.Api; Core contiene pruebas/documentación. Reutilizar contratos existentes de Repository, Models y DTOs.

Aplicar explícitamente [AGENTS.md](../../../../../../../AGENTS.md) y las normas [LEG-01..08](../../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [DOC-01..08](../../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), [ERR-01..08](../../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md). No se heredan automáticamente en Services/Api. Métodos nuevos/modificados en español, XML útil en interfaces/constructores/métodos, parámetros reales y retornos; excepciones por compatibilidad justificadas por miembro y revisión semántica vigente, sin renombrado general histórico.

No crear colas, motores, tablas, controllers ni copias autoritativas de texto. Preparación permanece dentro del indexador y su CAS existente; lectura online no escribe ni abre originales. Preservar causas y cadenas internas, sanitizar diagnóstico antes de truncar, correlacionar logs/resultado sin secretos ni contenido documental. Compatibilidad HTTP/serialización/Production y pruebas ERR se acreditan por requisito y commits realmente revisados; la integración HTTP futura de 435 no se declara hecha aquí.

Conservar evidencias propias bajo Evidencias/, comandos/TRX/entradas/salidas y SQL antes/después real, sin credenciales. Registrar architecture-review.json.apiErrorReview y codeReadabilityReview con hashes y revisión semántica; DOC radiografia-v1 local con diagramas/miembros/firmas/filtros/visor. CI en cada repositorio con código y reconstrucción final inmutable en Core. No publicar ni integrar sin revisiones y CI exigidas.

Proteger DocuArchi.Api.csproj.user y appsettings.Development.json existentes. El usuario aplica cualquier DDL que llegara a ser necesario; este diseño reutiliza el esquema de 432/433.
