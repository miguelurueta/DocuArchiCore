# 16 — Integración del ciclo de respuesta con contexto histórico

## ROL ESPERADO

Arquitecto y desarrollador senior ASP.NET Core/.NET 10, Dapper, procesamiento documental y contexto para agentes. Implementar en repos hermanos, respetando AGENTS. No construir otro histórico ni núcleo OCR.

## CONTEXTO Y FUENTES OBLIGATORIAS

Leer [diagnóstico y decisiones](../../Exploracion/Integracion-Ciclo-Respuesta-Historico.md), [guía general](../../../Implementacion/README.md), [BE-06 formalización](../../../Implementacion/BackEnd/06-BE-confirmacion-formalizacion.md), [BE-14 reversión](../../../Reversion/Prompts/BackEnd/14-BE-reversion-controlada-respuesta.md) y [progreso](../../../Exploracion/Exploracion-Progreso-Formalizacion-React.md).
Contrastar documentación histórica en Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/ y administración en Docs/Architecture/GestionRespuesta/AgenteContext/ContextoHistorico/. Sus prompts describen obligaciones, no acreditan implementación.

Raíz D:/imagenesda/GestorDocumental/DocuArchiCore/: MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/ (fuente incremental, persistencia, lectura), MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/ (Incremental, Backfill, Consulta, Indexacion, DocumentExtraction), DI/controladores en DocuArchi.Api. Inspeccionar integración real del agente y caches/snapshots/evidencias antes de cambiar. Registrar commits/archivos inspeccionados. BD inicialmente solo lectura.

## OBJETIVO

Alimentar automáticamente el contexto histórico con nuevas respuestas formalizadas, retirar de elegibilidad las versiones reversadas y alimentar nuevas versiones conservando radicado e historia. Extracción/indexación asíncronas; exclusión de contenido no vigente efectiva antes de servirlo al agente, aunque el índice esté atrasado.

## DEPENDENCIAS Y ALCANCE

Reutilizar contratos y operación durable 01/02, productores 06/14, servicios históricos/extractores existentes y futura integración OCR de almacenamiento sin asumir que está entregada. Acordar contrato de versión, evento y vigencia antes de implementar productores; este prompt integra consumidor y lectura. No hay dependencia circular: 06 puede persistir obligación mientras consumidor está desactivado, sin informar histórico disponible. Reversión no se activa hasta verificar barrera de vigencia y coordinación con 14.
No alterar política de cierre, aprobación o conservación del expediente; no forzar reindexación general ni tocar tickets de OCR/EMAIL-SERVICE. Migraciones aditivas y operación autorizada; no DDL automático en arranque.

## IMPLEMENTACION REQUERIDA

1. Inventariar disparadores reales, schedulers, tablas, índices, leases, checkpoints, errores y adaptadores antes de añadir componentes. Producir matriz evento fuente -> versión de negocio -> documento(s) -> job -> estado indexación -> lector -> agente. Distinguir capacidades confirmadas de las previstas por otros prompts.
2. Definir contrato interno durable para formalización/reversión/nueva versión: identidad de evento, respuesta, versión de negocio monotónica/ordenable, identidad documental exacta, tipo de cambio, instante real, ámbito y correlación. Nombres y esquema se fijan tras inventario. Misma respuesta y radicado pueden producir varias versiones; ID creciente de respuesta o hash del PDF no identifican por sí solos un cambio de vigencia. No introducir contenido documental, tokens ni datos personales innecesarios en eventos.
3. Conectar BE-06: formalización confirmada y obligación durable coherentes en transacción local cuando comparten recurso; en otra topología implementar captura/reconciliación verificable, sin ventana silenciosa de commit sin obligación. No mantener SQL abierto durante extracción. BE-14 registra revocación de elegibilidad y obligación de actualización sin depender de que la fila conserve FECHA_RESPUETA. Un evento de reversión nunca se pierde por filtro FECHA_RESPUETA IS NOT NULL.
4. Reutilizar worker/cola/outbox existente tras inventario. Procesar fuera del request con lease persistente, idempotencia por evento/version, reintentos acotados y recuperación tras reinicio. Fallo después de efecto requiere reconciliar antes de repetir; no avanzar checkpoint como éxito ni perder filas fallidas por resultados Success=false. Conservar fallidos recuperables y correlación. No requiere pestaña React abierta.
5. Orden de eventos: duplicados no duplican fragmentos/documentos; un evento retrasado de formalización no reactiva versión reversada ni sustituye versión posterior. Verificar identidad de negocio y fence/version tanto al reclamar como al publicar resultados de extracción. OCR que termina tras reversión no vuelve vigente su documento. Probar reversión y nueva formalización aun con el mismo hash de contenido.
6. Extracción reutiliza artefactos/versiones/manifiestos válidos del servicio OCR/DocumentProcessing cuando existan y correspondan a fuente exacta; no duplicar OCR ni declarar calidad/aplicabilidad por existencia de texto. Identificar las APIs/puertos reales y respetar permisos, límites, firma y expediente. No extraer OCR en formalización, GET de progreso ni consulta del agente. Si falta ejecutor, persistir pendiente/bloqueado de integración sin éxito simulado.
7. Implementar modelo de historia versus elegibilidad actual sin inventar columnas existentes. Conservar antecedentes y citas, retirar versión reversada del conjunto válido para generación. Nueva versión mantiene radicado, registra identidad distinta y relación anterior; publicar como disponible solo tras persistencia íntegra de documentos/fragmentos y validaciones de calidad/permisos requeridas. No usar primera/última fila sin criterio de versión demostrado.
8. Adaptar SearchContextAsync/SearchDocumentsAsync y puntos reales de consumo del agente para comprobar vigencia/versión y autorización por fuente. No confiar solo en estado del índice o cache: si la fuente está reversada o su vigencia no es verificable, excluirla o bloquear ese contexto con motivo seguro, nunca presentarla como vigente. Diseñar barrera compartida con BE-14 para que no exista ventana de reversión confirmada con lectura vigente. Sin transacción distribuida, guardar estado transitorio de exclusión antes de confirmar y reconciliar, con comportamiento seguro ante fallos.
9. Inventariar caches, snapshots, citas y resultados de generación/validación. Antes de nueva generación o aceptación/validación revalidar las fuentes efectivamente usadas; evidencias antiguas siguen auditables pero no certifican vigencia actual. No borrar texto previo ni modificar una respuesta formalizada por cambios del histórico. Si el flujo agente aún no implementa estos puntos, dejar integración bloqueada con puertos/contratos y pruebas, no prometer que un simple cambio SQL lo cubre.
10. Corregir detección incremental/reconciliación: mismo ID bajo checkpoint, timestamps iguales, nueva versión y cambio solo de estado deben detectarse por señal durable/version. No basar captura exclusiva en UPDATED_AT sin demostrar que todos los escritores relevantes lo actualizan. Mantener reconciliación acotada y paginada por fuente/version/checkpoint que detecte faltantes y diferencias, incluidas versiones ausentes de la consulta original. No ejecutar backfill global automático.
11. Persistir y exponer por consultas existentes estados de obligación/indexación: pendiente, procesando, disponible, bloqueado/fallido, excluido por reversión según contrato real. Separarlos de respuesta formalizada/cierre/entrega. UI puede mostrar actualización histórica pendiente sin impedir cierre por una extracción lenta. Respetar permisos de administración; la consulta no inicia trabajo ni amplía acceso a documentos.
12. Compatibilidad: inspeccionar filtros por FECHA_RESPUETA y consumidores públicos/históricos. BE-14 limpia FECHA_RESPUETA/HORA_RESPUESTA a NULL y conserva valores previos y estado anterior en auditoría dentro de la misma transacción local, por decisión aprobada. Consumir el evento durable de reversión sin depender de la fecha ni del filtro incremental; no reasignar estados legacy solo para indexar. Verificar contratos/casing y lectores existentes, recuperación de datos anteriores y activación gradual. Antes de habilitar reversión en cualquier entorno demostrar exclusión efectiva con índice deliberadamente atrasado; antes de declarar alimentación automática demostrar ejecución real tras commit.

## ESCENARIOS ESPECIFICOS DE ACEPTACION

- Formalización nueva alimenta histórico y devuelve al agente versión correcta con permisos; OCR pendiente/fallido no revierte respuesta ni bloquea cierre.
- Fallo entre commit y procesamiento, reinicio, lease vencido, entrega duplicada y resultado fallido sin excepción: obligación recuperable sin pérdida.
- Reversión con FECHA_RESPUETA/HORA_RESPUESTA nulas y valores anteriores auditados atómicamente; índice y cache atrasados no sirven versión como vigente.
- Nueva formalización mismo radicado/ID por debajo de checkpoint; estado cambiado con mismo hash; timestamps iguales y múltiples versiones.
- Eventos fuera de orden y OCR terminado después de reversión; ninguna reactivación ni fragmentos de versión vieja mezclados.
- Consulta/generación/validación concurrente con reversión y permisos revocados; citas anteriores auditables pero no certificación automática de vigencia.
- Publicación parcial de documento/fragmentos, proyección atrasada y reconciliación sin duplicación ni backfill general.
- Validar respuesta HTTP serializada, causa conocida/desconocida, sanitización y compatibilidad conforme a ERR-01 a ERR-08; pruebas unit/focal y E2E autorizado con agente real cuando esté disponible. Un mock no acredita entrega end-to-end.

## ESTRUCTURA AFECTADA Y RUTA ESPERADA

Patrón canónico: DocuArchi.Api/Controllers/<Dominio>/<Componente>/, MiApp.DTOs/DTOs/<Dominio>/<Componente>/, MiApp.Models/Models/<Dominio>/<Componente>/, MiApp.Services/Service/<Dominio>/<Componente>/ y MiApp.Repository/Repositorio/<Dominio>/<Componente>/.
Para este paquete resolver Dominio=GestionCorrespondencia y Componente=GestionRespuesta, con subcarpetas Core y la capacidad concreta. Son ubicaciones propuestas para piezas nuevas; ubicar y reutilizar las existentes antes de crear duplicados. No crear una capa si el corte no la necesita.

Revisar Service/GestorDocumental/Editor/ServiceFullSaveEditorDocument.cs, Service/GestorDocumental/Expedientes/CrearExpedienteUseCase.cs, Service/GestorDocumental/AlmacenamientoDocumental/, Service/Workflow/Terminar/ y Repositorio/Workflow/Terminar/. El ejecutor de firma no es el endpoint GET de consulta.

DI mediante DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs; reutilizar GestionCorrespondenciaRespuestaServiceCollectionExtensions cuando corresponda. Program.cs únicamente invoca builder.Services.Add<Modulo>(builder.Configuration), sustituyendo Modulo por la extensión real. Revisar lifetimes, scopes de worker y configuración; no crear nombres literales con placeholders.

## FLUJO OFICIAL Y RESTRICCIONES CRITICAS

Cliente -> Controller -> Service/use case -> Repository -> persistencia -> AppResponses<T>. Controller delgado con [ApiController], [Authorize] y validación de contrato: no SQL, no acceso directo a repositories; delegar a service/use case. Reutilizar [Authorize]/políticas reales y claims; autorización por objeto/empresa/área en backend.
Repository con DapperCrudEngine + QueryOptions y transacciones compartidas existentes. Prohibido SQL concatenado; no introducir Entity Framework. Parametrizar valores y resolver tablas dinámicas solo por catálogo confiable. No mantener transacción durante llamadas externas.

Swagger/OpenAPI documenta request/response, códigos HTTP, errores, autorización, idempotencia y ejemplos sanitizados. Definir rutas finales tras inventario de colisiones y consumidores; no afirmar que una ruta propuesta existe. Los contratos se acuerdan en 01 y se implementan en el corte dueño; no exponer endpoints ficticios que devuelvan éxito.

Reutilizar núcleo de terminación y almacenamiento; no escribir directamente estados Workflow desde otro módulo. Preservar versión y aprobación del documento. No reabrir por constancias o devoluciones. No actualizar datos maestros por corregir el destino de un envío.

EMAIL-SERVICE queda diferido por instrucción del usuario. No modificar sus prompts/tickets ni configurar el proveedor. Conservar intenciones pendientes y contratos de integración, sin fingir envío, entrega o certificación.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API nueva en capacidades nuevas; API existente cuando se amplía un contrato o su manejo de errores. Aplican [ERR-01 a ERR-08](../../../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md). Para cortes internos y verificación, comprobar la propagación hasta la frontera HTTP consumidora; no crear una API solo para cumplir esta sección. Declarar scope y razón por operación en architecture-review.json.apiErrorReview.

ERR-01/02: Separar errors[].Code estable y errors[].UserMessage funcional, conservar message y meta.RequestId. Publicar diagnóstico sanitizado en respuesta HTTP: meta.Metadata.Stage, Operation, TechnicalCode y TechnicalDetail disponibles. No inventar causa desconocida.
ERR-03: Preservar causa y cadena entre repositorio, servicio y frontera HTTP, incluso resultado fallido Success=false. Distinguir causa principal y fallos secundarios de rollback/compensación.
ERR-04: Sanitizacion antes de truncar. No exponer ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces ni datos personales/documentales. Preferir descripciones controladas cuando la limpieza del proveedor no esté garantizada.
ERR-05: Correlacionar respuesta y logs por requestId. Registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.
ERR-06: Diagnóstico seguro disponible en Production, visible en Network, sin depender de stdout ni Development. Console requiere implementación frontend y no se promete automáticamente.
ERR-07: Inspeccionar consumidores, serializadores y resolución de HTTP status; conservar significado de message, códigos y estados existentes. Exigir evidencia y pruebas de compatibilidad. Si ya hay diagnóstico equivalente, documentar contrato alternativo y equivalencia, sin migración general de APIs.
ERR-08: Ejecutar pruebas de contrato, sanitización, propagación de causa, compatibilidad y correlación observable. Inspeccionar código, no solo declaraciones textuales. Reutilizar ErrorCatalog, ErrorDescriptor y ErrorResponseFactory existentes; crear extensiones focales solo si falta cobertura.

Registrar evidencia por requisito en architecture-review.json.apiErrorReview con scope/razón, rutas y hashes SHA256 de código, pruebas y resultados, comandos ejecutados, configuración Production y commits revisados. Incluir la norma y estas obligaciones en cada traspaso a repos hermanos: el AGENTS del coordinador no se hereda. No declarar cumplimiento por PASS textual, compilación o presencia de campos.

## PRUEBAS OBLIGATORIAS

Inventariar primero pruebas existentes en Tools/e2e-agent/ (e2e:inventory o exploración E2E documentada). Reutilizarlas antes de crear nuevas. Ejecutar build y pruebas unit/focal pertinentes, contract HTTP serializado, DI y repository/transacción; E2E en entorno autorizado para el recorrido del corte. Documentar comandos reales y resultados; no inventar evidencia ni activar CI/workflow solo por editar documentación.
Cubrir causa conocida/desconocida, resultado fallido sin excepción, fallo secundario, sanitización antes de truncado, correlación y Production. Incluir regresión del consumidor existente, aislamiento de empresa/área, concurrencia e idempotencia. Las pruebas específicas de este prompt son obligatorias además de esta base.

## DOCUMENTACION TECNICA

Ubicar documentación existente y actualizarla cuando se modifique una capacidad; enlazarla desde el paquete, sin duplicar contratos obsoletos. Para capacidad nueva usar patrón Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ sustituyendo el ticket por el real cuando exista. Mientras no haya ticket, documentar bajo Docs/Architecture/GestionRespuesta/Respuestas/Core/Implementacion/Documentacion/ con subcarpeta del número de prompt; no inventar SCRUM.
Entregar 01-Resumen.md, 02-Cambios-Tecnicos.md, 02-Modelo-De-Requerimientos.md, 03-Funciones.md, 04-Contratos.md, 05-Contratos-Api.md, 05-Pruebas.md, 06-Documento-Tecnico-Frontend.md, 06-Observabilidad.md y 09-Riesgos-Y-Compatibilidad.md.
Diagramas/01-Casos-De-Uso.md, Diagramas/02-Secuencia.md, Diagramas/03-Estados.md y Diagramas/04-Clases.md con Mermaid. Documentar funciones, parámetros, retorno, errores, permisos, transacción, dependencias y recuperación. Para worker incluir configuración, activación, reintento y operación; para persistencia incluir migración y reversión sin pérdida de evidencia. Los nombres son entregables requeridos durante implementación, no archivos runtime ya existentes.

## CRITERIOS DE ACEPTACION

Todos los escenarios específicos y las dependencias del corte tienen evidencia; no hay éxito simulado ni cambio implícito de reglas aprobadas. Contratos/consumidores compatibles o migración explícita aprobada, sin degradar seguridad. No pendientes críticos ocultos bajo una compilación exitosa. Si falta un contrato externo indispensable, documentar bloqueo preciso y completar trabajo independiente sin inventarlo.

## ENTREGABLE FINAL

Archivos modificados por repo, commits inspeccionados, decisiones de compatibilidad, pruebas y resultados, documentación actualizada, revisión ERR-01..08 con evidencia y limitaciones reales. No publicar, desplegar ni modificar Jira por la sola ejecución de este prompt.

