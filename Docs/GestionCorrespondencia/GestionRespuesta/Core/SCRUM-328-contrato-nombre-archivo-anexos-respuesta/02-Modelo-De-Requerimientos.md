# Modelo de requerimientos

## Actores

| Actor | Necesidad |
|---|---|
| Frontend GestionCorrespondencia | Mostrar el nombre real del adjunto de respuesta radicada. |
| Backend GestionRespuesta | Entregar contrato estable sin exponer rutas internas. |
| Base de datos legacy | Persistir el nombre en `ra_anexos_respuesta.nombre_archivo`. |

## Requerimientos funcionales

| Id | Requerimiento | Criterio |
|---|---|---|
| RF-01 | La API legacy debe retornar `NombreArchivo` en cada item de `data`. | Respuesta `200` incluye la propiedad en PascalCase. |
| RF-02 | El valor debe salir de `ra_anexos_respuesta.nombre_archivo`. | Repository proyecta `nombre_archivo AS NombreArchivo`. |
| RF-03 | Si la columna viene nula, el contrato no debe romper. | Backend retorna cadena vacia. |
| RF-04 | El frontend no debe construir nombres desde identificadores. | Documento frontend indica usar `NombreArchivo`. |

## Requerimientos no funcionales

| Id | Requerimiento | Criterio |
|---|---|---|
| RNF-01 | Compatibilidad hacia atras. | Se conserva ruta y `AppResponses<List<T>>`. |
| RNF-02 | Seguridad. | No se exponen rutas fisicas ni SQL interno. |
| RNF-03 | Trazabilidad. | OpenSpec, pruebas y documentacion referencian SCRUM-328. |
| RNF-04 | Bajo riesgo. | No hay migracion de esquema ni cambios de DI. |

## Reglas

- `idRespuestaRadicado` debe ser mayor que cero.
- El claim `defaulalias` sigue siendo obligatorio.
- El contrato JSON usa `NombreArchivo`, no `nombreArchivo` ni `nombre_archivo`.
- `nombre_archivo` es metadato de presentacion, no autorizacion.

