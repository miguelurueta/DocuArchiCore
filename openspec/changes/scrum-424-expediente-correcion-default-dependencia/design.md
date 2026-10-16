## Context

- Jira issue key: SCRUM-424
- Jira summary: EXPEDIENTE-CORRECION-DEFAULT-DEPENDENCIA-CREACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-424

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

> **Nota de vigencia:** el bloque plano inmediatamente siguiente es el snapshot original importado por el orquestador y se conserva solo como procedencia. Está superado por `Docs/Architecture/Expediente/PROMPT-14-BE-CORRECCION-DEFAULTS-DEPENDENCIAS-CREACION.md`, la exploración actualizada, `Decisions` y la spec de este change. No implementar sus referencias a compatibilidad temporal: `idResponsable` se elimina de todas las capas porque no tiene consumidores. El alcance vigente incluye ocho APIs: las siete del flujo original más `POST /api/gestion-expedientes/campos/autocomplete`.

PROMPT-14-BE-CORRECCION-DEFAULTS-DEPENDENCIAS-CREACION Objetivo Corregir quirúrgicamente las APIs backend existentes usadas al crear expedientes para que create-model , catálogos dependientes y POST respeten las relaciones reales entre organigrama, área, instrumento, ciclo, serie y subserie. No reconstruir capacidades ni crear rutas duplicadas. Contexto obligatorio Leer completos: Docs/Architecture/Expediente/Exploracion/DEFAULTS-CREATE-MODEL-RESPONSABLE.md
Docs/Architecture/Expediente/Exploracion/FLUJO-TECNICO-CREACION-EXPEDIENTE.md Inspeccionar el as-built en MiApp.DTOs , MiApp.Repository , MiApp.Services , DocuArchi.Api y DocuArchiCore . APIs, seguridad, retención, transacción, log e índice XML ya existen: implementar solo diferencias confirmadas por la exploración. Alcance y trazabilidad normativa Antes de modificar cada API, leer la sección indicada. La fila resume, no sustituye, la exploración. Toda API modificada exige E2E real individual contra MySQL y evidencia reproducible; mocks o cobertura indirecta no cumplen. API Sección de DEFAULTS-CREATE-MODEL-RESPONSABLE.md Regla y E2E mínimo GET /api/gestion-expedientes/create-model Contrato objetivo de defaults , Política propuesta para los defaults , Coherencia requerida para instrumentos Defaults deterministas, compatibles y presentes en sus colecciones; área de pertenencia válida como default; sin idResponsable ; combinación aceptada por POST GET /api/estructura-organica/areas?organigramaId={id} Alcance de áreas permitidas Restringido: área principal + permitidas del organigrama; global: áreas activas del organigrama; excluir no autorizadas y otro organigrama GET /api/instrumentos-archivisticos Contradicción entre instrumentos globales y creación , Coherencia requerida para instrumentos En creación, solo activos, visibles, compatibles con organigrama/área y con series seleccionables; excluir otro organigrama, inactivo o sin series GET /api/instrumentos-archivisticos/{idInstrumento}/series?areaId={idArea} Modelo relacional real , Alcance de áreas permitidas Serie del instrumento y área autorizada; incluir válida, excluir otra área y rechazar área no autorizada GET /api/instrumentos-archivisticos/{idInstrumento}/series/{idSerie}/subseries Dependencia y validación de subseries Serie del instrumento y área autorizada; solo subseries de instrumento + serie; rechazar serie ajena o fuera de alcance GET /api/instrumentos-archivisticos/{idInstrumento}/ciclos Dependencia y validación de ciclos Resolver instrumento → tipo → ciclos; probar TRD, TVD e instrumento inexistente/no visible POST /api/gestion-expedientes POST como barrera final de integridad , Conclusión sobre responsable Revalidar jerarquía, separar creador/responsable y preservar transacción; probar 201/400/403/404/422 , responsable ausente/textual y efectos persistidos Correcciones obligatorias 1. Contexto y alcance Separar AuthorizationScope de InitialExpedienteContext . Resolver contexto inicial desde el área principal real del usuario y su organigrama; validar estado y autorización. No usar AuthorizedAreaIds.FirstOrDefault() como área principal. GLOBAL no obliga a retornar organigrama/área inicial null . Solo usar organigrama activo único como fallback cuando no exista contexto personal y la unicidad esté demostrada. Restringido = áreas activas del organigrama ∩ (área principal + áreas explícitamente permitidas)
Global      = áreas activas del organigrama seleccionado Fuentes: remit_dest_interno.Areas_Dep_Radicacion_id_Areas_Dep , ra_area_departamento_permitida_usuario_gestion y areas_depart_radicacion.Registro_Organigrama_Id_Organigrama . El área de pertenencia es default prioritario y debe aparecer en areasIniciales y defaults.idArea solo si está activa, pertenece al organigrama y al alcance efectivo. Si falla, retornar null ; nunca sustituir por menor ID, primera permitida u otra área. El área principal no elimina las demás permitidas. Frontend no amplía el conjunto; Controller, Service, Repository y POST lo revalidan. Instrumentos y series seleccionables se derivan únicamente de áreas autorizadas. 2. Defaults create-model puede retornar: idOrganigrama, idArea, idInstrumento, idCiclo, idTipoExpediente,
idTipoUnidadDocumental, idFondo, idUnidadConservacion, fechaExtremaInicial Eliminar idResponsable solo de defaults . Cada default debe existir en su colección, estar activo cuando aplique, autorizado, ser compatible con los demás y formar una combinación aceptada por el POST. No decidir por ID fijo, nombre, posición, orden de BD o FirstOrDefault() sin unicidad demostrada. Varios candidatos sin regla/configuración explícita ⇒ null . 3. Instrumentos Conservar la consulta global para otros consumidores. En creación, devolver solo instrumentos activos, visibles, del organigrama seleccionado, compatibles con el área y con al menos una serie seleccionable. No ofrecer instrumentos de organigramas inactivos o no disponibles en el formulario. 4. Series Contrato existente: GET /api/instrumentos-archivisticos/{idInstrumento}/series?areaId={idArea} Controller, Service y Repository validan instrumento, área, autorización, compatibilidad con organigrama y que serie.idInstrumento = idInstrumento y serie.idArea = idArea . El filtro no puede depender del frontend. 5. Subseries Antes de listar: instrumento existente/visible, serie perteneciente al instrumento y área de la serie autorizada. Retornar solo registros con: subserie.idInstrumento = idInstrumento solicitado
AND subserie.idSerie = idSerie solicitado Serie ajena o fuera de alcance ⇒ serie no encontrada en ese contexto, sin datos ni filtración de información. En creación/edición validar la tupla idInstrumento + idSerie + idSubSerie ; nunca solo idSerie + idSubSerie . 6. Ciclos Validar instrumento existente, activo y visible; resolver exclusivamente instrumento → idTipoInstrumento → ciclos . En el esquema actual estado_ciclo_archivo = 1 discrimina tipo de instrumento, no un booleano activo. No hardcodear IDs/nombres. Garantizar TRD→ciclo TRD y TVD→ciclo TVD. Instrumento inexistente/no visible ⇒ no encontrado sin exponer ciclos. POST revalida instrumento+ciclo. 7. POST: barrera final No confiar en el frontend ni consultas anteriores. Antes de transacción/consecutivo, validar: organigrama activo
área del organigrama y alcance efectivo
instrumento activo, visible y del organigrama
serie del instrumento y área
subserie de serie e instrumento
ciclo compatible con tipo de instrumento
unidad válida cuando el tipo de expediente la requiere Resultados: válido 201 ; request inválido 400 ; área fuera de alcance 403 ; referencia inexistente/no visible 404 ; clasificación incompatible 422 . Conservar FOR UPDATE , transacción, expediente, log, índice XML, rollback y compensación. 8. Responsable El autenticado es creador ( ID_USUARIO_GESTION ), no responsable automático. Contrato canónico: nombreResponsable: string nullable
identificacionResponsable: string nullable Aplicar Trim . Compatibilidad temporal con idResponsable : solo ID ⇒ resolver y guardar snapshot textual; solo textos ⇒ guardarlos; ID+textos ⇒ rechazar por ambigüedad; ninguno ⇒ NULL . No agregar FK de responsable a expediente_archivo . 9. Unidad de conservación Si el tipo de expediente la requiere, exigir unidad activa; aplicar default solo con opción inequívoca. Si no la requiere, default y persistencia pueden ser null . 10. Compatibilidad transversal Preservar rutas, permisos, tenant/alias, retención, transacción/consecutivo, log, índice XML/compensación, RequestId , observabilidad sanitizada e históricos. No cambiar esquema físico ni datos históricos. Documentación propietaria Actualizar la documentación as-built de cada API en el mismo cambio, no crear documentación paralela: API Prompt propietario Carpeta fuente Archivo frontend fuente create-model y áreas PROMPT-07-BE-CREATE-MODEL-CATALOGOS-EXPEDIENTE.md Docs/GestorDocumental/Expedientes/Core/SCRUM-400-catalogos-expediente/ 06-Documento-Tecnico-Frontend.md instrumentos PROMPT-02-BE-INSTRUMENTOS-ARCHIVISTICOS-LISTADO-DETALLE.md Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-395-instrumentos-archivisticos-listado-detalle/ 06-Documento-Tecnico-Frontend.md series PROMPT-03-BE-INSTRUMENTOS-SERIES-POR-AREA.md Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-396-instrumentos-series/ 06-Documento-Tecnico-Frontend.md subseries PROMPT-11-BE-SUBSERIES-Y-CIERRE-CONTRATO-FRONTEND.md Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-412-instrumentos-subseries/ 06-Documento-Tecnico-Frontend.md ciclos PROMPT-04-BE-INSTRUMENTOS-CICLOS-ARCHIVO.md Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-397-instrumentos-ciclos-archivo/ 03-Contrato-Api-Frontend.md POST PROMPT-08-BE-CREAR-EXPEDIENTE.md Docs/GestorDocumental/Expedientes/Core/SCRUM-401-crear-expediente/ 06-Documento-Tecnico-Frontend.md PROMPT-10-BE-CONTRATOS-OBSERVABILIDAD-PRUEBAS.md es estándar transversal, no reemplaza al propietario. Por fila: leer prompt/documentación; actualizar resumen, cambios, funciones, contrato, pruebas, riesgos, diagramas y archivo frontend con firma final, parámetros, jerarquía, errores, ejemplos e invalidaciones; enlazar la fuente desde SCRUM-420 y copiarla después de actualizarla. Documentación consolidada SCRUM-420 Crear/actualizar: Docs/GestorDocumental/Expedientes/Core/SCRUM-420-correccion-defaults-dependencias-creacion/
01-Resumen.md
02-Modelo-De-Requerimientos.md
03-Cambios-Tecnicos.md
04-Funciones.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
07-Pruebas.md
08-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
10-Matriz-Trazabilidad-Apis.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
Referencias-Frontend/ Copiar en Referencias-Frontend/ : 01-SCRUM-400-CreateModel-Areas-Frontend.md
02-SCRUM-395-Instrumentos-Frontend.md
03-SCRUM-396-Series-Por-Area-Frontend.md
04-SCRUM-412-Subseries-Frontend.md
05-SCRUM-397-Ciclos-Frontend.md
06-SCRUM-401-Crear-Expediente-Frontend.md Cada copia lleva ruta fuente, prompt propietario, fecha y API. Create-model/áreas comparten SCRUM-400 y se copian una vez. No mover originales ni copiar versiones previas. Fuente ausente ⇒ detener cierre y reportar, sin inventar alternativa. 06 consolida las siete APIs y enlaza copias. 10 registra API → prompt → fuente actualizada → copia → cambio → E2E → evidencia . Documentación y copias son criterio de cierre. Pruebas obligatorias Cubrir: global con contexto válido y todas las áreas activas solo del organigrama; restringido con principal+permitidas y rechazo de no autorizadas/otro organigrama; área principal válida como default y área inválida→ null sin fallback; organigrama activo único y múltiples candidatos→ null ; todo default dentro de su colección; instrumento de otro organigrama/inactivo/sin series; serie de otra área; subserie de otra serie/instrumento o área no autorizada; ciclos TRD/TVD incompatibles; unidad requerida/no requerida; create-model sin idResponsable ; creación sin responsable, con texto, compatibilidad por ID y rechazo ID+texto; históricos y contrato JSON. E2E por API y encadenado Ejecutar una prueba real individual para cada fila de la matriz normativa y un E2E encadenado en el orden del formulario que use las siete APIs y termine creando el expediente. Registrar ruta/parámetros, HTTP, código funcional, RequestId , fragmento relevante, aserciones y limpieza. Para POST verificar expediente_archivo , consecutivo, log e índice XML. Sin E2E aprobado por API no se completa el prompt. Orden multi-repositorio MiApp.DTOs → MiApp.Repository → MiApp.Services → DocuArchi.Api → DocuArchiCore Ejecutar build y pruebas tras actualizar cada dependencia. Restricciones No duplicar APIs/capacidades ni debilitar alcance. No hardcodear IDs, nombres o posiciones. No corregir históricos automáticamente. No mezclar frontend. No crear documentación paralela antes de actualizar la propietaria. No cerrar con copias faltantes o distintas del contrato implementado. Criterio de aceptación create-model no entrega defaults ni opciones que el POST rechace por incompatibilidad. Cada API modificada tiene E2E MySQL individual aprobado, el recorrido encadenado termina en 201 , y documentación propietaria/consolidada/copiada coincide con el contrato final. Entregable Reportar archivos y regla por archivo; contratos finales; builds/pruebas; matriz API→E2E→resultado→evidencia; E2E encadenado; matriz API→prompt→documentación→copia; inventario de originales/copias; riesgos y decisiones pendientes.

## Goals / Non-Goals

**Goals:** corregir las siete APIs existentes y agregar la única API de autocomplete textual confirmada por la exploración; aplicar una política común de alcance y relaciones; minimizar defaults nulos mediante configuración/unicidad o, exclusivamente en catálogos sin atributo de actividad, mediante el primer candidato compatible bajo orden explícito; impedir que `create-model` ofrezca combinaciones rechazadas por el POST; mantener trazabilidad API→documentación→E2E.

**Non-Goals:** crear rutas distintas del autocomplete aprobado, cambiar esquema físico/históricos, implementar frontend, trasladar código funcional a DocuArchiCore o corregir deuda ajena del workspace.

## Decisions

- **D-01 — Reutilizar componentes/rutas existentes.** Se corrigen DTOs, repositorios, servicios y controllers as-built; la única ruta nueva es el autocomplete textual cuya capacidad no existe con la semántica requerida.
- **D-02 — Separar alcance y contexto inicial.** `AuthorizationScope` expresa lo permitido; `InitialExpedienteContext` expresa el default personal. Mezclarlos produjo el `FirstOrDefault()` arbitrario.
- **D-03 — Defaults por regla explícita.** Cada default debe estar en su colección y ser compatible. Los catálogos con atributo de actividad usan configuración o unicidad demostrada; los catálogos sin dicho atributo (`tipoUnidadDocumental` y `ciclo`) usan el primer candidato compatible bajo un orden backend explícito y estable. Nunca se elige el menor ID o el primer resultado accidental para área, organigrama, instrumento, tipo de expediente, fondo o unidad de conservación.
- **D-04 — Alcance efectivo en backend.** Repository filtra, Service decide y POST revalida. Confiar solo en frontend o en un único estrato permitiría enumeración o persistencia fuera de alcance.
- **D-05 — Instrumentos contextualizados sin romper consulta global.** El listado global se conserva; el contexto de creación añade organigrama+área y exige series seleccionables.
- **D-06 — Jerarquía validada por tuplas completas.** Serie usa instrumento+área; subserie usa instrumento+serie+subserie; evita aceptar IDs individualmente válidos pero incompatibles.
- **D-07 — Ciclos derivados del tipo.** Se consulta el tipo real del instrumento y luego ciclos; no se hardcodean IDs/nombres ni se interpreta el discriminador como booleano.
- **D-08 — POST como última barrera.** Toda relación se revalida antes del consecutivo/transacción; las consultas previas pueden quedar obsoletas o ser omitidas por un cliente.
- **D-09 — Creador separado de responsable.** El autenticado se persiste como creador; responsable es snapshot textual opcional sin `idResponsable`, adaptador ni nueva FK porque no existen consumidores vigentes del ID.
- **D-10 — Entrega multi-repo secuencial.** DTOs→Repository→Services→API→Core evita branches companion; cada satélite compila contra dependencias fusionadas y Core ejecuta la reconstrucción final.
- **D-11 — Evidencia por API.** Cada contrato corregido exige E2E MySQL individual y el flujo completo exige un E2E encadenado; mocks no prueban relaciones ni autorización real.
- **D-12 — Documentación propietaria antes de consolidar.** Se actualiza la fuente de cada API y luego se copia con procedencia a SCRUM-420; generar solo un resumen central dejaría consumidores desactualizados.
- **D-13 — Autocomplete cerrado y contextual.** Una sola API acepta un enum de cuatro campos, nunca tabla/columna; consulta por prefijo parametrizado, tenant y áreas autorizadas, y retorna responsable emparejado. La sugerencia no reemplaza texto libre ni crea identidad relacional.

## Risks / Trade-offs

- **Ramas satélite locales desalineadas** → implementar en workspaces limpios dedicados y seguir el orden de PR; no tocar clones dirty.
- **Cambio de contrato de responsable/defaults** → eliminar `idResponsable` en todas las capas y comprobar por contract tests que no reaparezca; no hay consumidor que justifique compatibilidad.
- **Consultas adicionales por alcance** → filtrar con consultas parametrizadas y medir regresión en pruebas MySQL.
- **Enumeración/PII mediante autocomplete** → mínimo dos caracteres, allowlist, límite, alcance por áreas y observabilidad sin texto/nombre/identificación.
- **Defaults ambiguos** → devolver `null` en catálogos con actividad cuando no exista configuración/unicidad; en catálogos sin actividad aplicar exclusivamente el orden compatible explícito de D-03.
- **Falsa evidencia heredada de SCRUM-420** → generar evidencia nueva ligada a issue, change y commit SCRUM-424.

## Migration Plan

1. Fusionar contratos DTO compatibles.
2. Fusionar repositorios y pruebas MySQL.
3. Fusionar servicios y pruebas focales.
4. Fusionar API/OpenAPI y pruebas de controller/DI.
5. Actualizar documentación/E2E en Core, fijar SHAs y ejecutar reconstrucción completa.
6. Rollback por PR en orden inverso; no hay migración de datos ni esquema.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-424-expediente-correcion-default-dependencia.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore PR #698

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | Contratos/defaults/autocomplete compilan; serialización elimina totalmente `idResponsable` |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs merged | MySQL valida alcance, relaciones y autocomplete parametrizado/deduplicado sin enumeración fuera de áreas |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs y MiApp.Repository merged | Unitarias/focales validan contexto, defaults, responsable textual, allowlist de autocomplete y errores sanitizados |
| 4 | DocuArchi.Api | implementation | architecture_guard | MiApp.Services merged | Controllers, DI y OpenAPI pasan contratos de ocho APIs, autorización, privacidad y `RequestId` |
| 5 | DocuArchiCore | final_integration | full_reconstruct | PRs satélite merged | OpenSpec estricto, documentación propietaria/consolidada, ocho E2E individuales, E2E encadenado y reconstrucción completa aprobados |
