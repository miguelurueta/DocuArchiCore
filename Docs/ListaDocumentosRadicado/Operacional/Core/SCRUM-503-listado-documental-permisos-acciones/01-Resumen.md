# SCRUM-503 — Descubrimiento del listado documental, permisos y acciones

Decisión Q-05: seis campos de historial aprobados ([014](Evidencias/014-decision-historial-sql.json)). El usuario informa SQL aplicado; [015](Evidencias/015-verificacion-metadatos-permisos-aplicados.json) confirma nueve campos nuevos de firma/historial, ocho en DA y uno en WF, INT NOT NULL DEFAULT 0. Scripts: [03 DA](Sql/03-agregar-permisos-historial-documental-mysql51.sql), [04 WF](Sql/04-agregar-permiso-historial-workflow-mysql51.sql), [02 verificación](Sql/02-verificar-permisos-firma.sql). El agente solo verificó metadatos; integración backend, concesiones efectivas y pruebas pendientes.

Estado: listado ampliado con menú de cinco opciones y resolutores WF/RA/PR/DA/MIG aplicados. Cada módulo conserva sus validaciones. Batería aislada final: 158 correctas, cero fallos y cero omitidas. [E2E reales 029](24-Resultados-E2E-Reales.md): 55 comprobaciones correctas sobre Kestrel, OpenAPI y bases existentes, sin ejecutar opciones; host temporal detenido. Revisión arquitectónica/documental aprobada. [Entrega 27](27-Entrega-Backend-Y-Reconstruccion.md): cinco satélites fusionados y reconstrucción local Release de siete commits PASS; sin pasos de CI ejecutados; el registro automático bloqueado por facturación está documentado en 27. El PR coordinador contiene el paquete final; su estado remoto y archivo/Jira se verifican por el flujo. React permanece como entrega separada. Jira: [SCRUM-503](https://contasoftcompany.atlassian.net/browse/SCRUM-503), PR coordinador [796](https://github.com/miguelurueta/DocuArchiCore/pull/796).

Continuidad documental solicitada por el usuario: [actualización de las guías del componente SCRUM-405](25-Actualizacion-Documentacion-SCRUM-405.md). Contrato/guía frontend originales ahora localizan la ampliación vigente; historia y evidencias de cada SCRUM permanecen separadas.

Base vigente: [ajuste funcional 14](14-Ajuste-Menu-Cinco-Opciones.md), [contrato 05](05-Contratos-Api.md), [ejemplo 02](Contratos/02-propuesta-listado-menu-cinco-opciones.json), [integración FE 06](06-Documento-Tecnico-Frontend.md) y [plan 13](13-Plan-Tareas-Y-Aceptacion.md). El menú muestra Eliminar documento, Cambiar tipología, Firma digital, Versiones del documento y Reemplazar documento. Se retiran DocumentActions y los permisos/estados adicionales; cada módulo valida la operación. El contrato 12 y [019](Evidencias/019-planificacion-contrato-tareas.json) quedan como antecedentes superados, preservados con hashes en Refinamiento-Historico/2026-11-25-antes-ajuste-menu/manifest.json. [020](Evidencias/020-ajuste-menu-cinco-opciones.json) registra la inspección y validación estática actual, sin certificar HTTP/E2E o implementación.

## Alcance y antecedentes

Actualizar el listado existente para proteger contexto, devolver todas las estructuras autorizadas y preparar sus acciones. Tipología se integra con SCRUM-500; firma, historial y versiones conservan sus contratos de integración pendientes de ejecución. React pertenece al prompt frontend separado.

Fuentes previas: [SCRUM-405](../SCRUM-405-lista-documentos-radicado-operacional/01-Resumen.md), [exploración consolidada](../../../../Architecture/ListaDcoumentosRadicado/Exploracion/2026-11-24-exploracion-listado-documentos-permisos-por-modulo.md), [prompt backend](../../../../Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-BE-ACTUALIZAR-LISTADO-DOCUMENTAL-PERMISOS-Y-ACCIONES.md) y [contrato SCRUM-500](../../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/06-Contrato-HTTP.md). La documentación histórica conserva sus propios resultados; no se reescribe como evidencia de SCRUM-503.

## Base inspeccionada

| Repo | HEAD | Estado |
|---|---|---|
| Core | `fa08b821ad53df81e935aae28f2c8ae567140e08` | Rama SCRUM-503; este descubrimiento agrega únicamente documentación/OpenSpec. |
| API | `c3bd0cdabfa581dc1a5876041df898ad3dd77d04` | main; dos archivos locales de configuración/IDE ajenos preservados. |
| DTOs | `f5e0602a53d9e445f367068b01eaecd9bf5f07fc` | main |
| Models | `273d7d179faeb53cb204b5039c226a0689387184` | main |
| Repository | `b2bb143fb5db3e00280b699f4c78c3e276c40f6e` | main |
| Services | `c16ce11c9b71baa517036290a580ed881501cc15` | main |
| Abstractions | `d3208150e16bdebeeddbbb50b018fedd77f0fd65` | main; contexto, sin cambio previsto. |
| React | `4ae555098f169dceaef1b5899045f59ca12c327c` | main; contexto de solo lectura, un cambio local ajeno. |

[001](Evidencias/001-descubrimiento-fuentes.json) conserva 28 hashes de fuentes y los metadatos de ocho repositorios, sin contenido de configuraciones privadas. Es procedencia de inspección estática, no ejecución de API/SQL.

## Hallazgos revalidados en código

| ID | Observación | Consecuencia y verificación exigida |
|---|---|---|
| H01 | `IListaDocumentosRadicadosRepository.cs`: fija `filters[campoRadicado]` y después asigna `filters[field]` desde StructuredFilters. El diccionario se convierte a OrdinalIgnoreCase en BuildQueryOptions. | La misma clave puede reemplazar ENLASE; variantes de casing también pueden provocar claves duplicadas. Separar el predicado confiable y probar filas/total para dos radicados del mismo gabinete. No se ejecutó explotación. |
| H-contexto | `ListaDocumentosRadicadoService.MapRows`: SOURCE_MODULE depende de canDelete; Meta.SourceModule conserva excepción parcial RA. | Preservar contexto canónico de todas las filas autorizadas aunque no puedan borrarse. |
| H04/H05 | Builder GD agrega normales y maestros de varios ámbitos en `gd.ver.version.*`; la metadata debe reconciliarse con las fuentes reales. | Conservar compatibilidad del agregado y emitir/consumir la concesión específica, sin duplicar columnas. |
| H-token-WF | `IncioModuloWorkflowL` llama `_permOrchestrator.Build(null, perfilWF, perfilDiagramador, null)`. | Agregar el maestro solo al builder GD no prueba emisión desde inicio directo WF. Resolver la relación de servidor y probar token firmado/validado de cada recorrido. |
| H07 | `agregar_item` devuelve `SuccessAction("added", ...)` sin alta persistente. | Retirar su exposición y definir el rechazo compatible de invocación directa; no crear carga documental nueva. |
| H-tipología | La autorización actual requiere conexiones/transacciones; no existe un evaluador de menú reutilizable listo para usar. | Extraer/reutilizar reglas puras y lecturas adecuadas; nunca ejecutar AutorizarDocumentoAsync/PreparadorTransaccionalTipologia como sondeo de capacidad. |
| H-errores | Repository expone Message de motor en AppError; operacional lo reemplaza por genérico. | Preservar causa sanitizable, errores/códigos/HTTP existentes y requestId; probar Production. No devolver mensajes que revelen propietario. |
| H-pruebas | El archivo RepositoryIntegrationTests contiene un Fact vacío con Skip. | No atribuirle cobertura MySQL. Diseñar integración real aislada y distinguirla de pruebas de construcción de QueryOptions. |

## Componentes y responsabilidad prevista

| Área | Ruta existente / tratamiento |
|---|---|
| HTTP | `DocuArchi.Api/Controllers/GestorDocumental/Documentos/ListaDocumentosRadicadoController.cs` y `ListaDocumentosRadicadosOperacionalController.cs`; conservar rutas. |
| Contratos | `MiApp.DTOs/DTOs/GestorDocumental/Documentos/ListaDocumentosRadicados/` y Dynamic UI en `DTOs/UI/MuiTable/`; extensión aditiva limitada. |
| Servicios | `MiApp.Services/Service/GestorDocumental/Documentos/ListaDocumentosRadicados/`, ContextoDocumental, políticas compartidas de TipologiasDocumentales/Actualizacion y seguridad. |
| Persistencia | `MiApp.Repository/Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/`, contexto/propiedad/perfiles; DapperCrudEngine + QueryOptions. |
| Modelos | Ampliar el modelo/catálogo de contexto existente para los resolutores aprobados. Reutilizar perfiles; nuevo modelo de tabla/campo requiere estructura real y decisión correspondiente. |
| DI | Ampliar composición modular existente; no dispersar registros en Program.cs. |
| Pruebas | `tests/TramiteDiasVencimiento.Tests/` y `Tools/e2e-agent/`, con fixtures aislados y E2E real supervisada cuando proceda. |

El cambio es una actualización de APIs existentes y de su contrato/errores afectados. Aplican [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) y [OPSXJ](../../../../../openspec/context/OPSXJ_BACKEND_RULES.md). Los traspasos deben incluir enlaces, obligaciones, commits y evidencia; no se presume herencia de AGENTS en hermanos.

## Decisiones pendientes y siguiente puerta

Q-01 aprobada: incorporar resolutores propios de Producción, DocuArchi y Migración. Se conserva la API compartida y CONSULTA de solo lectura; acceso/referencias de cada módulo se caracterizan antes de implementar. Q-02 conserva la regla actual de eliminación RA. Q-03 aprueba permisos propios de firma RA/MIG/COR, denegados por defecto y sin herencia WF/GD; códigos candidatos `ra.firma.digital`, `mig.firma.digital` y `gcor.firma.digital`. Fuentes físicas/SQL, historial, identidad de versión y maestros de otras operaciones requieren propuesta técnica acreditada.

La [decisión 005](Evidencias/005-decision-q01-resolutores.json) registra la instrucción del usuario. Las evidencias 001..004 conservan el estado previo a esa respuesta. El alcance aprobado no declara implementados los nuevos recorridos, no crea concesiones y no amplía el PATCH WF/RA.

El estado inicial `traceability_only` de hermanos es una proyección de arranque que debe reconciliarse con el diseño antes de implementar/publicar. No se crean PRs funcionales vacíos.

Contrato candidato: [05](05-Contratos-Api.md). Inventario y plan de pruebas: [07](07-Pruebas.md). No hay build, pruebas de API, cambios SQL, concesiones ni escrituras de almacenamiento ejecutados en este refinamiento.
