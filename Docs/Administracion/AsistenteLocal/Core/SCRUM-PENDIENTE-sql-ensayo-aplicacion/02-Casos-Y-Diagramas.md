# Casos y diagramas

| Caso | Actor / precondiciones | Principal / resultado | Alternativas / errores |
|---|---|---|---|
| UC-MOD-01 Generar | Operador con plan vigente y confirmaciones | Exportar seis archivos, hashes y manifiesto3; ambas alternativas del mismo DML | Snapshot distinto409; fallo de generación/limpieza conserva causas, sin paquete parcial |
| UC-MOD-02 Ensayar | DBA,00 válido del mismo paquete, conexión dedicada |00→02-ensayo, revisar resultados, ROLLBACK sin filas/eventos persistidos | Sin00/otro plan no habilita DML; no continuar si0/error |
| UC-MOD-03 Guardar | DBA y revisión del cambio, nuevo00 válido |00→02-aplicacion; COMMIT persiste filas/eventos;03 desde otra conexión | Después del ensayo repetir00; replay equivalente no duplica; cliente debe abortar al primer error |
| UC-MOD-04 Descargar | Sesión propietaria y descriptor/hash íntegros | Elegir archivo en cualquiera de las tres áreas; GET autorizado y attachment |401/403/404/405/409/500 seguros y RequestId/log correlacionados; paquete legado no se modifica |

Se requieren cuatro vistas canónicas más secuencia por las dos operaciones HTTP afectadas. code_* son funciones/archivos/tablas reales; external_* son operador/DBA/cliente fuera del módulo; concept_* estados o contratos, no clases inventadas. Revisión manual sin Roslyn.

```mermaid
flowchart LR
  code_exportar["Exportar-PaqueteRbac(Estado, Sesion, Solicitud) [code]"] --> code_ensayo["Crear-SqlEnsayoRbac(Plan) [code]"]
  code_exportar --> code_aplicacion["Crear-SqlAplicacionRbac(Plan) [code]"]
  code_ensayo --> code_comun["Crear-SqlOperacionRbac(Plan, Modo) [code]"]
  code_aplicacion --> code_comun
  code_exportar --> code_informe["Crear-InformeHtmlRbac(Plan) [code]"]
```

```mermaid
flowchart LR
  code_relacion["adm_perfil_permiso [code]"] --> code_perfil["adm_perfil [code]"]
  code_relacion --> code_permiso["adm_permiso [code]"]
  code_evento["adm_rbac_evento: dependencia previa [code]"] --> code_perfil
  code_evento --> code_permiso
  concept_transaccion["Relación y evento: misma transacción externa [concept]"]
```

```mermaid
flowchart LR
  concept_pre["00 validado, transacción abierta [concept]"] -->|02-ensayo| concept_rollback["ROLLBACK: sin persistencia, marca limpia [concept]"]
  concept_pre -->|02-aplicacion| concept_commit["COMMIT: cambios guardados, marca limpia [concept]"]
  concept_rollback -->|Repetir00| concept_pre
  concept_commit --> concept_verificar["03 y lectura posterior [concept]"]
```

```mermaid
flowchart TD
  external_operador["Operador local [external]"] --> code_exportar["Exportar-PaqueteRbac(Estado, Sesion, Solicitud) [code]"]
  code_exportar --> concept_eleccion["Elegir ensayo o aplicación [concept]"]
  concept_eleccion --> external_dba["DBA:00 y una alternativa, misma conexión [external]"]
  external_dba --> concept_resultado["Ensayo revierte o aplicación guarda [concept]"]
  concept_resultado --> code_verificar["Comparar-PlanAplicadoRbac(Estado, Sesion, Solicitud) [code]"]
```

```mermaid
sequenceDiagram
  participant external_ui as HTML del operador [external]
  participant code_http as Resolver-PeticionAsistente(Estado, Contexto) [code]
  participant code_exportar as Exportar-PaqueteRbac(Estado, Sesion, Solicitud) [code]
  participant code_comun as Crear-SqlOperacionRbac(Plan, Modo) [code]
  external_ui->>code_http: POST /local/paquetes; sesión/CSRF/plan y confirmaciones
  code_http->>code_exportar: Estado, Sesion, Solicitud
  code_exportar->>code_comun: Plan, ensayo
  code_comun-->>code_exportar: DML y ROLLBACK
  code_exportar->>code_comun: Plan, aplicacion
  code_comun-->>code_exportar: Mismo DML y COMMIT
  code_exportar-->>code_http: Paquete publicado con6 descriptores, o causa preservada
  code_http-->>external_ui: HTTP201 o error seguro correlacionado
```

```mermaid
sequenceDiagram
  participant external_ui as HTML del operador [external]
  participant code_http as Resolver-PeticionAsistente(Estado, Contexto) [code]
  participant external_fs as Almacenamiento privado local [external]
  external_ui->>code_http: GET /local/paquetes/id/archivos/aplicacion; cookie
  Note over code_http: Comprobar propietario y descriptor listado
  code_http->>external_fs: Leer archivo privado y verificar SHA256
  external_fs-->>code_http: Bytes o causa IO
  code_http-->>external_ui: Attachment02-aplicacion.sql o error seguro
```

Las llamadas del exportador al generador común pasan por wrappers inventariados; se omiten esos pasos intermedios en la secuencia por legibilidad. No hay API de escritura SQL. El orden DML previo de permisos/perfiles/nodos/relaciones/eventos se conserva, según el recorrido; no hay DDL nuevo.
