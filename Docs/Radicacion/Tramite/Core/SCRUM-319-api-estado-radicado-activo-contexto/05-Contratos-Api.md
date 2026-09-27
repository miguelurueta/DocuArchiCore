# Contratos API

## GET /api/radicacion/pendientes/estado-activo

- Controller: `RadicacionPendientesController`
- Accion: `EstadoActivo`
- Autenticacion: Bearer JWT
- Claims requeridos: `defaulalias`, `usuarioid`
- Request body: no aplica
- Query params: no aplica

## Respuesta Exitosa Con Activo

Los ejemplos se expresan en camelCase para consumo frontend. En la ejecucion E2E real del 2026-07-06 el host .NET devolvio propiedades PascalCase (`TieneActivoEstado0`, `IdEstadoRadicado`, `ContextoDocumental`); el cliente debe usar el serializer existente del proyecto o normalizar ambos formatos mientras no haya una politica global camelCase confirmada.

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "tieneActivoEstado0": true,
    "idEstadoRadicado": 197,
    "idRadicado": 906,
    "consecutivoRadicado": "2600466700013",
    "idTareaWorkflow": 945,
    "estadoActual": 0,
    "tramite": "DERECHOS DE PETECION",
    "remitente": "EMSA",
    "plantillaId": 67,
    "tipoPlantillaId": 67,
    "requiereGestionDocumental": true,
    "tieneTramiteDocumentalActivoEstado0": true,
    "destinoPostRegistro": "documentos",
    "contextoDocumental": {
      "idGabinete": 0,
      "nombreGabinete": "CORRESPO",
      "idTipoTramite": 1,
      "tipoPlantillaTramite": "RADICACION ENTRANTE",
      "nombreTramite": "DERECHOS DE PETECION",
      "utilEstadoPendienteRad": true
    }
  },
  "meta": {
    "status": "multiple-active-warning",
    "requestId": "0HNMRKVQQF8AO:00000002",
    "responseVersion": "1.0"
  },
  "errors": []
}
```

## Respuesta Exitosa Sin Activo

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "tieneActivoEstado0": false,
    "estadoActual": null,
    "requiereGestionDocumental": false,
    "tieneTramiteDocumentalActivoEstado0": false,
    "destinoPostRegistro": "resumen",
    "contextoDocumental": null
  },
  "errors": []
}
```

## Extensión vigente de ruta Workflow

SCRUM-365 extiende el contrato sin cambiar URL, método ni parámetros. El runtime conserva
PascalCase para las propiedades del DTO dentro de `data`; el siguiente fragmento es la
forma canónica que deben adoptar las integraciones nuevas cuando la corrección sea
mergeada:

```json
{
  "data": {
    "IdTareaWorkflow": 789,
    "IdRutaWorkflow": 34,
    "ContextoDocumental": {
      "IdRutaWorkflowConfigurada": 12,
      "IdRutaWorkflow": 34
    }
  }
}
```

| Campo | Semántica | Regla |
|---|---|---|
| `data.IdRutaWorkflow` | Ruta efectiva de `INICIO_TAREAS_WORKFLOW` para la tarea activa. | Nullable; nunca usa la configurada como fallback. |
| `data.ContextoDocumental.IdRutaWorkflowConfigurada` | Ruta configurada en `tipo_doc_entrante.id_ruta`. | Metadato documental independiente. |
| `data.ContextoDocumental.IdRutaWorkflow` | Alias legado de la ruta efectiva. | Temporalmente igual a la raíz; deprecado para consumidores nuevos. |
| `data.ContextoDocumental.IdTipoTramite` | Tipo de tramite documental. | Sale de `tipo_doc_entrante.tipo_tramite`. |
| `data.ContextoDocumental.TipoPlantillaTramite` | Direccion canonica de la radicacion activa. | Sale de `ra_rad_estados_modulo_radicacion.tipo_plantilla_radicado`: `1=RADICACION ENTRANTE`, `2=RADICACION SALIENTE`; otros valores retornan `null`. |

La resolución de la ruta efectiva usa el claim servidor `defaulaliaswf`, sin exponerlo ni
aceptarlo por request. El detalle de compatibilidad está en
[el contrato SCRUM-365](../SCRUM-365-correccion-estado-activo-ruta-workflow/05-Contratos-Api.md).

La extension SCRUM-409 agrega `ContextoDocumental.TipoPlantillaTramite` sin cambiar URL,
metodo ni parametros. El backend no consulta Tipologias V2 desde este endpoint; solo
entrega la direccion persistida para que frontend pueda consumir Tipologias V2 con
`contexto=RADICACION` y `versionContrato=2`. `system_plantilla_radicado.Tipo_Plantilla`
no es fuente canonica de este campo.

La disponibilidad por ambiente depende del artefacto ya mergeado y desplegado; verificar
PRs, CI y la versión liberada antes de consumir esta extensión.

## Errores

| HTTP | Code | Escenario | UserMessage |
|---|---|---|---|
| 400 | RADICACION_ACTIVO_CLAIM_INVALID | `usuarioid` no numerico | No fue posible identificar el usuario autenticado. |
| 400 | RADICACION_ACTIVO_VALIDATION | usuario/plantilla no resoluble | Mensaje funcional controlado |
| 400 | RADICACION_ACTIVO_REPOSITORY_ERROR | fallo de consulta | No fue posible consultar el tramite activo de radicacion. |
| 500 | RADICACION_ACTIVO_UNEXPECTED | error inesperado | No fue posible consultar si existe un tramite activo de radicacion. |
