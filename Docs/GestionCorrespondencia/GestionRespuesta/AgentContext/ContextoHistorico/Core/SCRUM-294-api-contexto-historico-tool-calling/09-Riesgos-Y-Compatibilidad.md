# Riesgos Y Compatibilidad

## Compatibilidad

- El request mantiene campos existentes.
- El response agrega campos sin remover propiedades previas.
- `failed` interno se publica como `partial` para evitar estado publico no aceptado en consultas exitosas.

## Riesgos Residuales

- Los fragmentos siguen siendo `List<string>` por compatibilidad; se agrega `FragmentId` a nivel documental cuando hay fragmentos, pero una migracion futura a fragmentos estructurados daria trazabilidad por fragmento individual.
- La prueba E2E agregada es estatica y de contrato/codigo; un E2E live requiere dataset preparado en read model.
