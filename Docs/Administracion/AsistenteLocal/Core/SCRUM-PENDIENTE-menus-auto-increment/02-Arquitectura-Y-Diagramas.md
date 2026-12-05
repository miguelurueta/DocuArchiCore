# Arquitectura, casos y diagramas

Alcance normal PS/HTML/JS del inventario; contexto Diagnostico.ps1 y SQL base existente. Cuatro vistas canónicas manuales más secuencias de endpoints afectados. code resuelve símbolos reales; external son navegador/MySQL/DBA fuera de la función documentada; concept representa estado/contrato, no clases. No certificación Roslyn.

| Caso | Actor/precondiciones | Principal | Alternativas/errores | Resultado |
|---|---|---|---|---|
| UC-01 Preparar | Operador con sesión, catálogo válido, destino compatible y responsable existente | Consultar esquema/snapshot; modelar sin IDs manuales; ordenar padre/hijo | Falta AUTO_INCREMENT/UNIQUE: 503; identidad/datos incompatibles: 409; reserva manual: 400 | Plan aplicable con ID nuevo aún nulo |
| UC-02 Exportar | Operador con plan vigente y confirmaciones requeridas | Releer snapshot, generar registros por código y paquete atómico | Sesión/CSRF, confirmaciones, vigencia o concurrencia impiden exportar | Cuatro archivos; no DML sobre DB por el servidor |
| UC-03 Ensayar/aplicar | DBA en fixture o destino aprobado, paquete revisado | Guards; insertar sin PK, resolver padre/permisos por código; ROLLBACK o copia aprobada COMMIT | Guard 0 no aplica; error SQL exige abortar/ROLLBACK | IDs propios del destino; replay equivalente conserva filas/auditoría |
| UC-04 Verificar | Operador con plan y estado posterior | Buscar por códigos y resolver FK reales | Datos ausentes/ambiguos o diferentes | Pendiente/coincidente/divergente; no certifica login/React/API |

## Flujo general

```mermaid
flowchart TD
  external_operador["Operador prepara sin IDs [external]"] --> code_plan["Crear-PlanDespliegueRbac o Crear-PlanRbac [code]"]
  code_plan --> code_snapshot["Obtener-SnapshotRbac [code]"]
  code_snapshot --> code_esquema["Leer-EsquemaRbac: AUTO_INCREMENT y UNIQUE [code]"]
  code_plan --> code_modelo["Crear-ModeloDespliegueRbac / Crear-ModeloPlanRbac [code]"]
  code_modelo --> code_orden["Ordenar-NodosDespliegueRbac [code]"]
  code_orden --> concept_plan["Plan aplicable, IDs nuevos pendientes de MySQL [concept]"]
  concept_plan --> code_export["Exportar-PaqueteRbac [code]"]
  code_export --> external_dba["DBA revisa cuatro archivos [external]"]
  external_dba --> external_mysql["MySQL genera IDs y resuelve relaciones por ValueNode [external]"]
```

## Secuencia de preparación: POST /local/despliegues/planes y /local/planes

```mermaid
sequenceDiagram
  actor external_operador as Operador [external]
  participant code_http as Resolver-PeticionAsistente [code]
  participant code_plan as Crear-PlanDespliegueRbac [code]
  participant code_snapshot as Obtener-SnapshotRbac [code]
  participant code_modelo as Crear-ModeloDespliegueRbac [code]
  external_operador->>code_http: POST plan sin reservas; cookie/Origin/CSRF
  code_http->>code_plan: Crear-PlanDespliegueRbac($Estado, $Sesion, $Solicitud)
  code_plan->>code_snapshot: Obtener-SnapshotRbac($Estado, $conexionId, $ids)
  Note over code_snapshot: Incluye Leer-EsquemaRbac($Conexion, $Base, $Transaccion)
  code_snapshot-->>code_plan: esquema y snapshot validados
  code_plan->>code_modelo: Crear-ModeloDespliegueRbac($Solicitud, $Plantilla, $Snapshot)
  code_modelo-->>code_plan: modelo ordenado sin ID impuesto
  code_plan-->>external_operador: 201; mismo envelope; aplicable true
```

El recorrido previo /local/planes usa Crear-PlanRbac($Estado,$Sesion,$Solicitud) → Crear-ModeloPlanRbac($Solicitud,$Snapshot), con igual lectura de esquema, referencias y orden. POST /local/consultas también llega a Obtener-SnapshotRbac mediante Consultar-CatalogoRbac($Estado,$Solicitud); falla con 503 seguro si la identidad del menú es incompatible.

## Componentes y datos

```mermaid
flowchart LR
  code_ui["asistente.html / plantillas.js: sin reservas [code]"] --> code_servidor["ServidorLocal.ps1: rutas existentes [code]"]
  code_servidor --> code_modelos["PlanRbac.ps1 / DesplieguesRbac.ps1 [code]"]
  code_modelos --> code_consultas["ConsultasRbac.ps1: esquema [code]"]
  code_modelos --> code_nodo["Crear-NodoMenuPropuesto [code]"]
  code_servidor --> code_paquete["PaquetesSql.ps1: registros/guards/referencias [code]"]
  code_paquete --> code_informe["Crear-InformeHtmlRbac [code]"]
  concept_codigo["ValueNode único: identidad lógica [concept]"] --> concept_id["IdMenuPrincipal AUTO_INCREMENT: identidad física del destino [concept]"]
  concept_codigo --> concept_fk["IdPadre y adm_menu_permiso se resuelven por código [concept]"]
```

## Estados

```mermaid
flowchart LR
  concept_edicion["Definición y destino [concept]"] --> concept_revisable["Plan revisable, ID nuevo null permitido [concept]"]
  concept_revisable --> concept_confirmado["Confirmaciones completas [concept]"]
  concept_confirmado --> concept_archivos["Paquete generado [concept]"]
  concept_archivos --> concept_ensayo["Ensayo con ROLLBACK, posibles huecos de ID [concept]"]
  concept_ensayo --> concept_archivos
  concept_archivos --> concept_aplicado["Copia revisada con COMMIT [concept]"]
  concept_aplicado --> code_verificar["Comparar-PlanAplicadoRbac [code]"]
```

## Exportación y verificación: POST /local/paquetes y /local/verificaciones

```mermaid
sequenceDiagram
  actor external_dba as Operador / DBA [external]
  participant code_exportar as Exportar-PaqueteRbac [code]
  participant code_registros as Obtener-RegistrosPlan [code]
  participant code_sql as Crear-SqlEnsayoRbac [code]
  participant external_mysql as MySQL [external]
  participant code_verificar as Comparar-PlanAplicadoRbac [code]
  external_dba->>code_exportar: Exportar-PaqueteRbac($Estado, $Sesion, $Solicitud)
  Note over code_exportar: Sesión, confirmaciones, fingerprint y relectura snapshot
  code_exportar->>code_sql: Crear-SqlEnsayoRbac($Plan)
  code_sql->>code_registros: Obtener-RegistrosPlan($Plan)
  code_registros-->>code_sql: INSERT sin PK, FK por referencias
  code_exportar-->>external_dba: cuatro archivos privados
  external_dba->>external_mysql: Ejecutar copia revisada completa
  Note over external_mysql: Guards esquema/snapshot; padre antes de hijo; ID generado
  external_dba->>code_verificar: Comparar-PlanAplicadoRbac($Estado, $Sesion, $Solicitud)
  code_verificar-->>external_dba: estado comparado por códigos y FK reales
```
