# Inventario, casos y cuatro vistas del cambio

Repositorio DocuArchiCore. Alcance: `Tools/administracion-local/plantillas.js`; clase/interfaz no aplica. Tipos observados JS, sin declaración TypeScript. Contexto inspeccionado e intacto: Obtener-PlanPublico (PlanRbac.ps1), Crear-ModeloDespliegueRbac (DesplieguesRbac.ps1), Exportar-PaqueteRbac (PaquetesSql.ps1). Excluidos con motivo: consultas/SQL internos sin cambios, repos hermanos, C#, CI y DB real. Sin certificación Roslyn.

| Tipo | Nombre exacto | Parámetros/tipos observados | Retorno | Descripción/dependencias |
|---|---|---|---|---|
| Función nueva | obtenerReservasPendientes | Ninguno | array de nodos | Filtra revision.arbol por proposed true e id null |
| Función nueva | actualizarEstadoExportacion | Ninguno | undefined | Fuente única de habilitación/explicación; lee revision, ocupado y checkboxes; lista pendientes con textContent |
| Función nueva | volverAReservasPendientes | Ninguno | undefined | Selecciona primer control pendiente, invalida plan, cambia etapa y enfoca sin recargar destino |
| Función modificada | ejecutar | tarea: función async | Promise | Finally habilita controles y aplica actualizarEstadoExportacion para respetar plan/confirmaciones |
| Función modificada | invalidarPortable | Ninguno | undefined | Descarta revisión/paquete y refresca estado de exportación |
| Función modificada | mostrarRevision | p: plan público | undefined | Conserva proyección existente; reinicia confirmaciones y refresca estado antes de mostrar revisión |

HTML generado: portableDisponibilidadSql (status aria-live), portableMotivoBloqueoSql, portableReservasPendientes y portableCompletarReservas. portableExportar enlaza la explicación por aria-describedby. Listeners change de las tres confirmaciones llaman actualizarEstadoExportacion; click de Completar reservas llama volverAReservasPendientes. No estado global nuevo; se conserva la revisión vigente.

## Casos

| Caso | Actor/precondición | Principal | Alternativa/error | Resultado/símbolos |
|---|---|---|---|---|
| UC-01 Borrador bloqueado | Operador con propuesta sin IDs nuevos | Revisa explicación y lista | Marcar revisión no habilita | actualizarEstadoExportacion mantiene disabled |
| UC-02 Completar | Operador con reserva DBA del destino | Vuelve, captura pendientes, prepara nuevamente | Reserva parcial mantiene borrador y lista solo faltantes | volverAReservasPendientes conserva datos e invalida plan |
| UC-03 Confirmar/exportar | Operador con plan aplicable | Confirma lo requerido y genera | Al desmarcar o repreparar vuelve a bloquear | actualizarEstadoExportacion; servidor revalida de nuevo |
| UC-04 Bypass | Cliente con sesión válida intenta exportar borrador directamente | Servidor rechaza 409 | Sin confirmación requerida rechaza 400 | Exportar-PaqueteRbac intacto; sin archivos publicados |

Autorización/contrato: mismos endpoints POST /local/despliegues/planes y /local/paquetes, sesión/Origin/CSRF y body existentes. No se agrega DTO ni endpoint. Habilitación UI no garantiza que el plan no haya vencido o cambiado el snapshot; el servidor conserva esas comprobaciones.

## Flujo

```mermaid
flowchart TD
  code_revision["mostrarRevision(p) [code]"] --> code_estado["actualizarEstadoExportacion [code]"]
  code_estado --> concept_aplicable{"¿Plan aplicable? [concept]"}
  concept_aplicable -->|No| code_pendientes["obtenerReservasPendientes [code]"]
  code_pendientes --> concept_bloqueo["Explicar bloqueo y menús pendientes [concept]"]
  concept_bloqueo --> code_volver["volverAReservasPendientes [code]"]
  code_volver --> external_dba["Operador captura reserva DBA del destino [external]"]
  external_dba --> code_plan["planificar existente [code]"]
  code_plan --> code_revision
  concept_aplicable -->|Sí| concept_confirmar["Confirmaciones requeridas [concept]"]
  concept_confirmar --> code_estado
```

## Secuencia de recuperación

```mermaid
sequenceDiagram
  actor external_operador as Operador [external]
  participant code_volver as volverAReservasPendientes [code]
  participant code_pendientes as obtenerReservasPendientes [code]
  participant code_invalidar as invalidarPortable [code]
  participant code_etapa as etapa [code]
  external_operador->>code_volver: Completar reservas de ID
  code_volver->>code_pendientes: obtenerReservasPendientes()
  code_pendientes-->>code_volver: nodos nuevos con id null
  code_volver->>code_invalidar: invalidarPortable()
  code_volver->>code_etapa: etapa(1)
  code_volver-->>external_operador: Foco en primer ID pendiente, valores conservados
```

## Componentes

```mermaid
flowchart LR
  code_js["plantillas.js: estado y recuperación [code]"] --> code_plan["mostrarRevision y planificar [code]"]
  code_plan --> code_solicitar["solicitar existente [code]"]
  code_solicitar --> external_servidor["HttpListener / servidor sin cambios [external]"]
  external_servidor --> code_publico["Obtener-PlanPublico [code]"]
  external_servidor --> code_exportar["Exportar-PaqueteRbac [code]"]
```

## Estados

```mermaid
flowchart LR
  concept_sin["Sin propuesta [concept]"] -->|Preparar| concept_borrador["Borrador sin reservas [concept]"]
  concept_borrador -->|Volver y completar| concept_sin
  concept_sin -->|Preparar completo| concept_confirmaciones["Aplicable, faltan confirmaciones [concept]"]
  concept_confirmaciones -->|Confirmar todas| concept_listo["Listo para solicitar paquete [concept]"]
  concept_listo -->|Desmarcar| concept_confirmaciones
  concept_listo -->|Volver o editar| concept_sin
  concept_listo -->|Servidor revalida y exporta| concept_paquete["Cuatro archivos generados [concept]"]
```

code resuelve a símbolos reales de los archivos incluidos/contexto. external representa actores o el proceso fuera del frontend; concept representa estados de la interacción, no clases. Diagramas requeridos para este alcance: flujo, secuencia, componentes y estados; revisión manual.
