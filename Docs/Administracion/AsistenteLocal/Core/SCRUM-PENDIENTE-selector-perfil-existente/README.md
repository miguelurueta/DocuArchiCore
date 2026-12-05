# Selector de perfiles existentes en plantillas

Extensión UI de la misma aplicación, en **Plantillas de menús reutilizables → Preparar también un perfil de navegación**. [Tareas16 / D-14 / RQ-40..42](../../../../../openspec/changes/asistente-local-administracion-html-powershell/tasks.md). Antecedentes: [perfil opcional](../SCRUM-PENDIENTE-perfil-opcional-explicito/README.md), [ayuda](../SCRUM-PENDIENTE-ayuda-visible-perfiles/README.md), [UX de perfiles independientes](../SCRUM-PENDIENTE-ux-permisos-perfil/README.md) y [modos SQL](../SCRUM-PENDIENTE-sql-ensayo-aplicacion/README.md). Esta ampliación mantiene separados sus cambios y evidencias.

## Uso

1. Seleccionar Crear o conservar equivalente, o Reutilizar perfil existente.
2. Elegir **Instalación para consultar perfiles**. Se consulta al cambiarla; el botón permite actualizar. Si solo existe una conexión, se usa esa al abrir el modo.
3. Buscar por nombre, código o descripción. Elegir un candidato activo de **Perfiles existentes para elegir**. Se completan código/nombre/descripción; todavía no se declara el perfil.
4. Revisar los campos y pulsar **Incluir perfil**. Después preparar el destino final para volver a comprobar datos y permisos.

| Modo | Qué significa la lista | Qué valida el destino |
|---|---|---|
| Crear o conservar equivalente | Candidatos existentes; también se puede escribir un código nuevo | Código/textos compatibles, sin permisos adicionales incompatibles; puede completar faltantes según contrato previo |
| Reutilizar perfil existente | Códigos de perfiles existentes para usar | Debe existir y estar activo; conserva nombre/descripción/permisos adicionales del destino |

**Ejemplo:** un perfil Consulta documental tiene Ver Administrador y Auditar Contexto Histórico. Si la plantilla solo declara Ver Administrador, Reutilizar conserva ambos; Crear o conservar equivalente informa conflicto por el permiso adicional. Tener nombre parecido o aparecer en la lista no certifica equivalencia ni remapea códigos automáticamente.

La instalación de consulta ayuda a redactar una definición portable: no se guarda en JSON ni se impone como destino final. Cambiarla retira catálogo/selección anteriores, conserva campos escritos y plantilla para revisarlos. No incluir perfil y código manual/JSON siguen disponibles. Inactivos están deshabilitados y ADMIN_SEGURIDAD_RBAC se excluye. Ninguna selección asigna usuarios o escribe DB.

La descripción importada se conserva y es visible/editable en definir. Si el candidato no tiene descripción, definir orienta a Reutilizar: el contrato previo exige texto no vacío para definir; no se inventa un valor para declarar equivalencia. Otros textos inválidos conservan las validaciones previas y el servidor vuelve a contrastar cada destino.

## Alcance, contrato e inventario

Fuentes documentadas: Tools/administracion-local/plantillas.js, ayuda-campos.js y párrafo de ayuda-perfiles.html. Contexto sin cambios: ConsultasRbac, PlantillasRbac, DesplieguesRbac, generadores SQL y transporte. Se reutiliza POST /local/consultas con `{connectionId,operation:"perfiles",parameters:{page,pageSize:200}}`; mismo envelope, autenticación local/sesión/CSRF, tiempos y validación de conexión. No endpoint, contrato ni manejo de errores HTTP nuevo/modificado: ERR no aplica a este incremento frontend, manteniendo la revisión API previa como histórica. No C# productivo modificado: LEG no aplica.

La consulta reúne todas las páginas o descarta el conjunto completo si falla/cambia el total. Límite operativo previo20.000 perfiles. La búsqueda es local, sin distinguir tildes/mayúsculas, hasta100 coincidencias visibles más el candidato seleccionado si quedó fuera del filtro. Se muestra total y se pide afinar búsqueda; no se presenta una página parcial como catálogo completo. Es una ayuda de selección, no una nueva consulta SQL paginada independiente de snapshots: la ruta anterior conserva sus límites/coste.

Repo DocuArchiCore; clases/interfaces/constructores: No aplica. Inventario JS contrastado manualmente; tipos descriptivos, no DTOs compilados.

| Repo | Tipo | Ruta relativa | Clase/interfaz | Nombre exacto | Parámetros/tipos | Retorno | Propósito/dependencias |
|---|---|---|---|---|---|---|---|
| DocuArchiCore | Nueva JS | Tools/administracion-local/plantillas.js | No aplica | limpiarConsultaPerfiles | Ninguno | undefined | Retira datos de consulta, conserva borrador/definición; sincronizarCondiciones |
| DocuArchiCore | Nueva JS | Misma | No aplica | consultarPerfilesExistentes | Ninguno | Promise | Captura origen, consulta páginas200, controla límite/total/resultado completo; solicitar existente |
| DocuArchiCore | Nueva JS | Misma | No aplica | renderizarPerfilesConsultados | Ninguno | undefined | Normalización/filtro/ordenación,100 opciones y selección persistente, textContent, inactivos deshabilitados |
| DocuArchiCore | Nueva JS | Misma | No aplica | seleccionarPerfilExistente | Ninguno | undefined | Valida candidato/origen/activo y copia campos, sin declarar ni certificar equivalencia |
| DocuArchiCore | Modificada JS | Misma | No aplica | sincronizarCondiciones | Ninguno | undefined | Busy/visibilidad de4 campos nuevos y controles según modo/catálogo |
| DocuArchiCore | Modificada JS | Misma | No aplica | sincronizarDatosPerfil | plantilla:objeto, reiniciar:boolean=false | undefined | Conserva descripción importada y limpia selección al reemplazar definición |
| DocuArchiCore | Modificada JS | Misma | No aplica | cambiarModoPerfil | Ninguno | Promise | Consulta origen cuando está elegido y falta catálogo; mantiene No incluir explícito |
| DocuArchiCore | Modificada JS | Misma | No aplica | hayPerfilPendiente | plantilla:objeto=definicion | boolean | Ahora compara también descripción visible con la declarada |
| DocuArchiCore | Modificada JS | Misma | No aplica | cargarConexionesUbicacion | Ninguno | Promise | Añade selector de consulta de perfiles sin alterar destino actual; conexión única predeterminada |
| DocuArchiCore | Estado/handlers JS | Misma | No aplica | perfilesConsultados, perfilesConsultaConexion, perfilCandidato, descripcionPerfilPredeterminada; portableAgregarPerfil.onclick y handlers de4 campos/consulta | array/string/objeto/string; eventos | Estado/DOM/Promise | Describe selección y contexto efímero; Incluir usa descripción visible; código manual retira selección vinculada |
| DocuArchiCore | Ayuda JS/HTML | Tools/administracion-local/ayuda-campos.js,ayuda-perfiles.html | No aplica | campos; elegir-perfil-existente | array; DOM | Texto/DOM |4 ayudas nuevas,33 artículos totales, ejemplos y diferencia de modos |

Se excluyen funciones sin cambios, backend/C#/repos hermanos y bases del usuario: solo contexto previo y pruebas. DesplieguesRbac sigue siendo autoridad de equivalencia/estado/permisos; una respuesta SELECT no equivale a validar un plan. Revisiones y paquetes de seis archivos conservados.

## Casos

| Caso | Actor/precondición | Principal/resultado | Alternativas/errores |
|---|---|---|---|
| UC-PICK-01 Consultar/elegir | Operador con sesión y conexión aprobada | Consulta completa, filtra, elige candidato y ve sus textos | Vacío/inactivo/reservado; fallo de página retira catálogo; sin cambio de plantilla |
| UC-PICK-02 Declarar | Candidato o código escrito, modo definir/requerir | Incluir agrega código/permisos y textos solo en definir | Vacía descripción del candidato orienta a requerir; importación preserva texto; No incluir retira declaraciones sin revocar DB |
| UC-PICK-03 Preparar destino | Plantilla válida y responsable | Contrato backend previo conserva perfil equivalente o reutilizado | Extras/nombre distinto bloquean definir; requerir conserva extras; origen consultado no vincula destino |
| UC-PICK-04 Cambiar origen/filtrar | Catálogo consultado | Buscar conserva selección; cambiar origen retira lista y consulta nueva | No mezcla listas ni descarta campos/plantilla; no se serializan conexiones/IDs ni personas |

## Vistas requeridas

Cuatro vistas canónicas manuales. code_* resuelve a símbolos/archivos/tablas reales; external_* a operador/backend fuera del incremento UI; concept_* a estados de interacción. Sin operación HTTP nueva que exija secuencia adicional.

```mermaid
flowchart LR
  code_consulta["consultarPerfilesExistentes() [code]"] --> code_solicitar["solicitar(ruta, datos) [code]"]
  code_consulta --> code_render["renderizarPerfilesConsultados() [code]"]
  code_render --> code_elegir["seleccionarPerfilExistente() [code]"]
  code_elegir --> code_incluir["portableAgregarPerfil.onclick [code]"]
```

```mermaid
flowchart LR
  code_perfil["adm_perfil: lectura de candidatos [code]"]
  code_relacion["adm_perfil_permiso: validación previa existente [code]"] --> code_perfil
  code_relacion --> code_permiso["adm_permiso [code]"]
  concept_contexto["Instalación de consulta: no se persiste en plantilla [concept]"]
```

```mermaid
flowchart LR
  concept_sinLista["Sin catálogo consultado [concept]"] --> concept_cargando["Consultando todas las páginas [concept]"]
  concept_cargando -->|Completo| concept_lista["Candidatos disponibles [concept]"]
  concept_cargando -->|Error| concept_sinLista
  concept_lista --> concept_elegido["Elegido como borrador [concept]"]
  concept_elegido -->|Incluir| concept_declarado["Declarado en plantilla [concept]"]
  concept_lista -->|Cambiar origen| concept_sinLista
```

```mermaid
flowchart TD
  external_operador["Operador local [external]"] --> code_consulta["consultarPerfilesExistentes() [code]"]
  code_consulta --> code_elegir["seleccionarPerfilExistente() [code]"]
  code_elegir --> code_incluir["portableAgregarPerfil.onclick [code]"]
  code_incluir --> code_backend["Crear-ModeloDespliegueRbac(Solicitud, Plantilla, Snapshot): contexto sin cambios [code]"]
  code_backend --> concept_plan["Conservar/reutilizar o conflicto, sin escribir DB [concept]"]
```

El backend de la última vista es código de contexto sin modificación; se inspeccionó su comparación real. El orden de escritura SQL sigue el incremento anterior y nunca se ejecuta desde esta selección UI.

## Verificación y evidencia

```powershell
node Tools/administracion-local/tests/selector-perfil-aceptacion.mjs
```

Reutiliza14 casos de perfiles y agrega10 del selector con consultas/planes reales sobre dos bases MySQL5.7 Docker: equivalencia/extras por modo, más de200 perfiles, candidato de última página, copia explícita, JSON sin conexión/IDs, inactivos/reservados/acentos/HTML como texto, reutilización sin personas, cambio de origen, descripción vacía/importada, fallo inyectado de segunda página solo en navegador y320px. Regresión adicional de ayuda33 campos y perfil opcional. Sin DML del usuario ni bases reales; no acredita MySQL5.1, login/React/OCR o producción. No se ejecuta SQL de la grabación.

DOC-01..08 guía contraste manual de fuentes/firmas/casos/inventario/cuatro vistas y evidencia actual; no certificación Roslyn PS/JS. [Resultados y hashes vigentes](evidencias/revision-local.json), manteniendo reportes previos en sus carpetas. Sin CI/publicación/commit y fuera de C# de la API principal.
