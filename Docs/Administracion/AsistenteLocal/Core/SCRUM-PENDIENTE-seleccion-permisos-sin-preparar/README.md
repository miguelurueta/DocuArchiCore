# Selección de permisos pendiente de preparar

Corrección incremental del [administrador UX](../SCRUM-PENDIENTE-ux-permisos-perfil/README.md), dentro del mismo asistente. [Tareas14 / D-12 / RQ-36](../../../../../openspec/changes/asistente-local-administracion-html-powershell/tasks.md). No cambia APIs, SQL ni tablas. El caso observado marcó7 permisos y pasó a revisión con0 acciones; el archivo de ensayo no tenía UPDATE/INSERT. El video y SQL del usuario se revisaron localmente; sus datos privados no se copian a la documentación.

Ahora la cabecera muestra **Hay7 permisos seleccionados sin preparar** y el botón **Preparar retiro (7)** (o agregar/reactivar según vista). Revisar propuesta y Preparar propuesta ejecutan la misma validación y permanecen en edición antes de cualquier POST de plan. No se convierten casillas en acciones automáticamente. Preparar el lote, desmarcar o Limpiar selección elimina el bloqueo. Un cambio ya preparado se conserva al bloquear otra selección; el perfil vacío sin casillas sigue permitido. Sin selección, el mantenimiento sin acciones conserva el comportamiento previo; este incremento no prohíbe todas las propuestas sin DML.

[Ayuda de usuario actualizada](../../../../../Tools/administracion-local/ayuda-perfiles.html#perfiles-independientes). Auditoría y aplicación externa DBA siguen siendo prerrequisitos del incremento previo, sin instalación automática ni revocación inmediata JWT.

## Alcance e inventario contrastado

Fuente documentada: Tools/administracion-local/perfiles.js y párrafo añadido en ayuda-perfiles.html. Contexto: consultas/planes/exportación y contratos anteriores, sin cambios. Exclusiones: otros métodos sin modificaciones, C#, APIs productivas y datos reales. LEG-01..08 no aplica: no hay C# de producción. ERR-01..08 no se activa: no cambia contrato ni manejo de errores HTTP; aviso/guard son validaciones del formulario antes de la petición. Se conserva revisión API anterior como histórica.

Repo DocuArchiCore; clase/interfaz/constructor: No aplica. Tipos JS describen ejecución, no DTO compilado.

| Repo | Tipo | Ruta relativa | Clase/interfaz | Nombre exacto | Parámetros/tipos | Retorno | Descripción/dependencias |
|---|---|---|---|---|---|---|---|
| DocuArchiCore | Nueva función JS | Tools/administracion-local/perfiles.js | No aplica | mensajeSeleccionSinPreparar | Ninguno | string | Cantidad y acción de vista desde seleccionados y perfilAccionLote, sin escribir ni incluir login |
| DocuArchiCore | Modificada JS | Misma | No aplica | actualizarControles | Ninguno | undefined | Actualiza aviso live, visibilidad/texto/busy del botón de cabecera; conserva selección/acciones |
| DocuArchiCore | Modificada JS | Misma | No aplica | preparar | Ninguno | Promise | Rechaza selección pendiente antes de validaciones restantes y POST; ambos botones comparten guard |
| DocuArchiCore | DOM/evento | Misma | No aplica | perfilSeleccionSinPreparar, perfilPrepararSeleccion; onclick | status/Element; evento | DOM | Aviso aria-live y preparación explícita mediante ejecutar(prepararLote) existente |

El error usa ejecutar existente: role alert y foco en perfilError, seguido de restauración de controles. La validación no agrega, revoca o borra relaciones y no interpreta selección como permiso efectivo.

## Casos

| Caso | Actor/precondición | Principal/resultado | Alternativas/errores |
|---|---|---|---|
| UC-SEL-01 Selección sin acción | Operador, destino/perfil consultados y7 casillas | Pulsar cualquiera de los dos accesos a revisión: aviso con cantidad/acción, edición visible, cero POST de plan | Preparar retiro desde cabecera elimina bloqueo y crea acciones explícitas |
| UC-SEL-02 Propuesta mixta | Existe1 cambio preparado, nueva selección de alta/reactivación | Ambos accesos bloquean sin perder el cambio anterior | Desmarcar/limpiar elimina aviso; nunca aplica automáticamente la selección |
| UC-SEL-03 Continuar correctamente | Sin selección sin preparar | Revisión/confirmaciones/paquete existentes | Crear perfil vacío válido; conflictos/auditoría se revisan en servidor como antes; ningún DML HTTP |

## Vistas requeridas

Cuatro vistas canónicas manuales. code_* son funciones/archivos/tablas reales; concept_* estados de UI; external_* operador/DBA ajenos al módulo. No ruta HTTP nueva que requiera secuencia adicional.

```mermaid
flowchart LR
  code_ui["perfiles.js [code]"] --> code_controles["actualizarControles() [code]"]
  code_controles --> code_mensaje["mensajeSeleccionSinPreparar() [code]"]
  code_ui --> code_preparar["preparar() [code]"]
  code_preparar --> code_mensaje
```

```mermaid
flowchart LR
  code_relacion["adm_perfil_permiso: sin cambio de estructura [code]"] --> code_perfil["adm_perfil [code]"]
  code_relacion --> code_permiso["adm_permiso [code]"]
  concept_validacion["Validación local: no escribe tablas [concept]"]
```

```mermaid
flowchart LR
  concept_seleccion["Casillas marcadas sin acción [concept]"] -->|Revisar| concept_bloqueo["Edición y aviso: sin POST [concept]"]
  concept_bloqueo -->|Preparar lote explícito| concept_cambios["Acciones preparadas [concept]"]
  concept_bloqueo -->|Limpiar o desmarcar| concept_sinSeleccion["Sin selección pendiente [concept]"]
  concept_cambios --> concept_revision["Revisión existente [concept]"]
  concept_sinSeleccion --> concept_revision
```

```mermaid
flowchart TD
  external_operador["Operador local [external]"] --> code_preparar["preparar() [code]"]
  code_preparar --> concept_guard["¿Hay selección sin preparar? [concept]"]
  concept_guard -->|Sí| code_aviso["mensajeSeleccionSinPreparar() [code]"]
  concept_guard -->|No| concept_plan["Solicitar plan existente [concept]"]
  concept_plan --> external_dba["DBA aplica paquete revisado externamente [external]"]
```

## Verificación y límites

```powershell
node Tools/administracion-local/tests/seleccion-permisos-aceptacion.mjs
node --check Tools/administracion-local/perfiles.js
openspec.cmd validate asistente-local-administracion-html-powershell --strict
```

Reutiliza aceptación de perfiles/UX y agrega reproducción de7 casillas para ambos botones y selección mixta de agregar/reactivar. Verifica aviso accesible/foco, cero POST, desmarcado/limpieza, botón de cabecera y continuidad hasta paquete. Las regresiones existentes cubren perfil vacío, SQL/auditoría/replay y320px. Cuenta SELECT separada de DBA, HttpListener/Chromium/PowerShell reales sobre dos bases MySQL5.7 Docker propias con datos sintéticos. No se ejecuta SQL del usuario ni se tocan bases reales; no acredita MySQL5.1, login/React/OCR ni producción.

DOC-01..08 guía contraste manual de fuentes/inventario/casos/cuatro vistas y evidencia. No hay certificación Roslyn PS/JS ni fidelidad total del producto. [Resultados y hashes actuales](evidencias/revision-local.json); se conserva evidencia previa en sus carpetas. Sin CI/publicación/commit.
