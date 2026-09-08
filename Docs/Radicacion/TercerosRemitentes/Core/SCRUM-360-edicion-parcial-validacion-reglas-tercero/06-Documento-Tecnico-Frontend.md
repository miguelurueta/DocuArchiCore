# Documento Tecnico Frontend

## Objetivo Frontend

El frontend no debe cambiar la forma de indicar que campos se modificaron para que el backend funcione. El backend comparara contra base de datos.

## Seguridad

- Mantener autenticacion/autorizacion existente.
- No guardar tokens ni datos sensibles en logs de UI.
- No intentar saltar validaciones enviando marcadores de campos modificados.

## Alcance Para UI

- Puede enviar payload parcial si el formulario lo soporta.
- Puede enviar payload completo si ese es el patron actual.
- Debe conservar el flujo de confirmacion de homonimia cuando el backend retorne candidatos.

## Tabla De Flujo

| Paso | Request frontend | Response backend | Accion UI |
|---|---|---|---|
| Editar solo correo | `PUT terceros/{id}` con correo nuevo | 200 exito | Mostrar guardado |
| Editar nombre homonimo | `PUT terceros/{id}` con nombre nuevo | 409 homonimia | Mostrar candidatos |
| Confirmar homonimia | `PUT terceros/{id}` con `Homonimia.CandidatosRevisados` | 200 confirmada | Mostrar guardado |
| Duplicidad fuerte | `PUT terceros/{id}` con identificacion duplicada | 409 duplicidad | Bloquear guardado |

## Request

El frontend puede enviar payload parcial o completo segun patron actual. No debe enviar normalizaciones ni depender de una lista propia de campos modificados.

Contrato backend directo:

```json
{
  "IdScript": 794,
  "Campos": {
    "Nombre_Remitente": "EMSA",
    "IDENTIFICACION": "8920022106",
    "Pais": "COLOMBIA",
    "Departemento": "META",
    "Municipio": "VILLAVICENCIO"
  }
}
```

Si la UI maneja un estado local con `modal`, `tercero` y `campos`, ese objeto no debe enviarse crudo al endpoint. Debe mapearse antes de llamar al backend:

- `tercero.ubicacion.pais` -> `Campos.Pais`
- `tercero.ubicacion.departamento` -> `Campos.Departemento`
- `tercero.ubicacion.municipio` -> `Campos.Municipio`
- `idScript` -> `IdScript`
- datos del tercero -> `Campos`

Evidencia real: enviar la forma cruda `modal/tercero/campos` produjo `400 TERCEROS_CREAR_VALIDATION` porque `IdScript` no fue resuelto por el contrato esperado.

## Response

El frontend debe seguir leyendo `AppResponses<TerceroOperacionResponseDto>`, `meta.Status`, `data.Homonimia` y/o `data.Duplicidad` segun contrato vigente.

## Reglas

- No calcular duplicidad/homonimia en frontend.
- No enviar normalizaciones.
- No asumir que un campo enviado fue considerado modificado.
- No permitir persistencia optimista si backend retorna homonimia o duplicidad.

## Estados UI

| Estado backend | UI esperada |
|---|---|
| Exito al editar solo correo | Mostrar edicion exitosa |
| Homonimia requiere revision | Mostrar candidatos y pedir confirmacion |
| Confirmacion invalida | Mantener formulario y mostrar error funcional |
| Duplicidad fuerte | Bloquear guardado y mostrar error |

## Manejo De Errores

- `TERCEROS_HOMONIMIA_REQUIERE_REVISION`: mostrar candidatos y pedir confirmacion.
- `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`: mantener formulario y mostrar error funcional.
- `TERCEROS_DUPLICIDAD_DETECTADA`: bloquear guardado.
- Error tecnico sanitizado: mostrar mensaje seguro y conservar trazabilidad `requestId`.

## Valores Que Frontend Debe Conservar

- `idRegistro`
- `idScript`
- valores visibles del formulario
- candidatos retornados por backend
- ids de candidatos revisados
- `requestId` para soporte si aparece en metadata

## Checklist

- Enviar edicion de correo sin esperar homonimia.
- Enviar edicion de municipio sin esperar duplicidad por identificacion sin cambio.
- Mantener flujo de confirmacion de homonimia.
- No calcular normalizaciones.
- No crear reglas en frontend.
- No asumir persistencia cuando backend responde 409.
- Probar payload parcial y payload completo.
- Probar que el mapper frontend no envie `modal/tercero/campos` como request backend crudo.

## Compatibilidad

El cambio es compatible con payload completo y parcial. Si el frontend ya envia todos los campos, no requiere ajuste para evitar falsos positivos; la correccion es backend.
