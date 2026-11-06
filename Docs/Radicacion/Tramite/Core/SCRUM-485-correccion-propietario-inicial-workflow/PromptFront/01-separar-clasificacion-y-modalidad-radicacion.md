# SCRUM-485 / FE-01 — Separar clasificación y modalidad de radicación

Fecha: 2026-11-05. Estado actual2026-11-06: tareas30.8–30.11 completadas con otro agente según confirmación del usuario; este prompt se conserva como contrato y antecedente. No acredita implementación ni pruebas React ejecutadas por este coordinador. Origen: D-28 / RQ-28 y tareas 30.1..30.16 del OpenSpec de SCRUM-485. Política combinada aprobada expresamente por el usuario: expediente y radicados relacionados conservan ambos vínculos y corresponden a Relacionado=3.

Actualización de traspaso2026-11-06: el backend del checkout ya resuelve1/2/3/3 desde vínculos validados, manteniendo Interna/Externa y la clave funcional de configuración separadas. Véanse [revisión45](../45-Revision-Final-Backend-RQ28.md), [cuatro altas reales44](../44-E2E-Ambos-Vinculos-Y-Matriz-Backend.md) y [negativos47](../47-Matriz-Negativa-Backend-RQ28.md). El usuario confirmó posteriormente que la implementación React ya se trabajó con otro agente y pidió marcarla. Se conserva la restricción de no modificar React aquí; este contrato no ordena repetir ese trabajo ni autoriza publicación. Trazabilidad: [confirmación externa](../Evidencias/rq28-frontend-cierre-externo-usuario.json). Antes de integrar, comprobar commits y evidencia vigentes; los resultados del checkout no equivalen a un despliegue publicado.

## ROL ESPERADO Y REPOSITORIOS

Actúa como arquitecto frontend y desarrollador senior React/TypeScript. Trabaja en `D:/imagenesda/React/DocuArchiCore.react`, leyendo primero sus instrucciones locales y su infraestructura de formularios, pruebas, errores y documentación. El coordinador es `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore`.

Lee [la decisión técnica](../35-Politica-Nuevo-Anexo-Relacionado.md), [las tareas del SCRUM](../../../../../../openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/tasks.md) y los antecedentes [26 — expediente](../26-Expediente-Relacionado-Obligatorio-Y-Validado.md), [32 — relacionados](../32-Implementacion-Y-E2E-Radicacion-Relacionada.md) y [33 — regresión real](../33-Regresion-Final-E2E-Una-A-Una.md). Las instrucciones AGENTS del coordinador no se heredan automáticamente al repositorio React: se transportan explícitamente las normas aplicables en este prompt.

## OBJETIVO Y ALCANCE

Corregir la construcción del request de `POST /api/radicacion/registrar-entrante` y su formulario. Separar la clasificación Interna/Externa de la modalidad Nuevo/Anexo/Relacionado. Retirar de la interfaz las casillas Nuevo Radicado y Relacionar a Radicado; la modalidad debe derivarse de las relaciones seleccionadas. No agregar una tercera casilla Anexo ni un selector manual equivalente.

Incluye mapper, tipos internos, formulario, integración de Consulta Previa/selector de expediente, tests y documentación React afectada. No implementa backend desde este traspaso: coordinarse con las tareas backend de RQ-28. No crear otra API, persistir directamente desde React, reparar radicados históricos, agregar DTOs públicos ni modificar ruta/flujo, propietarios, carga documental o terminación. El expediente sigue siendo una relación seleccionada por su identidad, no una funcionalidad nueva de creación de expedientes.

## RESTRICCIONES CRÍTICAS

El alcance ejecutable de este prompt es frontend. Las referencias backend siguientes sirven para inspección del contrato y traspaso a las tareas backend del SCRUM, sin ampliar permisos de edición: la ruta canónica de la frontera es `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, concretada en `../DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionController.cs` desde el coordinador. Conservar `[ApiController]`, `[Authorize]` y `AppResponses<T>`. El controller debe delegar a service/use case; no SQL ni acceso directo a repositorios. Inspeccionar Swagger/OpenAPI existente para contrastar el request real; no crear endpoint ni cambiar autorización para esta corrección frontend.

Reutilizar el contrato generado por los mecanismos backend existentes ErrorCatalog, ErrorDescriptor y ErrorResponseFactory o su equivalente implementado; no duplicarlos en React. Sanitizacion de diagnóstico técnico: no exponer ex.Message crudo, SQL, rutas o stack traces. Las tareas backend preservan su acceso mediante DapperCrudEngine y QueryOptions donde ya corresponda; son referencia de arquitectura, no dependencias a incorporar al navegador. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible. La correlación backend existente utiliza requestId, usuarioId, stage, operation, durationMs, errorCode y metaStatus cuando están disponibles; no inventar esos datos en frontend.

## DIAGNÓSTICO CONTRASTADO

Inspeccionar las siguientes rutas relativas a la raíz React; los números de línea son orientativos y deben revalidarse:

| Archivo | Símbolo o frontera | Hallazgo |
|---|---|---|
| `src/modules/radicacion/components/RadicacionForm.tsx` | `handleRadicar`, opciones del formulario | Declara `nuevoRadicado` y `relacionarRadicado`; el mapper no consume esos booleanos. |
| `src/modules/radicacion/components/RadicacionForm.tsx` | `applyConsultaPreviaRelacion` | Marca Relacionado y guarda `radicadoRelacionados`, sin limpiar Nuevo. El campo oculto conserva las referencias. |
| `src/modules/radicacion/adapters/radicacionRegistroRequest.mapper.ts` | `buildRegistrarRadicacionEntranteRequest` | Copia `tipoRadicadoLabel/tipoRadicadoId` tanto a `TipoRadicado` como a `TipoPlantillaRadicado`. |
| `src/modules/radicacion/adapters/radicacionRegistroRequest.mapper.ts` | `buildRadicadoRelacionados`, `mapExpedienteRelacionado` | Hay normalizadores reutilizables para las dos relaciones; no confundir texto libre con identidad seleccionada. |
| `src/modules/radicacion/services/radicacionRegistro.service.ts` | `registrarRadicacionEntrante` | Envía el objeto construido al POST existente con `tipoModuloRadicacion`. |
| `src/modules/radicacion/adapters/radicacionRegistroRequest.mapper.test.ts` | prueba `[SPEC:FE-01] usa opcion TipoRadicado para TipoPlantillaRadicado` | Exige la copia incorrecta; debe sustituirse por aserciones de independencia. |
| `src/modules/radicacion/hooks/useRegistrarRadicacion.ts` | `buildRotuloFallbackFromRequest` y fallback de `plantillaId` | Usa `IdTipoPlantillaRdicado` como fallback de plantilla. Revisar la semántica del consumidor antes de cambiarlo; no sustituir un identificador por otro a ciegas. |

El origen documental está en `Docs/Architecture/RadicacionSimplificadaMigration/PROMPT-FE-01-Conectar-Registro-Radicacion-Entrante.md`, regla complementaria de `Tipo_radicado_plantilla`; también se repite en `PromptsEjecutados/FE-01-Conectar-Registro-Radicacion-Entrante.md` y `FrontendTechnicalDocumentation/08-Registro-Fases-Ejecutadas.md`. Ese antecedente ordenó la copia equivocada. Conservar su trazabilidad y señalar que RQ-28 la sustituye; no presentar la corrección como cumplimiento de aquella regla sin actualizar la documentación vigente.

La reproducción previa ejecutó el mapper real en memoria con datos sintéticos: marcar o desmarcar Nuevo produjo el mismo request, y `INTERNA=2` terminó también en `TipoPlantillaRadicado`. No fue una captura Network ni una prueba del navegador. El incidente de referencia es el radicado `2600496700128`; no está autorizado corregir sus registros por este prompt.

## POLÍTICA APROBADA

Resolver la modalidad a partir de las relaciones normalizadas, nunca desde `TipoRadicado`, el trámite, `util_tipo_modulo_envio`, la existencia de Workflow o el ID de plantilla.

| Expediente seleccionado | Radicados relacionados seleccionados | Código | Etiqueta de interfaz |
|---|---|---|---|
| No | Ninguno | `1` | Nuevo |
| Sí | Ninguno | `2` | Anexo a expediente |
| No | Uno o varios | `3` | Relacionado |
| Sí | Uno o varios | `3` | Relacionado con expediente |

El caso combinado es válido: no rechazarlo por coexistencia, no descartar el expediente, no borrar los radicados y no inventar un código 4 ni enviar -3. La indicación del usuario «debe ser -3» se registra como modalidad Relacionado=3, consistente con el contrato existente y la exploración; el guion no es un identificador negativo.

Un expediente válido exige identidad seleccionada y el formato canónico que ya implementa el módulo; escribir un nombre no equivale a seleccionarlo. Los radicados deben normalizarse mediante su estructura existente; el backend admite referencias por consecutivo con IDs omitidos y debe resolverlas. No volver obligatorios IDs que hoy son opcionales. Una selección incompleta o inválida no se descarta para degradar silenciosamente a Nuevo. Conservar las validaciones backend de existencia, apertura, identidad y obligatoriedad según `tipo_doc_entrante.obliga_exp_radicado`.

La presentación en React es una previsualización. El backend del checkout confirma expediente y relacionados antes de resolver Nuevo1/Anexo2/Relacionado3/Relacionado3; no usa esa modalidad como clave de configuración funcional. La implementación inicial que solo validaba expediente sin forzar Anexo2 queda como antecedente superado por RQ-28. Esto no demuestra implementación visual ni disponibilidad en un ambiente publicado. Coordinar integración y despliegue con la versión backend efectivamente revisada.

## CONTRATO EXISTENTE Y SEPARACIÓN DE CONCEPTOS

Conservar nombres y estructura JSON públicos. Ejemplo parcial para INTERNA y expediente sin relacionados:

```json
{
  "TipoRadicado": { "TipoRadicacion": "INTERNA", "IdTipoRadicado": 2 },
  "TipoPlantillaRadicado": { "TipoPlantillaRadicado": "ANEXO", "IdTipoPlantillaRdicado": 2 },
  "expedienteRelacionado": { "idExpediente": 647, "Expediente": "CODIGO-SINTETICO" },
  "radicadoRelacionados": []
}
```

Es un fragmento ilustrativo, no un request completo ni un expediente autorizado para una alta real. Con el mismo `TipoRadicado`, quitar expediente y referencias produce `TipoPlantillaRadicado={TipoPlantillaRadicado:"NUEVO",IdTipoPlantillaRdicado:1}`; añadir referencias válidas produce `RELACIONADO/3`, con o sin expediente. Usar los nombres de propiedades exactos del DTO existente, incluido `IdTipoPlantillaRdicado`.

`TipoRadicado` conserva íntegramente el valor de su propio select. `IdPlantilla` conserva el ID real de plantilla. `tipoModuloRadicacion` y `util_tipo_modulo_envio` conservan sus significados. `ra_rad_estados_modulo_radicacion.tipo_plantilla_radicado` pertenece a otra clasificación; no intentar redefinirlo desde React. No inferir PLACA ni ningún campo dinámico desde Interna/Externa.

Revisar los fallbacks de rótulo/contexto documental que consumen `TipoPlantillaRadicado`: distinguir ID de plantilla, ID de trámite y código de modalidad. Si se confirma un uso incorrecto, corregir únicamente esa frontera y probarla; si queda una dependencia no resuelta, documentarla como pendiente que impide aprobar su recorrido. No inventar otro significado para mantener una prueba verde.

## IMPLEMENTACIÓN REQUERIDA EN REACT

1. Definir una resolución interna tipada y pura de modalidad con nombres descriptivos en español; reutilizar los normalizadores existentes. Mantener una sola regla para el mapper y la presentación. Añadir JSDoc útil para funciones nuevas o modificadas: propósito, parámetros, retorno y validaciones; no hacer un renombrado general de funciones intactas ni romper convenciones obligatorias de hooks React.
2. Construir `TipoPlantillaRadicado` desde esa resolución y `TipoRadicado` desde su clasificación independiente. No copiar entre bloques, ni tomar la modalidad desde booleans antiguos, `Campos`, textos libres o almacenamiento residual. Las dos listas normalizadas deben ser las mismas que se utilizan para preparar el request.
3. Retirar las casillas, sus valores de formulario y ramas muertas. Mantener selectores, acciones de búsqueda, eliminación de referencias y limpieza. Mostrar la modalidad calculada como texto o indicador accesible de solo lectura, sin otro campo editable.
4. Adaptar `applyConsultaPreviaRelacion` para guardar referencias sin escribir `relacionarRadicado`. Conservar merge/reemplazo y deduplicación existentes. Seleccionar expediente no debe borrar relaciones; seleccionar radicado no debe borrar expediente.
5. Recalcular al seleccionar, reemplazar, quitar la última referencia, quitar expediente, limpiar formulario y cambiar plantilla. Eliminar solo radicados de un caso combinado debe mostrar Anexo; eliminar solo expediente conserva Relacionado; eliminar ambos muestra Nuevo. No introducir estados derivados persistidos que queden desactualizados.
6. Inspeccionar el reset real del formulario y las peticiones asíncronas de Consulta Previa. Una respuesta tardía no debe restaurar relaciones de una plantilla o formulario anterior. Reutilizar cancelación/control de concurrencia existente y demostrar el comportamiento con una prueba focal si ese recorrido puede reproducirse.
7. Conservar el envío único, manejo de errores, estado documental, selección de trámite/flujo, remitente/destinatario y navegación posterior. No inventar una API de modalidad ni depender de un campo nuevo en la respuesta del POST.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Se consume una API existente; este prompt no autoriza modificar su contrato HTTP ni su manejo de errores backend. Aplicar [ERR-01 a ERR-08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) en la frontera afectada y trasladar al backend las discrepancias detectadas. Las tareas backend de RQ-28 deben declarar `existing_api_errors` si modifican validaciones o diagnóstico.

Conservar códigos públicos, mensajes funcionales, significado de `message`, HTTP status, `errors[].Code`, `errors[].UserMessage`, `meta.RequestId` y diagnóstico seguro disponible en `meta.Metadata` cuando exista. Reutilizar los helpers AppResponses actuales; no mostrar `TechnicalDetail` como mensaje funcional, no publicar respuestas completas ni tokens en Console y no inventar causa desconocida. Mantener manejo de HTTP 400/409, correlación y diagnóstico observable en Network con configuración Production.

Probar compatibilidad del consumidor ante rechazo de expediente obligatorio, cerrado o inexistente y referencias inexistentes o cruzadas usando el contrato real vigente. No afirmar cumplimiento ERR por un prompt-review. La evidencia backend debe demostrar serialización HTTP, causa propagada con y sin excepción, sanitización antes del truncado, correlación con logs y Production, mediante ocho requisitos en `architecture-review.json.apiErrorReview`, con rutas/hashes/commits revisados. Conservar también evidencia de las ramas exitosas intactas.

## PRUEBAS OBLIGATORIAS

Usar Vitest/Testing Library y Playwright ya presentes; no introducir otra infraestructura ni CI adicional. Separar pruebas de mapper, componente, servicio y ejecución real.

| Frontera | Aserción observable |
|---|---|
| Mapper | Las cuatro filas de la política generan 1/2/3/3 y conservan las relaciones correspondientes. |
| Independencia | Para cada relación, variar Interna/Externa no cambia la modalidad; cambiar relaciones no altera `TipoRadicado`. |
| Compatibilidad de campos | `IdPlantilla`, query de módulo, destinatario, trámite, flujo y campos dinámicos mantienen sus valores propios. |
| Caso combinado | Guarda ambas estructuras, código 3 y etiqueta de interfaz Relacionado con expediente; no existe modo 4. |
| Selección inválida | No convierte texto libre, tokens incompletos o referencias malformadas en Nuevo válido; respeta IDs opcionales compatibles. |
| Componente | No existen las dos casillas ni otro selector manual; el indicador cambia al agregar y quitar cada relación. |
| Consulta Previa y reset | Mantiene merge/deduplicación y limpia referencias efectivamente sin restaurarlas por respuestas obsoletas. |
| Servicio HTTP | El body conserva los bloques separados y ambas relaciones cuando corresponde; no envía booleans antiguos. |
| Fallbacks | Rótulo/contexto documental no confunden 1/2/3 con ID de plantilla o trámite. |
| Errores | El consumidor conserva el mensaje funcional, código y correlación del rechazo serializado real. |

Sustituir la prueba que exige copiar TipoRadicado; no limitarse a cambiar su valor esperado sin cubrir la política. Ejecutar desde React, adaptando las rutas a los archivos efectivamente modificados:

```text
npm.cmd test -- --run src/modules/radicacion/adapters/radicacionRegistroRequest.mapper.test.ts src/modules/radicacion/components/RadicacionForm.spec.test.tsx
npm.cmd run build
```

Incluir las pruebas de servicio/hooks afectadas en el comando focal. Ejecutar lint sobre archivos afectados con el mecanismo existente y declarar fallos previos separados. Inspeccionar los scripts Playwright/configuración antes de seleccionar el comando E2E; documentar el comando realmente utilizado.

## CRITERIOS DE ACEPTACIÓN Y E2E REAL

La validación debe cubrir Nuevo sin vínculos, Anexo con expediente, Relacionado sin expediente y Relacionado con expediente. Para cada caso observar UI, request HTTP, respuesta real y registros persistidos; mocks o ejecución aislada del mapper no acreditan esa aceptación. Contrastar modalidad, expediente y relaciones en la plantilla documental y `ra_entr_relacion_radicados`, además de continuidad DA/WF y demás invariantes según configuración.

Realizar inventario E2E y registrar la evidencia de la decisión antes de crear otro arnés. Reutilizar Playwright React para el navegador y `Tools/e2e-agent` del coordinador para la comprobación backend/lectura de persistencia que ya esté disponible; no instalar herramientas SQL en el cliente ni ejecutar el POST fuera del navegador como sustituto de su prueba. Los cuatro casos y los rechazos asociados deben tener pruebas unitarias/focales de contrato además de la E2E real.

Coordinar las altas reales una a una con aprobación del usuario, conforme a la dinámica vigente de SCRUM-485. Preparar primero casos y candidatos; no crear cuatro radicados automáticamente, liberar otro activo, ponerlo en pendiente, terminarlo ni reparar registros existentes. Usar el ambiente de pruebas actual, sin Docker, con credenciales fuera de los documentos. Si falta backend compatible o acceso/permiso para un caso, registrar el bloqueo y mantenerlo pendiente; no simular una E2E aprobada.

Las cuatro altas backend0135–0138 ya existen y sus estados pendientes fueron verificados; no repetirlas para acreditar una prueba de navegador. Definir con el usuario el ejercicio UI y sus fixtures antes de cualquier otra alta. El preflight de negativos de esta retoma no encontró expediente no activo con código canónico: ese caso real permanece pendiente de fixture y no se declara aprobado por los dobles HTTP. No cerrar o cambiar un expediente existente para fabricar ese escenario.

## DOCUMENTACIÓN TÉCNICA

Documentar en una carpeta propia de SCRUM-485 dentro del área Radicación del repo React, enlazando sus antecedentes FE-01 sin acumular otros SCRUM. Actualizar la documentación vigente que prescribe copiar Interna/Externa y conservar los documentos ejecutados como evidencia histórica con referencia a la corrección. Aplicar [DOC-01 a DOC-08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) donde corresponda: código inspeccionado, alcance explícito, firmas y referencias verificadas, diagramas requeridos e inventario coherentes. Validación documental solo local; no agregar jobs de CI. La correspondencia estructural no demuestra por sí sola fidelidad de comportamiento.

Ubicar documentación existente y actualizar documentación existente antes de crear duplicados. La convención del coordinador es `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`, con subcomponente cuando corresponda; esta ampliación reside en `Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/`. Para React, inspeccionar primero sus convenciones y crear dentro de su área correspondiente una carpeta identificada por SCRUM-485, enlazada al coordinador. No inventar una carpeta histórica ni sustituir documentos de otro SCRUM.

Mantener `01-Resumen.md`, `05-Contratos-Api.md` y `06-Documento-Tecnico-Frontend.md` coherentes con el alcance implementado. Los apartados de cambios/pruebas que una plantilla denomine `02-Cambios-Tecnicos.md` y `05-Pruebas.md` deben mapearse a los documentos reales: en esta carpeta del coordinador son `03-Cambios-Tecnicos.md` y `07-Pruebas.md`; no renombrarlos ni duplicarlos solo para satisfacer una plantilla. Actualizar referencias y diagramas afectados, conservando el inventario explícito de requeridos: `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md` y `Diagramas/04-Clases.md`. Si un comportamiento aún no está implementado, identificarlo como pendiente y no incluirlo en un diagrama como si estuviera disponible.

## ENTREGABLE FINAL

Entregar archivos/funciones modificados y motivo, matriz de las cuatro modalidades, contrato antes/después, comandos y resultados reales, evidencias sanitizadas y pendientes. Conservar límites de las pruebas anteriores: ninguna E2E histórica certifica automáticamente esta regla nueva. No cerrar tareas backend ni afirmar cero regresión universal desde una prueba frontend. No publicar ni fusionar cambios por este prompt.
