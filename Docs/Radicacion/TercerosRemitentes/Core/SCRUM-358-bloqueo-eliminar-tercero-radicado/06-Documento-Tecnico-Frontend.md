# Documento Tecnico Frontend

No hay cambio requerido en frontend.

## Objetivo

Definir como debe reaccionar la UI cuando el backend bloquea la eliminacion de un tercero/remitente externo usado en radicacion.

## Seguridad

El frontend debe enviar el token vigente. La autorizacion real se mantiene en backend mediante claim `defaulalias` y permiso `ra.interna.tercero.eliminar`. La UI no debe ocultar errores de permiso ni asumir eliminacion local.

## Comportamiento Esperado

El frontend consume el mismo endpoint:

```text
DELETE /api/PlantillaRadicado/terceros/{idRegistro}
```

## Tabla De Flujo

| Paso | Actor | Accion | Resultado |
|---|---|---|---|
| 1 | Usuario | Solicita eliminar tercero | UI llama API |
| 2 | API | Valida guias/radicacion/relacion | Puede bloquear |
| 3 | Frontend | Recibe `success=false` | Muestra mensaje y conserva opcion |
| 4 | Frontend | Recibe `success=true` | Retira opcion usando `rowTom.idValue` |

## Request

```http
DELETE /api/PlantillaRadicado/terceros/10
Content-Type: application/json
Authorization: Bearer <token>
```

```json
{
  "idScript": 794
}
```

## Response

Exito:

```json
{
  "success": true,
  "data": {
    "idRegistro": 10,
    "rowTom": {
      "idValue": 10,
      "texValue": "ACME"
    }
  }
}
```

Bloqueo:

```json
{
  "success": false,
  "meta": {
    "status": "TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES"
  },
  "errors": [
    {
      "code": "TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES",
      "userMessage": "No se puede eliminar el tercero/remitente porque ya esta relacionado con radicados."
    }
  ]
}
```

Cuando la API responde `success=true`, puede retirar el tercero del TomSelect usando `rowTom.idValue`.

Cuando la API responde `success=false` con `TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES`, debe:

- mostrar `UserMessage` o `message`;
- conservar el tercero/remitente en el selector;
- no asumir que el registro fue eliminado;
- no limpiar estado local optimistamente.

## Estados UI

| Estado | Condicion | Accion |
|---|---|---|
| Eliminando | Request en curso | Deshabilitar boton de eliminar |
| Eliminado | `success=true` | Quitar opcion del selector |
| Bloqueado | `success=false` por radicacion | Mostrar mensaje y conservar opcion |
| Error tecnico | `success=false` tecnico | Mostrar mensaje generico y conservar opcion |

## Manejo De Errores

La UI debe preferir `errors[0].userMessage` si existe; si no existe, usar `message`. No debe mostrar stack traces, SQL ni detalles tecnicos aunque lleguen accidentalmente.

## Valores Que Frontend Debe Conservar

- `idRegistro`.
- opcion TomSelect actual;
- texto visible del tercero;
- formulario abierto;
- filtros/listado de terceros.

## Checklist

- [ ] No hacer eliminacion optimista irreversible.
- [ ] Retirar opcion solo con `success=true`.
- [ ] Mostrar `UserMessage` en bloqueo por radicacion.
- [ ] Conservar opcion con `success=false`.
- [ ] Registrar telemetria frontend sin datos sensibles si aplica.

## Mensaje De Usuario

Mensaje esperado:

```text
No se puede eliminar el tercero/remitente porque ya esta relacionado con radicados.
```

## Riesgo

Si el frontend hace eliminacion optimista antes de recibir respuesta, puede ocultar temporalmente el tercero. Ese comportamiento debe evitarse o revertirse al recibir el error funcional.
