# Actualización del permiso Workflow de Carolina — SCRUM-500

Actualización posterior: REAL-RA-03-PERMISO ejecutado y verificado: login real de Carolina, WF presente/RA ausente, un PATCH de Radicación sobre CONTABIL/16281 con Factura 44; HTTP 403 TIPDOC-UPD-ACCESS-DENIED en 96 ms y RequestId 0HNQAFA7C8BA1:00000001. Lecturas posterior e independiente conservan los campos comparados, perfiles y auditorías 12709/57366 sin nuevas altas. Host detenido; evidencias 311/312/315..317 y documento 36. El primer host falló por EventLog antes del JWT y no envió PATCH. Sin nuevos cambios de permisos, C# productivo o almacenamiento; no se cierra la matriz por este caso. [Informe 36](36-Preparacion-E2E-Radicacion-Sin-Permiso-Carolina.md). Las anotaciones siguientes conservan su estado anterior.


Estado vigente: **permiso aplicado por el agente y verificado mediante conexiones nuevas**, tras la instrucción explícita posterior del usuario «aplica por mi el sql». Esta instrucción sustituye para esta operación el acuerdo previo de ejecución manual por el usuario. Solo se activó UTIL_WF_UPDATE_TIPOLOGIA del perfil 110 / Workflow 139 de `carolina.cruz`; Radicación 30 conserva el flag en cero. No se hizo login nuevo ni PATCH.

| Comprobación | Antes | Después |
|---|---|---|
| Perfil WF 110 / usuario 139 | UTIL_WF_UPDATE_TIPOLOGIA=0 | **1** |
| Perfil RA del radicador 30 | UTIL_RA_UPDATE_TIPOLOGIA=0 | **0**, fila completa intacta |
| Relación de cuenta | Gestión 136 / WF 139 / RA 30 | Intacta |
| Filas afectadas por el UPDATE | No aplica | **1** |
| Otros campos y filas de perfiles WF | Hash previo | Mismo hash, excluyendo solo el flag modificado en la fila 110 |

La [evidencia 304](Evidencias/304-preflight-aplicacion-autorizada-permiso-carolina.json) fija precondiciones, autorización y hashes antes de escribir; [305](Evidencias/305-aplicacion-permiso-wf-carolina-cruz.json) registra ejecución y confirmación inmediata; [306](Evidencias/306-verificacion-independiente-permiso-carolina-cruz.json) verifica por conexiones nuevas WF=1, RA=0, cardinalidades, relaciones y conservación de los demás campos. Sus siete comprobaciones pasan. Las 61 fuentes productivas y 20 fuentes de almacenamiento conservan sus hashes. No se atribuye un PASS de E2E a la actualización de permisos.

## Preparación histórica

La instrucción anterior «continua actualiza» se concretó inicialmente en un SQL para aplicación manual, conservado sin cambios. La autorización posterior de ejecución por el agente no convierte las lecturas anteriores en perfiles que ya tuvieran el flag activo.

Continúa la [búsqueda de candidatos 34](34-Busqueda-Candidatos-E2E-Workflow-Y-Permisos.md), sin reescribir su evidencia histórica como si el permiso ya hubiera estado habilitado. La [lectura 300](Evidencias/300-verificacion-permisos-carolina-cruz.json) localiza Gestión 136, Workflow 139 y Radicación 30; los dos flags específicos están en cero. La [preparación 301](Evidencias/301-preparacion-sql-permiso-wf-carolina-cruz.json) vuelve a comprobar las relaciones, la fila única de perfil WF con PK 110 y el único perfil RA de 30 en cero.

## Script aplicado

[SQL/01-Habilitar-Tipologia-Workflow-Carolina-Cruz.sql](SQL/01-Habilitar-Tipologia-Workflow-Carolina-Cruz.sql) identifica la conexión WF. Conserva su hash fijado en 302. Se ejecutó su único UPDATE, condicionado a perfil 110 / usuario 139 / flag anterior 0, mediante el cliente MySql.Data existente, con validación previa de identidad y confirmación de una fila afectada. El runner verificó el valor posterior en esa conexión y después mediante conexiones independientes. Solo cambia UTIL_WF_UPDATE_TIPOLOGIA de 0 a 1. No escribe en el perfil RA ni en los documentos.

La tabla de perfiles WF figura como MyISAM en 301. El script utiliza un único UPDATE acotado; no ofrece una reversión mediante transacción ni cambia el motor de la tabla. No debe confundirse esta tabla de perfiles de inicio de sesión con las tablas transaccionales del contexto documental ya verificadas para la API.

El resultado observado es una fila actualizada y una única fila final con perfil 110, usuario 139 y permiso 1. El runner conserva un marcador de intento y no permite repetir automáticamente la escritura; ante un resultado indeterminado exige lecturas antes de cualquier otra decisión. No se reejecutó el UPDATE para verificarlo.

## Relectura y continuación

WF=1, RA=0 y las relaciones de identidad ya se comprobaron en 306. Hace falta cerrar e iniciar sesión para emitir un JWT nuevo: `WorkflowClaimsBuilder.Build` asigna `wf.documentos.cambiar-tipologia` desde el flag WF, y `RadicacionClaimsBuilder.Build` no debe asignar `ra.documentos.cambiar-tipologia` con el flag RA en cero. El token anterior conserva sus claims hasta su expiración; el [documento 33](33-Cierre-Permisos-Inicio-Sesion.md) detalla la prueba de ese comportamiento.

La E2E negativa requiere login real de Carolina, verificación de esos claims y un único caso concreto bajo supervisión del usuario, con respuesta HTTP, correlación y lecturas independientes que acrediten ausencia de mutaciones. El estado es **SQL aplicado y verificado; nuevo JWT y E2E pendientes**. No se fabrica un JWT ni se da por válido el escenario por haber aplicado el permiso solicitado.

La instrucción sobre Carolina no cambia el propietario de la tarea 931: el caso positivo del documento 15398 permanece asignado a Melbaa 63. No se intercambian cuentas ni se reasignan tareas por haber preparado este permiso. Continúan abiertas las tareas 6.14/6.15 y el avance permanece en 47/52. Sin cambios productivos C#, de almacenamiento, contrato HTTP o CI.
