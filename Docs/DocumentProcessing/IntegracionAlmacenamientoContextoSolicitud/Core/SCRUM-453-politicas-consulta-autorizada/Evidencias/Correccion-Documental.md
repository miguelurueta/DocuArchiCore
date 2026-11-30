# Corrección documental posterior al cierre de SCRUM-453

## Motivo y alcance

El usuario señaló que la documentación técnica no cumplía los requisitos. El contraste confirmó que el cierre anterior había dado demasiado peso al PASS del validador: existían inventario y diagramas, pero contratos, guía frontend y explicación técnica no alcanzaban el detalle exigido. Esa conclusión documental fue insuficiente. No se modifica la implementación para corregir este problema.

Revisión del 29 de noviembre de2026 sobre main. Fuentes: [estándar documental de APIs y procesos E2E](../../../../../Architecture/Core/Skills/backend-architecture-review-skill-draft.md), [DOC-01..08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), requisitos/diseño archivados y26 fuentes C# declaradas. Las evidencias runtime anteriores y architecture-review.json archivado se conservan como históricas, sin reescribir sus resultados.

## Hallazgos y correcciones

| Hallazgo confirmado | Requisito afectado | Corrección revisable |
|---|---|---|
|03 solo tenía tabla de dos columnas por capa y párrafos breves | Tabla general obligatoria y detalle técnico multi-repo | Tabla de piezas con repos/rutas/responsabilidades/entradas/salidas/alcance, explicación del flujo, DI y enlaces a fichas/persistencia |
|05 resumía once rutas sin body/response completos ni errores por endpoint | Contratos API: request/response, seguridad, headers, validaciones, success/error/compatibilidad | Once secciones con ejemplos HTTP/JSON, envelope/casing, reglas/códigos/availability, vacío cuando aplica y diccionario de DTOs |
|06 eran cinco párrafos sin tablas ni ejemplos de integración | Guía frontend de15 secciones | Flujos, campos, relaciones entre pasos, revisión/idempotencia, estados UI, errores, ejemplos, tipos/helper y checklist |
|04 inventariaba símbolos pero no bastaba como ficha de función | Responsabilidad, parámetros, retorno, errores, validaciones, dependencias, observabilidad y pruebas por función relevante | Fichas de126 miembros nuevos/modificados con firmas exactas y revisión semántica histórica; inventario522 conserva miembros previos del alcance |
|Persistencia y despliegue estaban dispersos o implícitos | Tablas/columnas/filtros/acceso, transacciones, riesgos/restricciones | Diccionario de tabla nueva, matrices de tablas existentes, CAS/replay/rollback y guía operativa con activación explícita |
|Casos carecían de desarrollo y trazabilidad por RQ | Modelo funcional con actores/pre/postcondiciones/reglas/alternativas/aceptación | RQ-01..10 asociados a código/pruebas; cuatro flujos desarrollados y anexo de firmas exactas |
|Diagrama de clases solo mostraba nueve tipos; secuencia omitía persistencia y respuesta final | Clases de capas/DTOs/modelos, secuencia completa y estados interpretables | Clases ampliadas con relaciones reales; mapa DTO/modelos, secuencia administrativa y lectura con DB/respuesta; estados públicos separados de disponibilidad |
|README mezclaba tareas futuras con cierre consumado | Navegación y estado documental claro | Índice por necesidad y distinción entre implementación cerrada, evidencia histórica y corrección local |

## Precisiones verificadas contra código

- search.total cuenta fragmentos coincidentes autorizados y vigentes; no documentos distintos. La página se calcula después del conjunto completo dentro del presupuesto.
- data usa camelCase explícito, mientras errors[].Code/UserMessage y meta.RequestId/Metadata conservan PascalCase. Los contadores de esta API están en data, no en meta.Total/Page/PageSize.
- HTTP200 puede incluir availability=failed/partial y diagnostics. No debe mostrarse un fallo de extracción como ausencia de coincidencias sin aviso.
-202 confirma aceptación durable. Resume conserva operationId/statusUrl original y checkpoint; el comando privado no es otro recurso público.
- Estado público de retry se proyecta de intención; backfill conserva su estado persistido, incluido pending. No confundir estado de operación con disponibilidad textual.
- Pausar no valida perfil/motor para permitir detener nuevos despachos; guardar política sí valida resolución efectiva. Un trabajo iniciado puede terminar.
- Permiso administrativo no concede lectura; el autorizador común cubre gabinete/existencia con precedencia grupo/usuario. No se afirma una ACL universal de WF/RA/Solicitud.
- El límite temporal es cooperativo; el E2E aislado no acredita capacidad productiva. GET no activa extracción ni publica enlaces.

## Validación y límites de la evidencia

Se ejecuta nuevamente el validador DOC local con Refresh, comprobación de enlaces locales, consistencia de ejemplos JSON/DTO, correspondencia de fichas y sintaxis del ejemplo TypeScript. Comandos, resultados, hashes y alcance se registran en [correccion-documental.json](correccion-documental.json); el reporte DOC nuevo se conserva por separado de documentacion-local.json anterior.

La comprobación complementaria es reproducible con [verificar-contenido.cjs](verificar-contenido.cjs), ejecutándolo con Node desde cualquier ubicación. Es de solo lectura y comprueba enlaces locales, JSON y campos de ejemplos de salida contra el inventario, firmas y presencia de secciones de las fichas. No interpreta los destinos de anchors ni sustituye revisión semántica. Los comandos completos están en07.

La validación DOC comprueba estructura, inventario y referencias del alcance. La revisión de contenido contrasta los puntos anteriores con controller, DTOs, servicios, repositorios y DI. Ninguna acredita por sí sola fidelidad completa del comportamiento ni todas las ramas. No se reejecutan269 pruebas de backend ni once E2E por editar documentación; se enlazan los resultados previos y sus límites en07. El ejemplo TypeScript se verifica sintácticamente; no se declara compilación con tsc ni integración de UI.

Aplicabilidad de ERR/LEG en esta corrección: no se modifica contrato HTTP, manejo runtime de errores ni método C# productivo. Se describe la implementación existente y se enlaza su revisión archivada. Las obligaciones de implementación permanecen documentadas; no se presenta un cambio documental como nueva certificación de esas pruebas. No se añaden tareas CI.

Los cambios quedan en la carpeta propia de453. No se mueve evidencia de450/451/452/488, no se crea worktree, no se altera configuración de API/React/producción ni privacidad remota, y no se publica esta corrección como parte del cierre histórico anterior.
