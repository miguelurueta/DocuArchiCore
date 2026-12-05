# Casos y vistas de la extensión

## Casos de uso

| Caso | Actor/precondiciones | Flujo principal/resultado | Alternativas y errores |
|---|---|---|---|
| UC-01 Crear perfil | Operador local con sesión, conexión/esquema base y responsable del destino | Crear, consultar catálogo, completar datos y permisos opcionales, revisar, generar paquete; no menús/usuarios/catálogo nuevo | Cero permisos válido; código equivalente se conserva, distinto/inactivo bloquea; sin auditoría permite solo perfil vacío |
| UC-02 Mantener permisos | Perfil existente activo y permisos ADM no reservados | Consultar estados y seleccionar agregar/quitar/reactivar; confirmar impacto | Expectativa distinta409; reactivación explícita; inactivo/reservado rechazado; ningún retiro automático |
| UC-03 Revisar alcance | Miembros compartidos y vías alternativas del snapshot | Contar miembros, mostrar muestra200 y conservación por otros perfiles | No afirmar que todos pierden el permiso ni invalidación inmediata de JWT |
| UC-04 Ejecutar fuera del asistente | DBA autorizado, auditoría compatible provisionada, pareja revisada | 00→02 misma conexión; ensayo ROLLBACK; aplicar copia COMMIT repitiendo ambos; evento y relación atómicos | Fallo de auditoría revierte; paquete repetido equivalente no duplica; paquete ajeno/stale no aplica; sin DDL en transacción |
| UC-05 Verificar | Paquete generado y destino consultable | Lectura posterior por claves, comparar filas/estados/eventos | Pendiente/divergente sin reparar ni certificar login/React/API |

No hay autorización JWT de producto añadida. Operador local y DBA son actores distintos de la aplicación autenticada. Las políticas BE-04 productivas son otro alcance.

## Vistas requeridas y secuencias

Se requieren cuatro vistas de estructura, integridad, estados y flujo de casos, más una secuencia por cada ruta nueva. code_* refiere a archivos/funciones/tablas inventariados; external_* a actor/proveedor fuera del incremento; concept_* a estados o conceptos explícitos. No se inventan clases C# ni se certifica Roslyn para JS/PS.

```mermaid
flowchart LR
  code_ui["perfiles.js [code]"] --> code_http["ServidorLocal.ps1 [code]"]
  code_http --> code_modelo["Crear-PlanPerfilIndependiente(Estado, Sesion, Solicitud, RequestId) [code]"]
  code_modelo --> code_scope["Obtener-SnapshotAlcancePerfilesRbac(Plan, Snapshot) [code]"]
  code_http --> code_sql["Exportar-PaqueteRbac(Estado, Sesion, Solicitud) [code]"]
  code_sql --> code_informe["Crear-InformeHtmlRbac(Plan) [code]"]
```

```mermaid
flowchart LR
  code_relacion["adm_perfil_permiso [code]"] --> code_perfil["adm_perfil [code]"]
  code_relacion --> code_permiso["adm_permiso [code]"]
  code_evento["adm_rbac_evento propuesto [code]"] --> code_perfil
  code_evento --> code_permiso
  code_evento --> code_actor["remit_dest_interno [code]"]
  code_miembros["adm_usuario_perfil [code]"] --> code_perfil
```

```mermaid
flowchart LR
  concept_ausente["Relación ausente [concept]"] -->|Agregar explícito| concept_activa["Relación activa [concept]"]
  concept_activa -->|Quitar explícito| concept_inactiva["Relación inactiva [concept]"]
  concept_inactiva -->|Reactivar explícito| concept_activa
  concept_activa -->|Conservar| concept_activa
  concept_inactiva -->|Conservar| concept_inactiva
```

```mermaid
flowchart TD
  external_operador["Operador local [external]"] --> concept_consulta["Consultar perfil/estado [concept]"]
  concept_consulta --> concept_seleccion["Elegir cambios [concept]"]
  concept_seleccion --> concept_revision["Revisar impacto/confirmar [concept]"]
  concept_revision --> code_paquete["Exportar-PaqueteRbac(Estado, Sesion, Solicitud) [code]"]
  code_paquete --> external_dba["DBA: aplicar SQL revisado [external]"]
  external_dba --> code_comprobar["Comparar-PlanAplicadoRbac(Estado, Sesion, Solicitud) [code]"]
```

### Consulta de perfil — POST /local/perfiles/consultas

```mermaid
sequenceDiagram
  actor external_operador as Operador local [external]
  participant code_ui as perfiles.js [code]
  participant code_consulta as Consultar-PerfilesRbac(Estado, Solicitud) [code]
  participant code_snapshot as Obtener-SnapshotPerfilesRbac(Estado, ConexionId, OperadorId, Claves) [code]
  participant external_mysql as MySQL SELECT [external]
  external_operador->>code_ui: Elegir destino/perfil y consultar
  code_ui->>code_consulta: POST con sesión y CSRF
  code_consulta->>code_snapshot: Lectura base y metadatos de auditoría
  code_snapshot->>external_mysql: SELECT controlados
  external_mysql-->>code_snapshot: Filas/esquema o fallo de proveedor
  code_snapshot-->>code_consulta: Snapshot o causa controlada
  code_consulta-->>code_ui: HTTP200 paginado o error seguro correlacionado
```

### Plan de perfil — POST /local/perfiles/planes

```mermaid
sequenceDiagram
  participant code_ui as perfiles.js [code]
  participant code_plan as Crear-PlanPerfilIndependiente(Estado, Sesion, Solicitud, RequestId) [code]
  participant code_modelo as Crear-ModeloPerfilIndependiente(Solicitud, Snapshot, PlanId) [code]
  participant code_scope as Obtener-SnapshotAlcancePerfilesRbac(Plan, Snapshot) [code]
  code_ui->>code_plan: POST de acciones y estados esperados
  code_plan->>code_modelo: Snapshot real y correlación HTTP
  code_modelo-->>code_plan: Pares/eventos/impacto o rechazo
  code_plan->>code_scope: Acotar dependencias relevantes
  code_scope-->>code_plan: Datos para fingerprint
  code_plan-->>code_ui: HTTP201 plan privado; sin DML
  Note over code_plan,code_ui: Auditoría ausente: plan no aplicable, exportación bloqueada
```

La secuencia representa ramas controladas, no llamadas a servicios de producto. El SELECT de base y metadatos de auditoría utiliza conexiones de lectura breves; la revalidación protege el estado observado antes de exportar. La ejecución de archivos por otro proceso requiere disciplina DBA y ventana sin cambios concurrentes; no se representa un lock distribuido inexistente.
