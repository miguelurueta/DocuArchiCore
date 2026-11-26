# SCRUM-503 — Referencias del listado y traspaso de resolutores

Base: [17](17-Aclaracion-Produccion-Expediente-Y-Limites-Del-Listado.md), menú del video en 14, esquema verificado en 016 y fuentes en 017/11. Cierra la definición técnica de 1.2; no certifica implementación, módulos completos o E2E. Se conserva el contrato de las dos fachadas actuales y sus errores.

Implementación posterior aplicada: [025](Evidencias/025-resolutores-referencias-pruebas.json), 158 pruebas correctas, cero fallos y cero omitidas sobre los working trees identificados por hash. Incluye HTTP TestServer Production y MySQL desechable con datos sintéticos; no acredita API desplegada ni E2E supervisada. Las entradas de este documento ya tienen soporte en las queries del listado. No se crean endpoints de los módulos o permisos nuevos.

## Entradas por origen

| ResolutionSource | Referencia de entrada | Resolución persistida |
|---|---|---|
| RADICACION / WORKFLOW | Radicado y referencias actuales de cada recorrido. | Sin cambios al alcance ENLASE ni a sus controles existentes. |
| PRODUCCION | IdRegistroProduccionDocumental, cadena decimal positiva de hasta ulong.MaxValue. NombreGabinete, IdDocumento e IdExpediente son referencias redundantes opcionales para contrastar/desambiguar. | registro_producion_documental → gabinete/documento y expediente del contexto de Producción. El ID de registro no se presume único fuera de su clave compuesta; si quedan dos filas, conflicto. No se incorpora dueño/usuario como autoridad del cliente. |
| DOCUARCHI | NombreGabinete e IdDocumento positivo. | system1 y documento real dentro del gabinete. El mismo ID en otro gabinete no identifica el mismo documento. |
| MIGRACION | IdRegistroMigracion, cadena decimal positiva de hasta ulong.MaxValue. NombreGabinete e IdDocumento son redundancias opcionales a contrastar. | ra_mig_registro_migracion → system1_id_gabinete/nombre_gabinete/id_imagen → documento real. No se fabrica radicado ni se usa el creador como ACL. |

Los campos nuevos son opcionales en el DTO compartido para conservar WF/RA. Cada discriminante acepta únicamente sus referencias; los campos de otros orígenes se rechazan antes de consultar. No se aceptan valores numéricos de enum como nombres de origen. Los IDs unsigned del origen conservan precisión como cadenas; el documento mantiene el identificador long existente.

Producción utiliza el expediente que valida su módulo: la resolución recupera su referencia, sin introducir un validador de negocio de expediente o una política de niveles en este listado. No se agrega un nuevo permiso a PR/DA/MIG. Se mantienen autenticación y controles existentes; mostrar el menú no autoriza sus operaciones.

En la fachada operacional, SourceModule coincide con el origen explícito. El alias histórico PRODUCCION bajo ResolutionSource=RADICACION continúa normalizado a RADICACION. CONSULTA conserva lectura aunque use otro resolutor. La ausencia de política DELETE para un origen no invalida la lectura ni concede borrado: se conserva CanDelete=false sin extender el catálogo de eliminación.

## Alcance interno y salida

El servicio acredita gabinete/documento desde persistencia y entrega al repositorio un ID resuelto excluido de JSON. El cliente no puede reemplazarlo con StructuredFilters, incluyendo ID y aliases de radicado. Filas/total usan el mismo predicado. Los gabinetes se contrastan con system1 y sus columnas reales; un gabinete sin ENLASE no requiere radicado ficticio.

Meta.DocumentContext conserva las referencias de encaminamiento del origen resuelto; no incluye permisos, propietario o maestros. Los campos internos de predicado y metadatos de columnas no se serializan. Las propiedades nuevas de la respuesta de contexto que sean null se omiten para conservar el JSON WF/RA existente. La API de contexto con radicado en la ruta no incorpora un endpoint nuevo por este cambio: las entradas nuevas se consumen mediante las dos queries de listado.

## Traspaso explícito por repositorio

- MiApp.Models: ampliar el catálogo y las referencias internas/candidato de contexto, sin modelos de permisos nuevos.
- MiApp.DTOs: campos de entrada opcionales de origen y referencias de salida aditivas; predicado resuelto interno con JsonIgnore. Sin nueva matriz de capacidades.
- MiApp.Repository: lector parametrizado de referencias PR/DA/MIG y ámbito del listado por ID resuelto; sin escrituras, políticas de acciones o cambios de almacenamiento.
- MiApp.Services: resolutores y validación técnica por discriminante, adaptación de ambas fachadas y contexto del menú. No evaluar permisos de firma/versiones/reemplazo ni ejecutar sus módulos.
- DocuArchi.Api: ampliar únicamente la extensión DI existente para registrar lectores y resolutores; conservar Controllers/rutas/auth/serialización actuales.
- Core: pruebas de contrato, DI, referencias ambiguas/cruzadas, filtros y MySQL desechable. E2E reales solo con supervisión y datos acordados.

Obligaciones expresas para los hermanos: [AGENTS](../../../../../AGENTS.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), [OPSXJ_BACKEND_RULES](../../../../../openspec/context/OPSXJ_BACKEND_RULES.md) y [contexto multirrepo](../../../../../openspec/context/multi-repo-context.md). No se presume herencia de AGENTS. Métodos nuevos en español/XML útil, nombres impuestos ResolveAsync justificados por interfaz compatible, revisión semántica por miembro/hash. Diagnóstico conserva causa/código disponible de resultados fallidos hasta HTTP, sanitizado/correlacionado también en Production; no registrar excepciones crudas. Validar DOC localmente al cierre sin CI nuevo.

Evidencia del bloque registrada en Evidencias/025-resolutores-referencias-pruebas.json con archivos/hashes, ramas/commits base, aplicación, comandos/resultados y límites reales. La revisión final deberá vincular commits revisados; este traspaso no marca apiErrorReview, LEG o DOC como aprobados. Se preservaron configuraciones privadas de API y trabajo previo mediante comprobaciones de hash/estado. La causa del resultado de contexto se conserva internamente con JsonIgnore; las fachadas mantienen sus errores previos y agregan diagnóstico seguro sin registrar excepciones crudas. Consulta conserva su modo WF previo.
