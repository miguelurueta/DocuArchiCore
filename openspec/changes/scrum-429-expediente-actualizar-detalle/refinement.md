# SCRUM-429 — refinamiento contrastado

Fecha: 2026-10-22. Tipo: FIX de proyección/mapping de API existente. Implementación todavía no iniciada. La solicitud del usuario autoriza actualizar los artefactos y tareas; no se declara aprobado el backend.

## Evidencia obtenida

- Inspección de Controller → Service → Repository → ExpedienteDetailRow → DTO y de edit-model/codec/consumidor React. Hashes y HEAD locales en la carpeta técnica propia.
- DTO con 31 propiedades; doce omitidas por el detalle actual. Filtro por ID y alias ya existen.
- Código de escritura y edit-model utilizan `RA_TIP_EXPE_ID_TIPO_EXPEDIENTE`; el GET lee `TIPO_EXPEDIENTE`.
- SQL real, solo metadatos y agregados: columna RA con FK a `ra_tipo_expediente.ID_TIPO_EXPEDIENTE`; TIPO_EXPEDIENTE no tiene esa FK; 278/468 filas difieren. `Estado_Publico_Sub_Expediente` es NOT NULL, sin nulos en la muestra completa. `fecha_registro` es datetime nullable, con 101 nulos; no usar Now/MinValue para fabricar versión.
- `Codigo_Area` es PK en el esquema consultado; cero códigos con más de un organigrama distinto. La ausencia/ambigüedad se prueba además como condición defensiva aislada, sin alterar la PK productiva.
- Inventario local ejecutado: 502 referencias, 22 runners live. No son pruebas ejecutadas de SCRUM-429.
- No se consultó el expediente del incidente, no se llamó a la API, no se ejecutó build/E2E ni se hicieron escrituras SQL/XML en este refinamiento.

## Decisiones a revisar

1. Usar la FK RA como idTipoExpediente, sin fallback a TIPO_EXPEDIENTE cuando RA sea null. El cambio puede ser visible en 278 registros de la muestra y requiere compatibilidad explícita.
2. Devolver rowVersion null cuando fecha_registro sea null; una lectura informativa no inventa versión ni cambia el rechazo de edición por versión ausente.
3. Resolver organigrama solo cuando exista exactamente un ID positivo distinto. Ausencia o ambigüedad devuelve null y no convierte el expediente en inexistente.
4. Compartir utilidades puras de organigrama/codec en Repository, conservando fachada pública Services del codec y las interfaces existentes. No crear dependencia Repository → Services ni llamar edit-model desde GET.
5. Conservar el HTTP 400 actual para EXPEDIENTE_READ_FAILED y añadir diagnóstico; cambiarlo a 500 sería otra decisión de contrato, fuera de este FIX.
6. Carpeta propia SCRUM-429 para detalle de esta implementación y evidencia. SCRUM-394 mantiene el manual canónico del endpoint con actualización focal y enlaces; SCRUM-402 se actualiza si cambia la lógica compartida de lectura.

## Límites y riesgos

GET hoy tiene [Authorize] y alias desde claim; no se encontró una política explícita por área/propietario en ese recorrido. Registrar la brecha para revisión de seguridad; no inventar una cobertura ACL existente ni ampliarla silenciosamente aquí. No copiar datos personales a fixtures. No certifica despliegue ni reconstrucción del workspace. Los checkouts satélite se inspeccionaron con sus HEAD actuales y se deben reconstruir antes de implementar; preservar el .csproj.user ajeno.

La consulta inicial de preparación falló al incluir DATETIME_PRECISION; la segunda usó metadatos compatibles y pasó. El primer fallo no se presenta como defecto de la API. Los artefactos aprobables son el diseño, requisitos, matriz y tareas concretas; la revisión runtime y architecture-review.json siguen pendientes hasta implementar y ejecutar pruebas.

## Matriz completa columna / relación → DTO → JSON

Matriz generada a partir de las 31 propiedades declaradas en el DTO vigente. En implementación debe completarse la evidencia de SQL → modelo → DTO → JSON → consumidor por propiedad, sin sustituirla por un mock de DTO completo.

| JSON | Tipo DTO vigente | Fuente prevista | Situación actual |
|---|---|---|---|
| `temaExpediente` | `string?` | `TEMA_EXPEDIENTE` | Ya mapeado; conservar |
| `asuntoExpediente` | `string?` | `ASUNTO_EXPEDIENTE` | Ya mapeado; conservar |
| `observacionExpediente` | `string?` | `OBSERVACION_EXPEDIENTE` | Ya mapeado; conservar |
| `nombreSolicitante` | `string?` | `NOMBRE_PERSONA_EXPEDIENTE` | Ya mapeado; conservar |
| `identificacionSolicitante` | `string?` | `IDENTIFICACION_PERSONA_EXPEDIENTE` | Ya mapeado; conservar |
| `paginasDigitalizadas` | `int` | `NUMERO_DIGITALIZADO_CONTENIDO` | Ya mapeado; conservar |
| `documentosElectronicos` | `int` | `NUMERO_ELECTRONICO_CONTENIDO` | Ya mapeado; conservar |
| `idExpediente` | `int` | `ID_EXPEDIENTE` | Ya mapeado; conservar |
| `codigoUnico` | `string` | `CODIGO_UNICO` | Ya mapeado; conservar |
| `nombreExpediente` | `string?` | `CODIGO_UNICO` | Ya mapeado; conservar |
| `aliasExpediente` | `string?` | `ALEAS_EXPEDIENTE` | Ya mapeado; conservar |
| `estadoExpediente` | `int` | `ESTADO_EXPEDIENTE` | Ya mapeado; conservar |
| `estadoPublico` | `int` | `Estado_Publico_Sub_Expediente` | Omitido: default CLR/null |
| `idTipoExpediente` | `int?` | `RA_TIP_EXPE_ID_TIPO_EXPEDIENTE` | Lee TIPO_EXPEDIENTE; corregir fuente |
| `idTipoUnidadDocumental` | `int?` | `ID_TIPO_UNIDAD_DOCUMENTAL` | Omitido: default CLR/null |
| `idInstrumento` | `int?` | `id_instrumento` | Ya mapeado; conservar |
| `idCiclo` | `int?` | `Id_tipos_ciclo_archivo` | Omitido: default CLR/null |
| `idFondo` | `int?` | `ID_FONDO` | Omitido: default CLR/null |
| `idOrganigrama` | `int?` | `areas_depart_radicacion.Registro_Organigrama_Id_Organigrama, por Codigo_Area` | Omitido: default CLR/null |
| `idArea` | `int?` | `CODIGO_AREA_TRD` | Ya mapeado; conservar |
| `idSerie` | `int?` | `CODIGO_SERIE_TRD` | Ya mapeado; conservar |
| `idSubSerie` | `int?` | `CODIGO_SUB_SERIE_TRD` | Ya mapeado; conservar |
| `fechaExtremaInicial` | `DateTime?` | `FECHA_EXTREMA_INICIAL` | Omitido: default CLR/null |
| `fechaExtremaFinal` | `DateTime?` | `FECHA_EXTREMA_FINAL` | Omitido: default CLR/null |
| `numeroFolios` | `int?` | `NUMERO_FOLIOS_CONTENIDOS` | Omitido: default CLR/null |
| `nombreResponsable` | `string?` | `NOMBRE_RESPONSABLE_EXPEDIENTE` | Ya mapeado; conservar |
| `identificacionResponsable` | `string?` | `IDENFICACION_RESPONSABLE_EXPEDIENTE` | Ya mapeado; conservar |
| `idUnidadConservacion` | `int?` | `TIPO_UNIDAD_ID_TIPO` | Omitido: default CLR/null |
| `fechaRetencionGestion` | `DateTime?` | `fecha_ret_gestion` | Omitido: default CLR/null |
| `fechaRetencionCentral` | `DateTime?` | `fecha_ret_central` | Omitido: default CLR/null |
| `rowVersion` | `string?` | `fecha_registro → codec de versión existente` | Omitido: default CLR/null |

## Evidencia y referencias

- Documentación propia: `Docs/GestorDocumental/Expedientes/Core/SCRUM-429-expediente-actualizar-detalle/README.md`.
- Fuentes originales: Jira SCRUM-429 y `Docs/Architecture/Expediente/PROMPT-19-BE-COMPLETAR-DETALLE-EXPEDIENTE.md`.
- Reglas: `openspec/context/OPSXJ_BACKEND_RULES.md`, `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md` y `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`.
- Las propuestas reemplazan el esqueleto automático genérico; no se reescriben decisiones archivadas de otros tickets.

## Aplicación autorizada y verificación local

El usuario autorizó continuar el flujo y la implementación. Se usa un workspace aislado de siete repositorios para preservar los borradores concurrentes. La inspección del runner SCRUM-402 corrigió una imprecisión del plan: la aserción obsoleta prohibía identificacionResponsable, no rowVersion/idOrganigrama. Se sustituye por el valor persistido y se añaden comparaciones de relación/versión. Evidencias ejecutadas en `evidencias/implementacion` del dossier propio; no implica publicación ni despliegue.
