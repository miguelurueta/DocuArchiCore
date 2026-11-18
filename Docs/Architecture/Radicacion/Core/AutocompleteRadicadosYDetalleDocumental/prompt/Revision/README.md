# Revisión local de los once prompts

Fecha: 2026-11-06. Alcance: redacción e instrucciones textuales de los prompts. No se implementaron funcionalidades ni se ejecutaron sus pruebas de aceptación.

## Revisión vigente y publicación backend

El 2026-11-11 se actualizaron SCRUM-496 y SCRUM-491 por solicitud del usuario. El orden vigente es BE-06 antes de BE-01. BE-06 entrega el selector operativo único por dirección y BE-01 reutiliza su contrato al resolver tabla e identidad documental explícita e histórica. Ambos textos superaron prompt-review con cero bloqueantes y cero MAJOR mediante los planes de actualización 149264b1-db3c-4358-8186-b065068bb1fb y 24534eb6-fb40-4beb-bbd4-2e157a7a2dea. El resumen vigente y los dos informes *.jira-plan-review.json reflejan estas fuentes. Los textos, informes y resumen anteriores se conservan en Historico-antes-delimitar-BE01-BE06-2026-11-11.

La [evidencia de actualización](actualizacion-jira-be01-be06-2026-11-11.json) acredita contenido, seis vínculos y preservación de los cinco anteriores, estado, asignación, sprint y demás campos inspeccionados. La respuesta inicial del vínculo adicional se reconcilió mediante verify/resume del mismo plan. La validación corresponde a redacción y actualización de tickets existentes; la implementación y sus pruebas runtime conservan su estado pendiente.

BE-01..06 se registraron con opsxj:jira-batch en SCRUM-491..496, sprint CORRECION-RADICACION (1892), plan 060a043a-2c3e-44d6-81d6-5c23c33e106d. El plan ejecutó prompt-review sobre cada fuente congelada: los seis PASS tienen cero bloqueantes y cero MAJOR. Las revisiones originales de BE-01 y BE-06 se conservan en el histórico indicado y las de BE-02..05 permanecen en sus archivos *.jira-plan-review.json. El resumen vigente referencia la revisión actual de cada fuente/hash; los *.prompt-review.json anteriores son históricos para sus respectivos textos.

Se añadieron metadata de dependencias y estado pendiente de ejecución. BE-06 se compactó para el límite de descripción ADF, conservando las veinte filas PD/E2E por servicio y los cuatro escenarios transversales. Las fuentes/reportes/resumen previos se preservan en Historico-antes-registro-jira-backend. La [evidencia de registro](registro-jira-backend.json) contiene destino, claves, hashes y verificación de contenido/dependencias. Los cinco prompts frontend conservaron sus hashes y no se publicaron.

Las confirmaciones de vínculos se reconciliaron con verify/resume del mismo plan, sin recrear tickets ni repetir escrituras inciertas. La verificación remota confirma publicación; no certifica implementación ni E2E de las APIs.

## Revisión vigente de portabilidad frontend

Por instrucción del usuario, FE-01 a FE-05 se reescribieron como archivos autocontenidos para ejecutar en el workspace React donde se entreguen. Incluyen contratos, ejemplos, tareas, errores y criterios de aceptación sin enlaces, rutas ni herramientas de este repositorio, ni lectura obligatoria de otros prompts. Se registran los hashes y comprobaciones actuales en la [revisión de portabilidad](revision-portabilidad-frontend.json) y el [resumen vigente](resumen-prompt-review.json).

No se aplica a estos textos nuevos el resultado automático de sus versiones previas. BE-02/03/04 conservan sus PASS para textos sin cambios. BE-01 y BE-05 incorporan ahora la política aprobada de plantilla activa por dirección: se repitió prompt-review y ambos obtuvieron PASS textual con cero bloqueantes y cero MAJOR. Sus textos/reportes anteriores y el resumen previo se conservan en Historico-antes-politica-plantilla-activa. La revisión frontend vigente comprueba instrucciones y portabilidad, no implementación ni runtime; sus cinco archivos permanecen intactos.

## Resultado automático histórico

Se incorporó BE-06 para corregir el selector de plantilla predeterminada y sus diez servicios consumidores sin cambiar contratos HTTP ni frontend. Su revisión textual vigente obtuvo PASS, cero bloqueantes y cero MAJOR; consta en BE-06-correccion-plantilla-predeterminada.prompt-review.json y el resumen vigente. La primera redacción, su resultado inicial y el resumen previo a incorporar BE-06 se conservan en Historico-redaccion-inicial-BE-06. La revisión no certifica implementación ni pruebas runtime; los cinco prompts frontend permanecen intactos.

Por solicitud posterior del usuario, BE-06 incorpora E2E-PD-01..14 obligatorias para los diez servicios y once combinaciones HTTP, con fixtures aislados, persistencia verificada, recorrido integrado, errores y concurrencia. El texto/reporte/resumen anteriores se conservan en Historico-BE-06-antes-E2E-completo. Se ejecutaron únicamente inventarios locales de runners para radicacion y fecha limite; estos no llaman APIs ni acreditan E2E. La ampliación es un requisito del prompt para su implementación futura.

La restricción posterior de conservar contratos HTTP y evitar cambios frontend se incorporó a BE-01 y a exploración 7.1. Su versión/reporte previo y el resumen anterior se preservan en Historico-antes-restriccion-contratos-http. La revisión vigente de BE-01 corresponde al texto que exige acreditar la fuente interna de dirección por consumidor y prohíbe añadir parámetros públicos. BE-05 conserva su contrato nuevo previamente acordado; los archivos frontend permanecen intactos.

BE-01 incorpora además la aclaración funcional de que saliente todavía no está implementado: el flujo entrante actual puede aportar su contexto internamente, manteniendo compartido el resolver y pendientes las decisiones de integración saliente. El texto/reporte anterior y su resumen se conservan en Historico-antes-aclaracion-flujo-entrante. La revisión vigente se refiere a esta redacción documental, sin afirmar implementación ni compatibilidad runtime.

Antes de la conversión autocontenida se ejecutó opsxj:prompt-review sobre cada archivo. El [resumen anterior](Historico-frontend-con-referencias/resumen-prompt-review.json) conserva comando, código de salida, estado, conteos, reporte y SHA256 de aquellos textos. Los reportes y copias exactas de los prompts frontend anteriores se preservan en Historico-frontend-con-referencias; los reportes FE del nivel raíz también corresponden a esa versión histórica.

| Grupo | Resultado |
|---|---|
| BE-01 a BE-05 | Cinco PASS textuales, sin bloqueantes ni MAJOR. |
| FE-01 a FE-05 | Cinco FAIL automáticos, cada uno con 15 bloqueantes y cuatro MAJOR de reglas backend. No se presentan como PASS. |

Cada reporte individual se conserva con el nombre del prompt terminado en .prompt-review.json. La herramienta genera un reporte central que se copió tras cada ejecución; el resumen no sustituye esos resultados.

## Revisión manual histórica de aplicabilidad frontend

La herramienta general detecta menciones a APIs, repositorios y DI y exige reglas de controllers, atributos, DapperCrudEngine, QueryOptions, ErrorCatalog/ErrorDescriptor/ErrorResponseFactory servidor y composición DI incluso en textos que declaran Tipo: frontend y prohíben modificar backend.

También pide campos de observabilidad del servidor como usuarioId, durationMs, errorCode y metaStatus. La sanitización está prescrita en los textos React, aunque el control genérico no reconoce todas las formulaciones/acentos en esa rama.

Se inspeccionaron individualmente alcance, tareas, dependencias, contratos y criterios de FE-01..05 y se registró la [revisión manual anterior](Historico-frontend-con-referencias/revision-manual-frontend.json), ligada a sus hashes anteriores. El resultado es coherencia de aquella redacción con responsabilidad exclusivamente React; no es PASS automático, dispensa de un gate de publicación, ni aceptación runtime. No se amplió frontend a implementar .NET para satisfacer patrones fuera de alcance.

Los prompts exigen Code/UserMessage/RequestId y tratamiento seguro de errores, 401/403, cancelación y datos sensibles. Las obligaciones servidor y evidencia ERR quedan en los prompts backend correspondientes, cuyos contratos reales deben entregarse a React.

## Límites y pendientes

El PASS textual backend acredita únicamente instrucciones. La política de dirección y plantilla activa se cerró en exploración 7.1 usando Tipo_Plantilla y los valores RADICACION ENTRANTE/SALIENTE reconocidos en código; su implementación y la verificación del entorno siguen pendientes. Acceso a acumulación, cambio de plantilla y compatibilidad de longitudes/referencias siguen según el índice y la exploración. Cualquier gate requerido para publicar deberá resolverse en su flujo con evidencia real y revisión de alcance; estos artefactos no autorizan publicación.

No se modificó el revisor para evitar hallazgos, no se ejecutaron APIs ni se cambió código de aplicación durante la preparación. Los diagnósticos y pruebas históricas de la exploración conservan resultados y alcance independientes.

La validación anterior comprobó que el checkout React original ya no estaba disponible y dejó 16 referencias históricas externas pendientes de revalidación. Esto se conserva como observación de la exploración, sin redirigir sus fuentes a una copia fechada. Los prompts frontend vigentes usan el workspace React donde se ejecuten; no dependen de esa ruta histórica ni de la existencia de este repositorio.

## Actualización de consumo SCRUM-495 — 2026-11-18

FE-01, FE-02 y FE-05 actualizan el ejemplo de error contra el backend implementado: `meta.Status=error` y `TechnicalCode=LONGITUD_TEXTO_INVALIDA`. Incluyen declaración explícita de aplicabilidad frontend y exigencia de evidencia del contrato/compatibilidad. Conservan instrucciones autocontenidas sin enlaces al coordinador, ni cambios de responsabilidad hacia .NET.

La [revisión de contrato y portabilidad](../../../../../../Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/revision-prompts-frontend.json) registra los hashes actuales y fuentes inspeccionadas; el resumen vigente apunta a ella sólo para esos tres prompts. Las revisiones anteriores conservan validez histórica para sus hashes. Los [textos y resumen previos](../../../../../../Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/Prompts-Frontend-Anteriores) se preservan sin reescribir sus resultados. FE-03/04/06 no se modifican. Esta actualización textual no ejecuta React, APIs, E2E, CI ni workflows y no acredita aceptación runtime.
