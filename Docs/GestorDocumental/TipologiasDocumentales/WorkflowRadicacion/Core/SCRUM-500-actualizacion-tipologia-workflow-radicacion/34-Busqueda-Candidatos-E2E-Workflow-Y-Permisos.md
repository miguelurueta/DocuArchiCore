# Candidatos reales para continuar las E2E — SCRUM-500

Estado vigente: 49/52 tareas completas. La matriz E2E real acordada queda trazada por variante en [38](38-Cobertura-E2E-Real-Acordada.md). El [caso Workflow entre series/subseries](37-Caso-Real-Workflow-Cambio-Serie-15398.md) cambió CONTABIL/15398 de 200 a 44 y de clasificación 13/18 a 5/9, con HTTP 200 y preservación de los otros siete documentos SQL/XML; el [negativo RA de Carolina](36-Preparacion-E2E-Radicacion-Sin-Permiso-Carolina.md) respondió 403 con WF presente y RA ausente. Hosts detenidos. Restan integración de commits finales, publicación y entrega (7.13, 8.10, 8.11); revisión arquitectónica global pendiente. Las anotaciones históricas siguientes no sustituyen este estado ni acreditan variantes reales no ejecutadas.


Actualización posterior: REAL-RA-03-PERMISO ejecutado y verificado: login real de Carolina, WF presente/RA ausente, un PATCH de Radicación sobre CONTABIL/16281 con Factura 44; HTTP 403 TIPDOC-UPD-ACCESS-DENIED en 96 ms y RequestId 0HNQAFA7C8BA1:00000001. Lecturas posterior e independiente conservan los campos comparados, perfiles y auditorías 12709/57366 sin nuevas altas. Host detenido; evidencias 311/312/315..317 y documento 36. El primer host falló por EventLog antes del JWT y no envió PATCH. Sin nuevos cambios de permisos, C# productivo o almacenamiento; no se cierra la matriz por este caso. [Informe 36](36-Preparacion-E2E-Radicacion-Sin-Permiso-Carolina.md). Las anotaciones siguientes conservan su estado anterior.


Actualización vigente de Carolina: tras «aplica por mi el sql», el agente activó únicamente WF 139 / perfil 110 de 0 a 1; RA 30 permanece en cero. Una fila afectada y siete comprobaciones independientes PASS en 304..306; documento 35 actualizado. Nuevo JWT y E2E todavía pendientes; tarea 931 sigue asignada a Melbaa. Progreso 47/52. [Detalle y evidencia](35-Actualizacion-Manual-Permiso-Carolina-Cruz.md). Las búsquedas y preparaciones siguientes conservan su estado histórico.

Por solicitud «busca por mí», se consultaron las bases mediante SELECT y se leyeron los índices XML existentes. No se inició host, realizó login nuevo, envió PATCH ni modificó configuración, perfiles, documentos o almacenamiento. La [evidencia 297](Evidencias/297-resultado-busqueda-candidatos-e2e.json) consolida los resultados y hashes de 290..296. El avance sigue en 47/52: encontrar candidatos no completa las tareas E2E.

Continúa el cierre de [33](33-Cierre-Permisos-Inicio-Sesion.md) y la matriz [14](14-E2E-Real-Supervisado.md), y aplica el [contrato HTTP 06](06-Contrato-HTTP.md). La exploración anterior 284 solo examinó el radicado 2600496700167; su falta de reglas de otra clasificación no se extiende a los demás trámites.

## Cambio entre series y subseries encontrado

Se revisaron las seis tareas activas relacionadas con Workflow 63. La tarea 931 contiene el trámite 298 «FACTURA CONTRATACION SERVICIO», que admite reglas tanto de serie/subserie 5/9 como de 13/18. Las otras tareas revisadas no ofrecen una alternativa con mejor acreditación: dos tienen nombre de trámite ambiguo y otras presentan estado de módulo/actividad que requiere revisión. No se alteró ninguna tarea para preparar un caso.

| Dato | Candidato principal |
|---|---|
| Cuenta existente | `melbaa`, Gestión 32 / Workflow 63 |
| Radicado | `2500466700033` |
| Tarea / ruta / actividad | 931 / 9 / 92, CONTABILIDADCCV |
| Gabinete / documento | CONTABIL / 15398 |
| Inventario | 21182, existente y vinculado al documento |
| Tipología anterior | Informe Del Contratista, 200 |
| Clasificación anterior por IDs | Área 49 / serie 13 / subserie 18 |
| Selección propuesta | Factura, 44; regla del trámite 266 |
| Clasificación de la selección | Área 49 / serie 5 / subserie 9 |
| Expediente | 526, abierto (1), electrónico (2) |
| Índice SQL / nodo XML | Índice 3456 / nodo identificado por inventario 21182 |

Las lecturas 293/295 comprueban un único estado activo de la tarea, una fila de datos adicionales y un único perfil WF de 63 con el flag nuevo en 1. El propietario directo y el propietario del flujo son ambos 63; la ruta/grupo están activos y el estado del módulo permite el caso. El vínculo Gestión 32 → Workflow 63 coincide. Esto acredita un candidato a partir de datos persistidos, no reemplaza la revalidación transaccional del endpoint ni comprueba un JWT nuevo.

La evidencia 296 comprueba flags de firma en cero en documento/inventario, cero registros de certificado asociados y cero versiones para 15398. El expediente está abierto; el índice SQL mantiene «Informe Del Contratista». Su XML existe, tiene ocho DocumentoIndizado y exactamente un nodo 21182 con esa misma tipología. Se conservaron hashes del archivo y de toda su estructura excluyendo únicamente la tipología del nodo candidato; no se copió contenido documental ni rutas físicas a la evidencia.

La selección Factura tiene una regla única comprobada (266), con UNICO=0, catálogo/área/serie/subserie existentes y referencia de subserie igual a la tipología 44. La presencia de otra Factura en el radicado no supone por sí sola una restricción de unicidad. Las tablas enumeradas en las consultas de motores 291/295 para el contexto WF y las representaciones DA figuran en InnoDB; no se atribuye esa comprobación a tablas fuera de dichas listas. Estos controles de lectura no equivalen a haber ejecutado el caso completo.

Hay una inconsistencia previa que debe preservarse como valor anterior en la auditoría: en 15398 y 15399, los IDs de serie/subserie son 13/18, pero los textos del gabinete dicen «COMPROBANTES / Comprobantes De Egresos». El catálogo de 13/18 dice «CONTRATOS / Contratos De Prestacion De Servicio». No se corrigió el registro durante la búsqueda. La comparación de cambio entre clasificaciones se basa en IDs acreditados; la E2E deberá comprobar que el resultado adopta los valores de la regla seleccionada y que la auditoría registra los anteriores reales.

El documento 15399, inventario 21183 e índice 3457, es otra opción: Planilla De Seguridad Social 199, clasificación 49/13/18 y el mismo expediente. También pasa las comprobaciones de lectura de firma, versiones y nodo XML. No se propone cambiar ambos documentos a la vez. Se descartaron del positivo 15396, 15397 y 15400: tienen flag de firma 1 y registros de certificado asociados.

## Operación concreta para una ejecución supervisada posterior

Esta petición está preparada para revisión; no fue enviada:

```http
PATCH /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/15398
Content-Type: application/json
```

```json
{
  "Contexto": "WORKFLOW",
  "NombreGabinete": "CONTABIL",
  "IdTareaWf": 931,
  "IdRutaWf": 9,
  "Radicado": "2500466700033",
  "IdTipologiaDocumental": 44
}
```

Antes de ejecutarla se debe revalidar el candidato y hacer login real con la cuenta acordada. Durante la supervisión se enviará un único PATCH, se registrará HTTP/RequestId y se comprobarán por lectura independiente gabinete, inventario, índice, XML y auditorías. El resultado esperado es Factura 44 con clasificación 49/5/9, conservando los otros siete documentos XML y todos los campos ajenos. No se agregará ningún documento. Esta preparación no autoriza por sí sola la ejecución ni una restauración automática posterior.

## Búsqueda de cuenta con WF habilitado y RA deshabilitado

Se cruzaron 70 relaciones de cuentas Gestión→Workflow, 91 filas de perfiles RA y los perfiles WF con UTIL_WF_UPDATE_TIPOLOGIA=1. En el alias WF inspeccionado solo cumple este último flag Workflow 63, vinculado a Gestión 32 y al radicador 27.

El radicador 27 tiene **dos filas** de perfil RA con valores distintos de UTIL_RA_UPDATE_TIPOLOGIA: una en 1 y otra en 0. El lector existente de inicio de sesión filtra por ese ID y usa Limit=1; la presencia de la fila en cero no demuestra ausencia de la capacidad. Las sesiones reales anteriores de esta cuenta ya recibieron el permiso RA. No se trata como candidato inequívoco para el negativo, ni se modifica el lector o los perfiles durante esta búsqueda.

También se inspeccionó el alias WFR. El intento inicial de consultar el flag falló (292); la revisión del esquema 294 confirma que permisos_usuario_workflow no contiene UTIL_WF_UPDATE_TIPOLOGIA. Este alias no aporta evidencia de otra cuenta apta. No se ejecuta DDL para habilitarla ni se extiende el alcance del ticket a esa conexión.

**Resultado:** dos candidatos documentales localizados; ninguna cuenta inequívoca con WF habilitado y RA deshabilitado entre los datos y aliases examinados. No se afirma que tal cuenta no exista fuera de ese alcance. No se cambiaron permisos para fabricar el negativo ni se completaron 6.14/6.15 por estos hallazgos.
