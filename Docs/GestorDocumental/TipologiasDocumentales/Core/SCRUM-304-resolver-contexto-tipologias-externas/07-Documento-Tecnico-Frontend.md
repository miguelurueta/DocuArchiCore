# Documento Tecnico Frontend

## Impacto

No se requiere cambio de shape de respuesta. El frontend sigue consumiendo `AppResponses<List<ResponseDropdownDto>>`.

## Cambio esperado en llamadas

Cuando el frontend conozca `IdTipoTramite`, puede seguir enviandolo.

Cuando no lo conozca, debe enviar los datos disponibles segun el origen:

### Workflow

```http
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf=123&idRutaWf=7&nombreRutaWorkflow=PQRS
```

### Radicado externo

```http
GET /api/gestor-documental/tipologias-documentales?contexto=RADICACION&radicadoExterno=EXT-001
```

### SII/cache

```http
GET /api/gestor-documental/tipologias-documentales?contexto=RADICACION&matricula=ABC123&nombreGabinete=GAB_EXPEDIENTES
```

## Manejo de error

Si el backend retorna `TIPDOC-CTX-NOT-RESOLVED`, el frontend debe mostrar un mensaje funcional y no tratar la respuesta como lista vacia.

## Compatibilidad

Los dropdowns existentes no cambian:

- `id`: `tipo_doc_series.Id_Tipo_Doc_Series`
- `descripcion`: descripcion de tipologia documental

No debe usarse ni mostrarse `ID_TIPO_DOCUMENTAL_CHEQUEO`.
