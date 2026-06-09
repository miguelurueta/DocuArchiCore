# PROMPT ARQUITECTONICO - Ticket BE

# SCRUMCORE-[ID] - API administrativa de reintentos y observabilidad documental

# (ENTERPRISE FINAL - Retry API + soporte operativo + auditoria)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROL ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actua como Arquitecto de Software Senior Backend .NET, especialista en:

- APIs administrativas
- soporte operativo
- observabilidad
- auditoria
- seguridad por claims
- AppResponses<T>
- AppError
- jobs asincronos
- trazabilidad documental

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTEXTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

El procesamiento PDF/A y metadata embebida puede fallar. La decision aprobada exige:

```text
fallas persistidas
errores auditables
reintentos controlados
documento original preservado
```

Se requiere una API administrativa para consultar jobs y reintentar procesos fallidos.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear endpoints administrativos para:

- listar jobs por estado
- consultar jobs por `idAlmacen`
- consultar detalle de error
- reintentar job especifico
- reintentar todos los jobs fallidos de un documento

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ENDPOINTS PROPUESTOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

```text
GET  /api/document-processing/jobs?status=FAILED
GET  /api/document-processing/jobs/{jobId}
GET  /api/gestor-documental/almacenamiento/{idAlmacen}/processing/jobs
POST /api/document-processing/jobs/{jobId}/retry
POST /api/gestor-documental/almacenamiento/{idAlmacen}/processing/retry
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REGLAS DE SEGURIDAD

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

OBLIGATORIO:

- Validar usuario autenticado.
- Validar claim/rol administrativo.
- No exponer rutas fisicas completas.
- No exponer secretos ni payload sensible.
- Registrar usuario que solicita retry.

PROHIBIDO:

- Permitir retry anonimo.
- Reintentar jobs `RUNNING`.
- Reintentar jobs `COMPLETED`.
- Borrar error historico sin auditoria.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CAMBIOS OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear:

- `DocumentProcessingJobsController`
- DTOs de consulta.
- DTOs de retry.
- Servicio `IStorageProcessingJobAdminService`.
- Metodos repository para busqueda y retry.

Respuesta de retry:

```json
{
  "success": true,
  "data": {
    "jobId": 10,
    "status": "PENDING",
    "previousStatus": "FAILED"
  }
}
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Casos:

1. Listar jobs fallidos.
2. Consultar jobs por `idAlmacen`.
3. Retry de job `FAILED` cambia a `PENDING`.
4. Retry de job `RETRY_PENDING` cambia a `PENDING`.
5. Retry de job `RUNNING` falla.
6. Retry de job `COMPLETED` falla.
7. Usuario sin permisos recibe error.
8. Error no expone ruta fisica.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTACION OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear:

- Contratos API.
- Ejemplos de consulta.
- Ejemplos de retry.
- Matriz de errores.
- Manual operativo de soporte.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

✔ API administrativa creada.
✔ Retry controlado.
✔ Seguridad por claims.
✔ Errores auditables.
✔ Sin exposicion de rutas sensibles.
✔ Pruebas completas.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCION FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar API administrativa para consultar, auditar y reintentar jobs documentales fallidos, garantizando seguridad, trazabilidad y no perdida del documento original.

