# FE-01 — Consumir el contexto canónico sin mezclar identificadores

Estado: prompt de implementación React para una corrección independiente todavía sin ticket asignado. Depende del contrato y evidencia HTTP de [BE-01](01-BE-contexto-canonico-tres-entradas.md). Este archivo no acredita implementación ni pruebas del comportamiento propuesto.

## ROL ESPERADO

Actúa como arquitecto frontend y desarrollador senior React/TypeScript. Trabaja en D:/imagenesda/React/DocuArchiCore.react; lee primero sus AGENTS, convenciones, configuración de pruebas, cliente HTTP, normalizadores y documentación. El coordinador es D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore.

Se transportan explícitamente [AGENTS del coordinador](../../../../../AGENTS.md), [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) y [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) según aplicabilidad. No se heredan automáticamente en React. LEG-01..08 regula C# de producción y corresponde al prompt backend; en este alcance exclusivamente React usar convenciones locales y nombres descriptivos sin renombrar funciones históricas ajenas.

## OBJETIVO

Construir un único contexto documental interno desde las respuestas canónicas de alta, toma de pendiente y estado activo. Usar el ID concreto del trámite y dirección acreditados por backend para consultar Tipologías V2. Eliminar respaldos que intercambian ID de trámite, ID de plantilla, dirección y tipología seleccionada, conservando el comportamiento del formulario, fechas, expedientes, documentos y terminación.

## CONTEXTO Y CONTRATOS

Los siguientes endpoints backend ya existen y son frontera de integración, no autorización para editarlos desde este prompt:

    POST /api/radicacion/registrar-entrante?tipoModuloRadicacion=1
    POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar
    GET  /api/radicacion/pendientes/estado-activo
    GET  /api/gestor-documental/tipologias-documentales

Contrato backend canónico a consumir después de BE-01: ContextoDocumental.IdTipoTramite identifica el trámite concreto; TipoPlantillaTramite es exactamente RADICACION ENTRANTE o RADICACION SALIENTE. Conservar casing serializado real: envoltura success/message/data/meta/errors y DTOs PascalCase cuando así los publique backend. Normalizar nombres solo en la frontera React; no transformar Axios globalmente.

Ejemplo de dominios diferentes para el radicado de referencia2600466700130:

| Concepto | Valor de referencia | Uso correcto |
|---|---|---|
| ID concreto del trámite | 298 FACTURA CONTRATACION SERVICIO | Consulta de su catálogo documental |
| Clasificación tipo_tramite | 1 | No reemplaza al ID concreto |
| Dirección | RADICACION ENTRANTE | Determina la dirección documental de la consulta |
| ID de plantilla | 67 | Identifica la plantilla, no el trámite |
| TipoPlantillaId del estado activo | Dirección numérica persistida1 en ese contrato | No rellenarlo con298 |
| ID de tipología | 44 Factura, si se elige esa opción configurada | Metadata del documento y Trd del guardado |

Los valores son ejemplos comprobados, no constantes funcionales. No inferir dirección desde Interna/Externa o Nuevo/Anexo/Relacionado. Este prompt no cambia esas políticas.

La exploración confirmó dos defectos backend: estado activo/toma usan clasificación1 como IdTipoTramite; toma no completa la dirección. BE-01 debe corregirlos. No compensarlos en React inventando298, usando nombres de trámite o haciendo equivalencias numéricas.

La petición del navegador que mostró TUTELAS no se capturó. No documentar que React envió3 como resultado observado. Las consultas controladas devolvieron15tipologías con298, dos con1 y ocho de TUTELAS con3.

## ALCANCE

Tipo: frontend.

Implementar únicamente funciones React/TypeScript nuevas o modificadas. No crear ni modificar funciones C# de producción, APIs, contratos servidor ni su manejo de errores. Los contratos publicados se consumen; su corrección pertenece a BE-01.

Cambios productivos exclusivamente frontend; los hermanos backend y el legado son solo lectura para contrastar contratos.

Inspeccionar rutas relativas a React:

- src/modules/radicacion/hooks/useRegistrarRadicacion.ts: respuesta del alta, estado posterior, respaldo desde request y consulta de estado-activo.
- src/modules/radicacion/hooks/useTomarRadicadoPendiente.ts: normalización de toma, retorno temprano de contexto incompleto y reentrada.
- src/modules/radicacion/services/radicacionPendientes.service.ts: mapeo raíz/metadata/contexto y respaldo de tipoPlantillaId con resolvedIdTipoTramite.
- src/modules/radicacion/types/radicacionRegistro.types.ts, radicacionPendientes.types.ts y radicacionDocumental.types.ts.
- src/modules/radicacion/context/RadicacionDocumentalContext.tsx y radicacionDocumentalContextValue.ts.
- src/modules/radicacion/components/CapDocument.tsx: prioridad actual raíz→metadata→contexto y construcción del contexto tipológico.
- src/modules/radicacion/components/documentos/RadicacionAdjuntarDocumentoModal.tsx y RadicacionDocumentosPanel.tsx.
- src/modules/radicacion/services/radicacionUploadDocumental.service.ts: configuración CORRESPO y loader V2.
- src/modules/radicacion/adapters/radicacionUploadDocumental.mapper.ts: guarda la tipología seleccionada sin convertir el ID del trámite en ID documental.
- src/modules/almacenamientoDocumental/services/tipologiasDocumentalesV2.service.ts y components/AppUploadDocumental/hooks/useAppUploadDocumentalState.ts: política, catálogo, cancelación y validación de selección.

La frontera backend de lectura se ubica en DocuArchi.Api/Controllers/<Dominio>/<Componente>/, concretamente Controllers/Radicacion/Tramite y Controllers/GestorDocumental/TipologiasDocumentales. Reutilizar AppResponses, autenticación y helpers actuales; no escribir C#, SQL, DTOs backend ni una API paralela desde FE-01.

## RESTRICCIONES CRITICAS

- Consumir el contrato final de BE-01 después de inspeccionar Swagger/cuerpos serializados y sus evidencias. No aceptar un ID positivo como prueba de que identifica el trámite correcto.
- Cuando ContextoDocumental canónico exista, normalizar desde él. Raíz/metadata son compatibilidad explícita de versiones anteriores, no fuentes intercambiables que deban sobrescribir el contexto confirmado. Resolver discrepancias según contrato documentado; no elegir silenciosamente el valor obsoleto.
- Normalizar una sola vez para las tres entradas. Evitar un segundo resolvedor dentro del modal con reglas distintas. Conservar relaciones entre idEstadoRadicado, consecutivo, tarea y contexto al reemplazar el estado.
- Eliminar respaldos entre tipoPlantillaId e idTipoTramite y entre plantillaId y la clasificación de radicación. Conservar cada campo con su significado real; no renombrar campos públicos sin coordinación backend.
- Admitir ausencia de nuevos campos durante una entrega escalonada mediante el GET estado-activo existente, comprobando que corresponda al mismo radicado/estado autorizado. No repetir el POST del alta o la toma para completar un contexto.
- Si falta ID concreto o dirección, intentar la recuperación compatible existente de forma acotada y bloquear consulta/carga cuando siga incompleto. Mantener el guard preventivo: no ocultar el mensaje, sustituirlo por éxito ni iniciar una carga sin contexto válido.
- TipoPlantillaTramite mantiene solo las dos cadenas canónicas. No usar el valor por defecto de otra plantilla o del formulario para inferir la dirección de un radicado ya persistido.
- Una respuesta vieja, caché o metadata de otro radicado no puede reemplazar el contexto actual. Invalidar/refrescar query keys existentes y conservar cancelación/operationId. Evitar trasladar cola y selecciones tipológicas entre radicados; aplicar el patrón existente para cancelar/reconciliar trabajo pendiente.
- El ID concreto solo determina catálogo/política. El guardado continúa usando la tipología elegida y sus campos Trd; no agregar idTipoTramite, tipoPlantillaTramite, requiereTipologia, obligatorio o unico al request de almacenamiento si ese contrato no los contempla.
- Conservar configuración-upload por proceso CORRESPO y sus extensiones/tamaño. No cambiarla a configuración por trámite sin un requisito backend independiente.
- Fechas y restricciones del formulario usan selectedTramiteId del selector. No reenrutarlas desde el estado del workbench ni cambiar sus parámetros homónimos de forma global. El selector de expediente mantiene su contexto propio.
- Preservar impresión de rótulo, visor, documentos existentes, relaciones, propietarios, ruta/flujo, terminación y gestión de respuesta. WORKFLOW/GESTION_RESPUESTA de Tipologías V2 siguen usando tarea/ruta, no el ID298 de Radicación.
- Mantener TypeScript estricto y los patrones existentes; no usar any, flags de bypass, IDs fijos o mocks de API en producción. Añadir dependencias solo si se justifica que la infraestructura actual es insuficiente.

## APLICABILIDAD Y CONSUMO DE ERRORES

Este prompt no crea ni modifica APIs backend, su contrato de error o manejo de errores servidor: apiErrorReview.scope=not_applicable para el delta exclusivamente React, con razón explícita y vínculo a la revisión ERR del backend BE-01. No afirmar cumplimiento runtime del servidor desde pruebas de mocks frontend.

Consumir ErrorCatalog/ErrorDescriptor/ErrorResponseFactory o equivalente ya implementado mediante los helpers actuales de AppResponses. Mostrar UserMessage funcional y requestId según la convención existente; no exponer TechnicalDetail como contenido principal ni imprimir SQL, stack traces, rutas, JWT, passwords, conexiones o contenido documental.

Probar compatibilidad con success=false, HTTP4xx/5xx, errores de contrato, cancelación y falta de contexto. Mantener diagnóstico sanitizado y correlación disponibles para el soporte sin inventar causas. No afirmar que Console recibe diagnósticos automáticamente; verificar el comportamiento existente de logAppResponseErrorDiagnostic. Si se requiere cambiar una API o su error, transferirlo a BE-01 con ERR-01..08 y evidencia; no ampliar este alcance implícitamente.

## SECUENCIA Y TAREAS

1. Inventariar usos de cada parámetro en formulario, contexto, modal, catálogo, cola, guardado, rótulo y terminación. Identificar los consumidores solo de compatibilidad.
2. Obtener el contrato y cuerpos HTTP del backend corregido; documentar reglas de prioridad y tratamiento de discrepancias.
3. Ajustar tipos y normalización compartida conservando campos independientes y soporte de respuestas compatibles antiguas.
4. Conectar alta, toma y recuperación al mismo contexto normalizado. Completar mediante GET solo cuando sea necesario, sin repetir mutaciones.
5. Corregir el paso al modal y sus invalidaciones para que una dirección ausente o un ID de otro contexto no genere consultas/cargas.
6. Verificar catálogo, política y tipología seleccionada hasta el payload de almacenamiento, manteniendo la separación de IDs.
7. Ejecutar pruebas locales y E2E coordinada; documentar alcance, errores, compatibilidad, pendientes y archivos.

## PRUEBAS OBLIGATORIAS

Ejecutar build con npm.cmd run build y pruebas unitarias focales con npm.cmd test -- --run <archivos afectados>, usando los scripts existentes en React. Ejecutar la E2E de navegador mediante npm.cmd run test:e2e -- <spec afectada> y coordinar la evidencia HTTP/BD con BE-01. Registrar comandos exactos, resultados y bloqueos; no afirmar que estas pruebas se ejecutaron al redactar el prompt.

- ID concreto distinto de clasificación: fixture con ID37/clasificación1 y otro trámite con clasificación1 pero catálogo diferente. La consulta debe usar37, no1 ni un ID de plantilla.
- Las tres entradas generan la misma consulta tipológica al corresponder al mismo radicado/trámite/dirección; no hacer el test solo sobre un normalizador aislado.
- Alta con contrato nuevo entra con contexto confirmado; respuesta anterior compatible se recupera mediante estado-activo. Sin duplicar el POST.
- Toma con dirección presente funciona; dirección ausente provoca recuperación acotada o bloqueo seguro. No navegar a una carga operativa sin contexto usable.
- Recuperación del asignado conserva identidad y dirección al recargar ruta/página.
- Casing PascalCase real y tipos nulos; parseo interno compatible. No transformar el cliente HTTP global.
- Conflicto raíz1/metadata3/contexto298, sin constantes productivas: se aplica la regla canónica definida; no se consulta accidentalmente TUTELAS o Derecho de Petición.
- Ambos valores exactos de dirección; vacía/nula/no soportada no se convierte en entrante.
- Cambiar de radicado cancela/resuelve respuestas anteriores y evita selecciones/cola heredadas indebidamente. Probar respuesta fuera de orden, caché y reapertura del modal.
- Catálogo vigente: ID seleccionado y nombre coinciden con una opción actual, obligatoriedad/unicidad se conservan, y una selección del catálogo anterior no se guarda como si siguiera vigente.
- Inspeccionar el payload real: Trd conserva el ID/nombre de la tipología elegida; Workflow conserva tarea/ruta y CabinetIndexSeed conserva el radicado del contexto actual. No aparece el ID del trámite como ID de tipología.
- Regresión de fechas, restricciones, expediente, rótulo, visor, documentos y terminación afectados por el estado compartido. Las pruebas con Vitest/Testing Library existentes no equivalen a E2E backend real.
- E2E real con BE-01 sobre fixture autorizado: alta, abrir carga, catálogo, adjuntar archivo propio y verificar persistencia; enviar a pendiente/tomar y verificar contexto; recuperar asignado y comprobar igualdad. Comparar con la configuración persistida y no solo con el texto visible del selector.
- Coordinar aprobación del usuario antes de mutaciones de negocio, usar el equipo/BD de prueba actual y no liberar activos existentes automáticamente. El radicado0130 es referencia de lectura. No repetir cargas o POST inciertos sin reconciliación.
- No simular una UI no ejecutada. Si navegador/servicios no están disponibles, registrar el bloqueo y separar pruebas mock, HTTP y E2E.

## DOCUMENTACION TECNICA

Ubicar y actualizar la documentación existente del componente tras contrastarla con el código; solicitar su ruta solo si la búsqueda no permite identificarla. Mantener la documentación propia del nuevo SCRUM enlazada con los antecedentes.

Crear carpeta propia del SCRUM real en el área correspondiente de Docs, sin número ficticio. Convención de entrega: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/; SCRUM-000 describe el patrón, no un ticket asignado. Incluir 01-Resumen.md, 02-Cambios-Tecnicos.md, contrato/matriz de parámetros, 05-Pruebas.md y evidencias. Enlazar documentación funcional React existente y esta exploración; no acumular el cambio en carpetas de SCRUM-319,409,485,487.

La política DOC-01..08 requiere contraste con código, alcance, diagramas/inventario y pruebas locales compatibles con el lenguaje. Reutilizar herramientas TypeScript existentes para símbolos frontend; no afirmar que Roslyn valida TypeScript ni incorporar un validador genérico nuevo por este prompt. La documentación/contrato C# coordinados se validan en BE-01. Registrar exclusiones y pendientes, conservar CI y no añadir tareas al pipeline. Una revisión documental no acredita fidelidad completa de comportamiento.

## CRITERIOS DE ACEPTACION

1. Un mismo contexto canónico alimenta las tres entradas, sin respaldos cruzados entre dominios.
2. Tipologías V2 recibe ID concreto y dirección correctos; campos ausentes siguen bloqueando de manera controlada.
3. No quedan prioridades que permitan a una fuente obsoleta sustituir el contexto confirmado.
4. El guardado conserva tipología elegida, documento, radicado, tarea y ruta actuales; no se altera su contrato para transportar banderas cliente.
5. Regresión y E2E reales con resultados; los mocks y PASS textuales se identifican como tales.
6. No se modifican backend, datos históricos, permisos ni reglas de otros módulos desde esta entrega frontend.

## ENTREGABLE FINAL

Tabla de archivos/funciones, parámetros interpretados antes/después y riesgos cubiertos; contrato backend consumido con su evidencia/commit; pruebas y E2E ejecutadas con comandos/resultados sanitizados; registros del fixture, límites y pendientes. Sin publicación, merge, Jira o nueva ejecución de negocio derivados automáticamente de este prompt.
