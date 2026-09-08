# Cambios tecnicos

## Tipo de cambio

Fix de contrato y documentacion sobre API existente.

## Capas

| Capa | Cambio |
|---|---|
| Controller | Pruebas validan que el payload mantiene `NombreArchivo`. |
| DTO | Se confirma uso de `DocumentoAdjuntoRespuestaRadicadoDto.NombreArchivo`. |
| Service | Pruebas validan que deduplicacion no pierde `NombreArchivo`. |
| Repository | Pruebas validan `nombre_archivo AS NombreArchivo`. |
| Documentacion | Se actualiza SCRUM-162 y se crea paquete SCRUM-328. |

## Compatibilidad

El API global conserva `PropertyNamingPolicy = null`, por lo que el contrato publicado usa PascalCase.

No se modifica el endpoint:

```txt
GET /api/GestionCorrespondencia/solicita-documentos-adjuntos-respuesta-radicado
```

## Fuente de datos

```txt
ra_anexos_respuesta.nombre_archivo
```

## Mapeo esperado

```sql
COALESCE(nombre_archivo, '') AS NombreArchivo
```

## Decisiones

- No agregar columnas en base de datos.
- No inferir el nombre desde gabinete o id de imagen.
- No envolver el nombre en un contrato secundario.
- No cambiar consumidores existentes del endpoint legacy.

