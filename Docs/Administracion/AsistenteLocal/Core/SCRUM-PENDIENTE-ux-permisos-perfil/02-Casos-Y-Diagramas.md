# Casos y diagramas del incremento UX

| Caso | Actor / precondición | Principal / resultado | Alternativas / errores |
|---|---|---|---|
| UC-UX-01 Explorar | Operador local, sesión/CSRF, conexión aprobada | Consultar perfil, abrir vista, filtrar/buscar y paginar25; conteos globales y total filtrado | Vacío orienta; entrada400, perfil409, lectura segura503/504/500; sin DML |
| UC-UX-02 Preparar lote | Página consultada con permisos administrables | Marcar filas y pulsar acción de vista; guardar Map hasta100, mostrar propuesta sin aplicar | Checkbox solo selecciona; catálogo/perfil inactivo no seleccionable; superar100 rechaza lote completo |
| UC-UX-03 Revisar/deshacer | Map con cambios | Pendientes muestra estado/acción; deshacer uno; filtros/páginas conservan otros | Cambiar contexto confirma descarte; cancelar restaura selector y propuesta |
| UC-UX-04 Generar paquete | Responsable/motivo, acciones válidas | Plan existente, revisar impacto/reactivaciones, exportar cinco archivos, DBA ejecuta fuera | Auditoría ausente bloquea mantenimiento; perfil vacío permitido; conflicto exige nueva revisión; no revocación JWT inmediata |

Se requieren cuatro vistas canónicas y una secuencia de la nueva ruta. code_* resuelve a funciones/archivos/tablas reales; external_* son operador/proveedor/DBA ajenos a código; concept_* estados de interacción sin clase inventada.

```mermaid
flowchart LR
  code_ui["perfiles.js [code]"] --> code_http["Resolver-PeticionAsistente(Estado, Contexto) [code]"]
  code_http --> code_catalogo["Consultar-CatalogoPermisosPerfil(Estado, Solicitud) [code]"]
  code_catalogo --> code_lector["Leer-FilasCatalogo(Conexion, Sentencia, Parametros, Transaccion) [code]"]
  code_ui --> code_plan["Crear-PlanPerfilIndependiente(Estado, Sesion, Solicitud, RequestId) [code]"]
```

```mermaid
flowchart LR
  code_relacion["adm_perfil_permiso [code]"] --> code_perfil["adm_perfil [code]"]
  code_relacion --> code_permiso["adm_permiso [code]"]
  code_evento["adm_rbac_evento: prerrequisito previo [code]"] --> code_perfil
  code_evento --> code_permiso
  code_evento --> code_actor["remit_dest_interno [code]"]
```

```mermaid
flowchart LR
  concept_pagina["Página consultada [concept]"] --> concept_seleccion["Casillas seleccionadas: sin cambio [concept]"]
  concept_seleccion -->|Acción de lote| concept_pendiente["Cambios pendientes: sin aplicar [concept]"]
  concept_pendiente -->|Deshacer| concept_pagina
  concept_pendiente -->|Revisar| concept_revision["Plan e impacto [concept]"]
  concept_pendiente -->|Cambiar perfil y aceptar descarte| concept_nuevo["Nuevo contexto [concept]"]
```

```mermaid
flowchart TD
  external_operador["Operador local [external]"] --> code_consultar["consultarPagina() [code]"]
  code_consultar --> code_lote["prepararLote() [code]"]
  code_lote --> code_preparar["preparar() [code]"]
  code_preparar --> code_exportar["Exportar-PaqueteRbac(Estado, Sesion, Solicitud) [code]"]
  code_exportar --> external_dba["DBA: ejecución revisada externa [external]"]
```

```mermaid
sequenceDiagram
  participant code_ui as consultarPagina() [code]
  participant code_catalogo as Consultar-CatalogoPermisosPerfil(Estado, Solicitud) [code]
  participant code_lector as Leer-FilasCatalogo(Conexion, Sentencia, Parametros, Transaccion) [code]
  participant external_mysql as MySQL SELECT [external]
  code_ui->>code_catalogo: POST /local/perfiles/catalogo; sesión/CSRF y filtros
  code_catalogo->>code_lector: Perfil/conteos/módulos/total/página en RepeatableRead
  code_lector->>external_mysql: SELECT parametrizados con LIMIT/OFFSET
  external_mysql-->>code_lector: Filas acotadas o causa de proveedor
  code_lector-->>code_catalogo: Página o fallo preservado
  code_catalogo-->>code_ui: HTTP200 o error seguro correlacionado
  Note over code_catalogo,code_ui: Auditoría informativa se consulta sin eventos; el plan la revalida
```

Integridad y orden de escritura siguen el incremento previo: perfil (si nuevo) → relaciones seleccionadas → evento por cambio real, todos en DML externo transaccional. Esta extensión no escribe tablas. Los filtros no conceden permisos ni heredan autorización del menú padre. La revisión de causas/consumidores es manual con pruebas de HTTP real, no una certificación por encontrar diagramas.
