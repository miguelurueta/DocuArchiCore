# Contratos API

## Endpoint

No se modifica el contrato publico de `POST /api/gestor-documental/almacenamiento`.

## Autenticacion

Se conserva autenticacion Bearer existente del controller de almacenamiento.

## Claims

No se agregan claims nuevos. Se conserva la autorizacion vigente para almacenamiento documental.

## Request

El cliente puede seguir enviando `CabinetIndexSeed` y `Trd` sin enviar `Expediente`.

Campo usado como fallback backend:

```json
{
  "Trd": {
    "IdTipoDocumento": 70
  }
}
```

## Response

No cambia `AppResponses<T>`.

## Codigos HTTP

- `200`: almacenamiento exitoso.
- `400`: validacion o negocio, incluyendo validaciones existentes cuando no hay TRD valido.
- `500`: errores de infraestructura o inesperados existentes.

## Codigos Funcionales

No se agrega codigo funcional nuevo. El fix evita la regresion `EXP_CLASE_REQUIRED` cuando el provider resolvio expediente y existe fallback TRD valido.

## Errores

No se agrega error publico nuevo. Si no existe TRD valido, permanecen las validaciones actuales del StorageEngine.

## Compatibilidad

Compatible hacia atras. El cliente puede seguir enviando `CabinetIndexSeed` y `Trd` sin enviar `Expediente`.

## Sanitizacion

No se exponen tokens, passwords, connection strings, SQL sensible, rutas fisicas sensibles ni contenido documental en respuestas o logs agregados.
