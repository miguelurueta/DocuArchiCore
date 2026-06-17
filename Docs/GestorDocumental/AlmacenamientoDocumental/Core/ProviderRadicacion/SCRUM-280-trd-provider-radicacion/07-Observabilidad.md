# Observabilidad

## Logs agregados

El provider registra dos eventos informativos:

### Inicio

Campos:

```text
requestId
providerName
providerVersion
cabinetName
sourceModule
```

### Resolucion construida

Campos:

```text
requestId
providerName
providerVersion
cabinetName
sourceModule
sourceName
fieldsResolved
warningsCount
durationMs
```

## Datos prohibidos

El provider no debe loguear:

- Contenido documental.
- Texto completo.
- Tokens.
- Passwords.
- Connection strings.
- Payloads completos.
- Valores sensibles de campos dinamicos.

## Trazabilidad

La trazabilidad operativa queda soportada por:

- `requestId`.
- `providerName`.
- `providerVersion`.
- `cabinetName`.
- `sourceModule`.
- `sourceName`.
- `durationMs`.

