# Riesgos Y Compatibilidad

## Compatibilidad

- API nueva, aditiva.
- No rompe listado existente.
- No cambia `DynamicUiTableDto`.
- No cambia estados.
- No cambia workflow.

## Riesgos Residuales

| Riesgo | Mitigacion |
|---|---|
| Diferencia de casing JSON PascalCase/camelCase | Documento frontend indica normalizar ambos formatos |
| Total depende del usuario autenticado y alias DB | Claims validados y E2E real ejecutado |
| Frontend podria usar contador para activar Documentos | Documento frontend aclara que estado-activo gobierna Documentos |
| Warnings existentes del build | Build termina con 0 errores; warnings no son introducidos por este cambio |

## Fuera De Alcance

- Listado de pendientes.
- Toma de pendiente.
- Envio a pendiente.
- Reentrada documental.
- Carga documental.
- Cambios de estado.
- Integracion frontend.
