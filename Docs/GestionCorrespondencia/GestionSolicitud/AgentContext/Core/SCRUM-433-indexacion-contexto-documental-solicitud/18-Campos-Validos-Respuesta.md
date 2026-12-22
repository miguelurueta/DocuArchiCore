# Campos válidos de respuesta — tarea9.14

Regla aplicada por instrucción del usuario: ra_respuesta_radicado aporta únicamente **ID_RESPUESTA_RADICADO, RADICADO, ID_REMIT_DEST_INT e ID_AREA**. Sus campos ID_RUTA_WF, ID_TAREA_WF, GABINETE e ID_IMAGEN no se seleccionan ni se usan para resolución, coherencia, revalidación, pertenencia documental o identidad del índice.

## Recorrido implementado

```text
POST contexto-documental -> frontera HTTP y controller existentes
 -> ConsultarContextoSolicitudAsync: validar claims/referencias/limites
 -> si se usa una respuesta: ResolverRespuestaAutorizadaAsync
    -> ConsultarContextosRespuestaAsync: SELECT cuatro columnas
    -> acreditar ID, radicado, permiso funcional, empresa, responsable y area
 -> origen RADICACION/WORKFLOW:
    -> adaptador/resolutor canonico con referencias del request
    -> respuesta opcional solo contrasta radicado y propiedad
 -> origen GESTION_RESPUESTA:
    -> ruta/tarea explicitas completas? Workflow canonico y autorizacion vigente
    -> sin ambas referencias? Radicacion canonica autorizada
    -> par explicito incompleto? SOL_CTX_REFERENCE_CONFLICT
 -> gabinete/relacion acreditados -> listado legacy documentsOnly
 -> ACL documental y revalidacion de ID/radicado/responsable/area/contexto
 -> inventario interno con ruta/tarea de entrada acreditada, nunca de respuesta
 -> indexador existente -> referencias comunes -> persistencia de SCRUM432
```

No se añadieron tablas, columnas ni campos JSON, ni se modificó Dapper. Las propiedades históricas C# del modelo se conservan por compatibilidad binaria y se usan en tests con valores contradictorios para probar su descarte; la consulta productiva no las carga. Sin idRespuestaRadicado, RA/WF no consulta esta tabla. Una respuesta enviada explícitamente sigue exigiendo autorización y coherencia de radicado.

## Entrada real del E2E actualizado

```json
{
  "resolutionSource": "WORKFLOW",
  "radicado": "2600466700160",
  "idRutaWorkflow": 9,
  "idTareaWorkflow": 1142,
  "idRespuestaRadicado": 767
}
```

La tarea1142 y el radicado provienen del contexto Workflow real contrastado en DAT_ADIC_TARCONTABILIDADCCV; no se obtienen de la respuesta767. El resolutor conserva estado, actividad y asignación directa. Resultado real: pending→ready→ready con política deshabilitada; job OCR 135, página1 conservada hasta el índice. Diez HTTP, dos logins normales y tres frames reales aprobados. Originales y filas preexistentes preservados; política restaurada y host detenido.

## Validación

- Focal: 73 aprobadas, incluido contrato HTTP Production, SELECT limitado y revalidación con cuatro campos legacy contradictorios/cambiantes.
- Regresión: 222 aprobadas, 0 fallos y 1 frame live omitido por su guard habitual; ejecutado por separado en tres fases del E2E.
- LEG: 46 miembros revisados con hashes vigentes. Documentación: inventario299 símbolos/17 archivos y vistas actualizadas. El gate integral permanece DOC_PENDING por pendientes del SCRUM; no certifica cierre ni sustituye CI/reconstrucción inmutable.
- La aceptación del índice multipágina quedó completada posteriormente en [19-Resultado-E2E-Multipagina-Hasta-Indice.md](19-Resultado-E2E-Multipagina-Hasta-Indice.md). Este documento conserva su ejecución previa de una página.

[Resultado y alcance](Evidencias/Campos-Validos-Respuesta/resultado.json), [TRX](Evidencias/Campos-Validos-Respuesta/regresion.trx), [fuentes](Evidencias/Campos-Validos-Respuesta/fuentes.json), [E2E real](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-2a7c8c6c9f0b4b7f8b1f05f8b3cfa38f/resultado.json), [HTTP](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-2a7c8c6c9f0b4b7f8b1f05f8b3cfa38f/intercambios-http.json), [tablas antes](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-2a7c8c6c9f0b4b7f8b1f05f8b3cfa38f/tablas-antes.json), [tablas después](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-2a7c8c6c9f0b4b7f8b1f05f8b3cfa38f/tablas-despues.json), [secuencia del POST](Diagramas/43-Secuencia-API-Contexto-Campos-Validos.md).

Los diagramas del 404 histórico y la corrección de dato139→803 se conservan como evidencia anterior. A partir de esta regla ese campo ya no participa en la resolución desde ra_respuesta_radicado. Se conserva el dato modificado por la instrucción explícita anterior; esta tarea no modifica referencias de negocio.
