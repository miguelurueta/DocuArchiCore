# Documento Tecnico Frontend

## Objetivo Frontend

No hay cambio requerido en frontend. El problema era backend transaccional Q07.

## Alcance Funcional Para UI

La UI puede seguir seleccionando modalidades funcionales de radicacion mediante `TipoPlantillaRadicado.IdTipoPlantillaRdicado`.

## Tabla De Flujo Frontend

| Paso | Accion UI | Dato enviado | Backend |
|---|---|---|---|
| 1 | Usuario selecciona modalidad | `TipoPlantillaRadicado.IdTipoPlantillaRdicado` | Valida configuracion de plantilla. |
| 2 | Usuario registra radicacion | Request actual | Service resuelve modulo auditoria interno. |
| 3 | Backend ejecuta Q07 | No aplica frontend | Persiste `MODULO_REGISTRO = RADICACION`. |

## Campos Que Frontend Debe Conservar

| Campo | Tipo | Obligatorio | Fuente | Regla |
|---|---|---|---|---|
| `TipoPlantillaRadicado.IdTipoPlantillaRdicado` | number | Si | API/lista de plantilla | Representa modalidad funcional. |
| `tipoModuloRadicacion` | query number | Si | Flujo actual | Mantiene significado actual. |

## Campos Que Frontend No Debe Enviar

| Campo | Motivo |
|---|---|
| `ModuloRegistro` | Es tecnico de auditoria y lo define backend. |
| `MODULO_REGISTRO` | Campo de persistencia interno Q07. |

## Manejo De Errores

No se agregan codigos nuevos para frontend. Si falta configuracion de plantilla o descripcion funcional, backend responde con validacion controlada existente.

## Ejemplo End To End

Frontend envia modalidad simplificada:

```json
{
  "TipoPlantillaRadicado": {
    "IdTipoPlantillaRdicado": 2
  }
}
```

Backend consulta configuracion y registra Q07 con:

```text
MODULO_REGISTRO = RADICACION
```

## Checklist De Integracion

- No agregar campo `ModuloRegistro`.
- No mapear `Descripcion_tipo_radicacion` como modulo de auditoria.
- Mantener seleccion de modalidad funcional igual que hoy.

