# SCRUM-503 — Fuentes y contexto mínimo de los resolutores nuevos

Este documento conserva la exploración previa de los tres resolutores aprobados por Q-01. Su implementación posterior está registrada en 18/025; los módulos completos de Producción, DocuArchi y Migración siguen fuera de este SCRUM. Las hipótesis exploratorias se interpretan con la aclaración vigente 17, sin duplicar validaciones de los módulos.

Estado posterior vigente: los tres resolutores de referencias están aplicados y probados en [025](Evidencias/025-resolutores-referencias-pruebas.json), con contrato definitivo en [18](18-Contrato-Referencias-Y-Traspaso-Resolutores.md). El resto de este documento conserva el descubrimiento y las hipótesis de su fase exploratoria; los apartados candidatos/pendientes no sustituyen 17/18 ni ordenan trasladar políticas de módulos al listado. Los módulos completos no se implementan aquí. Runtime desplegado/E2E y revisión final siguen pendientes.

Aclaración vigente del usuario: el objetivo es actualizar la API de listado documental. Este documento caracteriza fuentes para ese contexto; no añade APIs de módulo, esquemas de eliminación ni cambios al DELETE/almacenamiento. La propuesta posterior de elegir documento individual frente a conjuntos no quedó aprobada y se retira como una decisión bloqueante. Mantener el contrato/componente compartido como centro de la entrega y los hallazgos como referencias técnicas.

Corrección posterior explícita: [17](17-Aclaracion-Produccion-Expediente-Y-Limites-Del-Listado.md) establece que Producción siempre requiere expediente y que cada módulo realiza sus validaciones. Se retira el supuesto de Producción sin expediente y la pregunta asociada. Los hallazgos de políticas legadas de este documento son antecedentes; no ordenan reproducirlas en el listado ni crear evaluadores de permisos. El listado conserva sus controles existentes y entrega datos/referencias/descriptores.

Se contrastaron fuentes del legado, inicialización/identidades modernas y las fronteras reales del listado. Cuatro consultas de metadatos DA verificaron ocho tablas, todas InnoDB, y 189 columnas; no se leyeron filas de negocio ni ejecutaron login, API, E2E o escrituras. Evidencia de esquema: [016](Evidencias/016-esquema-fuentes-resolutores.json). Fuentes y límites: [017](Evidencias/017-fuentes-resolutores.json).

Antecedentes: [resumen](01-Resumen.md), [contrato candidato](05-Contratos-Api.md), [permisos e historial](09-Historial-Versiones-Permisos.md) y [refinamiento](../../../../../openspec/changes/scrum-503-p-be-actualizar-listado-documental-permi/refinement.md). La normalización de permisos queda diferida por Q-04; los nueve campos nuevos están verificados en [015](Evidencias/015-verificacion-metadatos-permisos-aplicados.json).

## Fuentes reales e identidades

| Resolutor aprobado | Fuente de referencia comprobada | Identidad necesaria | Límite de lo acreditado |
|---|---|---|---|
| Producción | `registro_producion_documental`: ID de inventario, usuarios de Gestión, empresa, documento de gabinete, gabinete, radicado y expediente. La nulabilidad histórica de una columna no define los casos válidos del módulo. | Actor autenticado y contexto con expediente del módulo de Producción. | Resolver referencias persistidas coherentes y conservar controles existentes; no trasladar políticas de niveles/acciones al listado ni inferir equivalencia entre identidades. |
| DocuArchi | `system1` identifica el gabinete; el documento se identifica por su ID dentro de ese gabinete. El legado consulta permisos de grupo/usuario por gabinete. | Usuario DA acreditado, relación con Gestión y grupo DA cuando corresponda. | La inicialización y lectura de usuario DA ya tienen piezas modernas, pero no equivalen a un módulo de consulta completo ni al resolutor aprobado ya implementado. |
| Migración | `ra_mig_registro_migracion`: PK propia, gabinete, documento, creador Gestión, referencias anterior/nueva de versión, estados y datos de origen. | Actor Gestión y relaciones que acrediten acceso al documento/contexto. | El creador de la migración y su login son datos de trazabilidad; no se demuestra por ellos una política universal de acceso exclusiva del creador. |

No se requiere que existan pantallas o APIs nuevas de esos módulos para documentar las fuentes. La futura implementación mínima consulta referencias persistidas y produce contexto para el componente compartido; no migra archivos, genera documentos ni reproduce el módulo completo.

## Producción

El [lector legado de inventario](../../../../../../../Gestion/ClassGaProducionDocumental.vb), `Solicita_estructura_id_registro_produccion` (línea 395), devuelve referencias de gabinete/documento y contexto. La lectura SQL usa solo el número de inventario y toma una fila; no copiar esa selección como autorización o garantía de unicidad.

El esquema actual acredita:

- PK compuesta: `ID_REGISTRO_PRODUCION_DOCUMENTAL` y `remit_dest_interno_idremit_dest_interno`. El número de inventario es BIGINT UNSIGNED; no presumir unicidad física por ese componente aislado.
- `ID_DOCUMENTO_DOCUARCHI_ALMACEN` permite NULL y tiene default 0; `NOMBRE_GABINETE` y `RADICADO_DOCUMENTO` permiten NULL. Un registro de producción no demuestra que exista un documento almacenado o un radicado.
- Existen `ID_USUARIO_GESTION`, `ID_EMPRESA_DOCUMENTO`, estados de eliminación/almacenamiento y referencia opcional a expediente. Estas identidades/estados deben contrastarse con su función, no concatenarse como sustituto de un permiso.

El recorrido legado `Activa_visualizacion_documento_producion` (línea 7704) atraviesa expediente → nivel y comprueba propiedad del nivel o permiso de usuario. Las fuentes son `ra_pro_niveles`, `ra_pro_niveles_has_expediente_archivo` y `ra_pro_permisos_niveles`. Se conservan como exploración del módulo legado, sin incorporarlas como evaluador de acceso o apertura nuevo en el listado. Sus reglas corresponden al módulo que las aplica.

Contexto mínimo candidato: contexto de expediente de Producción, referencia al registro, ámbito de origen suficiente para resolver su clave compuesta y, si se suministran, gabinete/documento como referencias redundantes a contrastar. No aceptar un propietario del cliente como autoridad. Las referencias persistidas deben identificar el contexto solicitado sin ampliar el conjunto; ambigüedad no se resuelve con First/Limit 1. Esta caracterización no agrega campos obligatorios al contrato público sin diseño/compatibilidad.

Pendiente técnico: completar la resolución de las referencias del contexto de Producción con expediente. La búsqueda del bloque 2 también contrastó Lista_documentos_relacionados_expediente_producion (línea 2516) y Solicita_estructura_id_registro_produccion (395). La pregunta posterior del agente sobre acceso sin expediente fue incorrecta y quedó resuelta por la aclaración del usuario: Producción requiere expediente y valida sus reglas en su propio módulo. No queda una decisión de permisos pendiente para ese supuesto y no se exige implementar/probar un caso válido de Producción sin expediente.

## DocuArchi

El gabinete se resuelve desde `system1.id_gabinete` y su `NOMBRE` único. La identidad de un documento es gabinete + ID del documento; no usar un ID sin gabinete ni exigir inventario de Producción para una lectura documental DA que no lo requiera.

La [política legada de gabinete](../../../../../../../Docuarchi/ClassDaGabinete.vb), `SolicitaPermisosGeneralesGabinete` (línea 7137), consulta primero permisos del grupo cuando hay grupo; solo si no encuentra concesión de grupo consulta permisos individuales. Sin grupo consulta al usuario. No sumar ambas fuentes mediante OR ni trasladar automáticamente una precedencia de otro permiso moderno a la consulta documental.

Los campos y tablas verificados incluyen `CONSULTA_IMAGEN`, `ELIMINAR_REGISTRO` y otros permisos específicos en `permisos_grupos_gabinetes` / `permisos_usuarios_gabinetes`; la firma con certificado DA está en la fuente individual ya caracterizada. Esta evidencia no define por sí sola toda la política de consulta y no autoriza reemplazarla por un claim global nuevo.

Piezas modernas reutilizables: [UsuariosDAR](../../../../../../MiApp.Repository/Repositorio/Docuarchi/Usuario/UsuariosDAR.cs), [inicio DA](../../../../../../MiApp.Services/Service/Docuarchi/Inicio/InicioModuloDocuarchiL.cs) y las relaciones Gestión↔DA (`Relacion_Da`, `Relacion_Gestion`). Los números de usuario Gestión/DA/WF y sus logins no se presumen iguales. El backend acredita identidad y pertenencia al grupo, no el payload del frontend.

Contexto mínimo candidato: `IdGabinete` + `IdDocumento`, referencias positivas que el servidor resuelve y autoriza. No usar `CONSULTA_IMAGEN` como una nueva barrera funcional del endpoint de apertura; el acceso al contexto/listado y las restricciones de cada operación se mantienen diferenciados conforme a las decisiones previas del usuario.

## Migración

El [lector legado de migraciones](../../../../../../../Gestion_migracion/Class_ra_mig_registro_migracion.vb), `Solicita_estructura_registro_migracion_documento` (línea 687), devuelve `system1_id_gabinete`, `nombre_gabinete`, `id_imagen` y las referencias de versión. Su PK `id_registro_migracion` es BIGINT UNSIGNED.

El esquema también contiene `id_usuario_gestion_registro`, `user_loguin`, `estado_eliminado`, `id_registro_version_nuevo`, `id_registro_version_anterior` y datos de eliminación del archivo fuente. No hay una columna de radicado en esa tabla.

- Contexto mínimo candidato: `IdRegistroMigracion`; gabinete/documento se obtienen desde persistencia y se contrastan con `system1` y la fila real del gabinete.
- Conservar precisión de IDs unsigned en el contrato nuevo; una cadena decimal es candidata para el identificador de origen, como en historial. No cambiar formatos históricos sin compatibilidad.
- La eliminación del archivo fuente de migración no demuestra eliminación del documento actual del gabinete. Distinguir estados y no bloquear automáticamente por una fecha de limpieza del origen.
- La referencia de versión nueva puede ser histórica si el documento recibió otras versiones; acreditar pertenencia, sin restaurar esa versión ni confundirla con la representación actual.
- Los campos de rutas físicas y URL de origen no se exponen en el contexto público ni autorizan la resolución.

El generador legado de consulta filtra datos configurados y comprueba referencia de versión nueva, pero el método inspeccionado no acredita por sí solo una ACL completa del actor. La referencia al creador no justifica imponer una política de solo documentos propios. La búsqueda adicional del bloque 2 confirma una concesión existente de consulta del módulo: UTIL_MODULO_CONSULTA_MIGRA_FORMATO_ARCHIVO se transforma en gd.migra.consulta, mediante Constructoras/GestionDocumentalClaimsBuilder.cs:88 y Permisos/DocuArchiPermissionsGD.cs:82 de MiApp.Services. No crear un permiso equivalente nuevo. Queda por implementar y probar su adaptación con la pertenencia registro→gabinete/documento; no confundirla con concesión de acciones o limitarla al creador. No habilitar acceso universal por ausencia de una comprobación en un fragmento legado.

## Consecuencia para el contrato compartido

El [modelo actual](../../../../../../MiApp.Models/Models/GestorDocumental/ContextoDocumental/ContextoDocumentalModels.cs) solo registra resolutores RA/WF. El [servicio de contexto](../../../../../../MiApp.Services/Service/GestorDocumental/ContextoDocumental/ContextoDocumentalService.cs), el [servicio operacional](../../../../../../MiApp.Services/Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosOperacionalService.cs) y el [repositorio de listado](../../../../../../MiApp.Repository/Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/IListaDocumentosRadicadosRepository.cs) exigen radicado y relación ENLASE. No basta añadir tres valores al enum o emitir permisos.

Propuesta mínima para revisar, aún sin cambiar DTOs/Controllers:

| Recorrido | Referencia y alcance canónico |
|---|---|
| WF/RA actuales | Mantener radicado y referencias WF/RA admitidas; mismo alcance ENLASE protegido y mismas validaciones. |
| Producción independiente | Referencia de producción acreditada y documento/gabinete resueltos; resolver el componente adicional/ámbito necesario para la clave compuesta sin confiar en el cliente como autoridad. |
| DocuArchi independiente | Gabinete/documento acreditados por su política propia; no requiere fabricar radicado o inventario. |
| Migración independiente | Registro de migración acreditado → gabinete/documento; no inferir radicado desde campos de búsqueda/origen. |

La hipótesis exploratoria de limitar los nuevos contextos al documento seleccionado no modifica el alcance aprobado ni se presenta como otro tipo de API. La API de listado compartida sigue siendo la entrega; sus filas/contextos y acciones se definen dentro del contrato existente ampliado. No construir módulos, árboles de expedientes/carpetas o listados completos nuevos como prerrequisito de esta actualización.

Separar internamente la relación por radicado del ámbito por documento acreditado; el predicado de seguridad procede del servidor y protege por igual filas y total. No relajar el predicado ENLASE de WF/RA ni permitir que StructuredFilters lo reemplace. Radicado, cuando realmente exista en el nuevo origen, se informa como dato verificado, no como requisito ficticio ni clave autorizante del cliente.

Revisar la validación por discriminante del resolutor: referencias exigidas y ajenas por cada origen, tipos/rangos, SourceModule y ResolutionSource coherentes, valores públicos explícitos y rechazo de códigos numéricos de enum no previstos. No crear nuevas tablas para expresar estas referencias. Los nombres de campos de este documento son candidatos, sujetos al contrato final y pruebas de serialización.

CONSULTA mantiene solo lectura también para los nuevos orígenes. El alias histórico PRODUCCION bajo resolver RADICACION sigue normalizándose a RA; un resolver explícito PRODUCCION es distinto. El catálogo de contextos/listado no debe extender automáticamente los módulos que admite DELETE. Por ejemplo, un origen MIG aprobado no crea una política moderna de borrado MIG ni permite forzarlo como Producción para superar su validación.

Resolver un documento tampoco amplía el PATCH WF/RA de tipología, concede firmas/versiones por otro módulo ni crea historial/inventario. Ausencia de documento almacenado no se suple con archivos temporales o altas. Mantener la implementación de eliminación del repo nuevo y las políticas DA existentes.

## Pendientes concretos y pruebas

1. Cerrar las referencias/contexto de Producción con expediente ante su clave compuesta, sin exigir otra API, construir el módulo completo o duplicar sus validaciones.
2. Resolver referencias DA conservando identidad y controles existentes; la exploración de políticas del módulo no implica introducir otras en el listado.
3. Resolver registro MIG→gabinete/documento sin radicado ficticio, conservando controles existentes y sin convertir al creador en una nueva regla de autorización.
4. Definir contexto de resultado y predicado por documento de forma aditiva, manteniendo las dos rutas de listado actuales. No fijar HTTP nuevo sin las pruebas ERR/compatibilidad del contrato.
5. Probar referencias cruzadas, IDs duplicados de componente PR, otro gabinete con mismo ID, registros sin documento, ausencia de radicado cuando corresponda al origen, contradicciones de nombre/ID de gabinete y precisión unsigned. PR utiliza contexto con expediente; otros orígenes no heredan esa condición. Verificar filas/total y consultas sin escrituras. Permisos y reglas de negocio de acciones se prueban dentro de cada módulo.

La inspección caracteriza fuentes y contratos candidatos; no afirma que los tres resolutores estén implementados ni completamente definidos. Las validaciones runtime y E2E supervisadas siguen pendientes. No se modifica almacenamiento, se aplica nuevo SQL ni se ejecuta lógica de los módulos en esta exploración.
