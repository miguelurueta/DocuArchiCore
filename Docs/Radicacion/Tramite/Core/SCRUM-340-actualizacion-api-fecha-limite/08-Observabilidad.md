# Observabilidad

## Estado

El endpoint mantiene la observabilidad existente del stack API. No se agregan logs nuevos porque el cambio no introduce flujo asincrono, persistencia nueva ni integracion externa nueva.

## Restricciones

No registrar:

- tokens;
- passwords;
- connection strings;
- SQL sensible;
- stack traces en respuesta;
- datos personales del usuario.

## Errores

Los errores inesperados se sanitizan con el mensaje publico:

```text
Error calculando fecha limite de respuesta
```

