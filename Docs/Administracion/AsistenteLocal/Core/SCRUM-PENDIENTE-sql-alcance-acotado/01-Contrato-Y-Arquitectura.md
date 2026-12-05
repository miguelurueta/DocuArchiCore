# Contrato, alcance y arquitectura

## Contratos revisados

POST /local/paquetes mantiene body planId/revision/fingerprint/confirmaciones y respuesta 201 con los cuatro archivos. Conserva sesión, Host/Origin/CSRF, TTL, confirmaciones e integridad de archivos. Relee el snapshot mediante el mecanismo existente, pero compara Obtener-SnapshotAlcancePlanRbac(plan, snapshot) inicial/actual: cambios ajenos pasan; dependencias cambiadas conservan 409 ADMIN_ASSISTANT_CONFLICT, etapa exportacion/operación revalidar-snapshot.

POST /local/verificaciones conserva body/respuesta y pendiente/coincidente/divergente. Cuando faltan registros esperados, actividad ajena al alcance ya no convierte un estado pendiente en divergente. Comparación de filas aplicadas sigue por claves/referencias y valores reales. POST /local/planes y /local/despliegues/planes conservan payload y fingerprint existentes; no cambian sus respuestas. La huella pública del plan sigue identificando su preparación original, aunque no se exija que toda fila ajena permanezca intacta al exportar.

Consumidores inspeccionados: plantillas.js y asistente.html llaman solicitar con el mismo envelope. ServidorLocal.ps1 conserva serialización, estados y diagnóstico. ERR-01..08 aplican a la modificación explícita de qué provoca un 409 en API existente. Diagnostico.ps1 se reutiliza sin mensajes de excepción crudos; causa desconocida no inventa detalle técnico, errores y logs correlacionan requestId y se prueban en Production. Las ocho entradas con comandos/hashes están en architecture-review.json; no se acredita por OpenSpec/compilación.

## Dependencias

1. Menús de la operación y reordenados, ancestros por IdPadre y posibles ocupantes de las rutas solicitadas.
2. Permisos declarados y permisos referidos por relaciones completas de esos menús/perfiles.
3. Perfiles declarados y todas sus relaciones permiso/perfil: un vínculo extra es relevante.
4. Responsable y destinatario solicitado, con sus filas de identidad; no otros logins.
5. Asignación concreta solicitada. Para perfiles que reciben permisos nuevos, membresías activas como conjuntos de IDs: añadir/quitar/intercambiar un miembro es relevante, aunque el total no cambie.
6. Esquema de tablas involucradas y metadatos base/versión; no contador AUTO_INCREMENT ni conteos de catálogos completos.

El SQL acepta estado previo o posterior equivalente para filas actualizadas, e inserciones ausentes/equivalentes para replay. Conteos de relaciones son **por dueño**, admitiendo solo las inserciones previstas presentes: no son conteos globales. Las membresías usan conjuntos exactos de IDs, permitiendo la asignación/reactivación solicitada, y no agregados susceptibles de colisión. Las rutas se comprueban contra otros códigos. Se mantiene ventana DBA controlada; los guards no son una promesa de exclusión de toda escritura concurrente.

## Casos

| Caso | Actor/precondiciones | Principal | Alternativa/error | Resultado |
|---|---|---|---|---|
| UC-01 Exportar | Operador, plan vigente/confirmado | Releer y proyectar dependencias, comparar y crear paquete | Dependencia cambiada: 409; actividad ajena: continúa | Cuatro archivos privados, ningún DML runtime |
| UC-02 Ensayar | DBA, paquete revisado y ventana controlada | Validar esquema/filas/conjuntos; aplicar y revertir | Guard 0 no aplica; error requiere abortar | Ensayo ROLLBACK, IDs pueden tener huecos |
| UC-03 Aplicar/repetir | DBA con copia revisada COMMIT | Resolver por código e insertar solo ausentes | Fila divergente/ruta/vínculo/miembro extra: rechazo | Sin duplicados ni auditoría reemplazada |
| UC-04 Verificar | Operador, plan guardado | Resolver filas y FK actuales | Ausente con solo cambios ajenos: pendiente; propia divergente: divergente | No acredita login/React/API de negocio |

## Flujo

```mermaid
flowchart TD
 code_exportar["Exportar-PaqueteRbac [code]"] --> code_releer["Releer-SnapshotPlan [code]"]
 code_releer --> code_alcance["Obtener-SnapshotAlcancePlanRbac [code]"]
 code_alcance --> concept_igual{"¿Dependencias equivalentes? [concept]"}
 concept_igual -->|Sí| code_sql["Crear-SqlEnsayoRbac [code]"]
 concept_igual -->|No| concept_conflicto["409 controlado [concept]"]
 code_sql --> external_dba["DBA revisa paquete y ejecuta copia [external]"]
```

## Secuencia de exportación

```mermaid
sequenceDiagram
 actor external_operador as Operador [external]
 participant code_http as Resolver-PeticionAsistente [code]
 participant code_exportar as Exportar-PaqueteRbac [code]
 participant code_alcance as Obtener-SnapshotAlcancePlanRbac [code]
 participant code_guardas as Crear-CondicionesSnapshotSql [code]
 external_operador->>code_http: POST /local/paquetes existente
 code_http->>code_exportar: Exportar-PaqueteRbac($Estado, $Sesion, $Solicitud)
 code_exportar->>code_alcance: Obtener-SnapshotAlcancePlanRbac($Plan, $Snapshot)
 Note over code_alcance: Se proyectan snapshot inicial y actual, sin datos ajenos
 code_exportar->>code_guardas: Crear-CondicionesSnapshotSql($Plan, [object[]]$Registros)
 code_guardas-->>code_exportar: Condiciones del alcance, esquema y conjuntos
 code_exportar-->>external_operador: 201 paquete o error compatible
```

## Componentes

```mermaid
flowchart LR
 code_paquetes["PaquetesSql.ps1 [code]"] --> code_alcance["AlcancePlanRbac.ps1 [code]"]
 code_alcance --> code_proyeccion["Obtener-SnapshotAlcancePlanRbac [code]"]
 code_alcance --> code_esquema["Crear-CondicionesEsquemaAcotadoSqlRbac [code]"]
 code_alcance --> code_relaciones["Crear-CondicionesRelacionesSqlRbac [code]"]
 code_paquetes --> code_literal["Convertir-ValorSqlRbac [code]"]
 code_paquetes --> code_verificar["Comparar-PlanAplicadoRbac [code]"]
```

## Estados y clasificación

```mermaid
flowchart LR
 concept_plan["Plan preparado [concept]"] -->|Cambio ajeno| concept_vigente["Dependencias vigentes [concept]"]
 concept_plan -->|Cambio pertinente| concept_revisar["Conflicto: preparar nuevamente [concept]"]
 concept_vigente --> concept_paquete["Paquete revisable [concept]"]
 concept_paquete -->|ROLLBACK| concept_pendiente["Verificación pendiente [concept]"]
 concept_paquete -->|COMMIT revisado| concept_coincide["Verificación coincidente [concept]"]
 concept_coincide -->|Fila propia alterada| concept_diverge["Verificación divergente [concept]"]
```

Diagrama adicional de /local/verificaciones: Resolver-PeticionAsistente($Estado,$Contexto) → Comparar-PlanAplicadoRbac($Estado,$Sesion,$Solicitud) → Releer-SnapshotPlan($Estado,$Plan); la función compara registros y usa Obtener-SnapshotAlcancePlanRbac($Plan,$Snapshot) para determinar pendiente. No cambia transporte/autorización ni DTOs. Cuatro vistas requeridas se revisan manualmente; code son símbolos reales, external actores fuera de la función y concept estados/contratos, no clases inventadas.
