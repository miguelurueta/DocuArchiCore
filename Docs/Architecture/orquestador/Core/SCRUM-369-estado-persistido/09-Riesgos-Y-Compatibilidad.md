# Riesgos y compatibilidad

## Compatibilidad

`sync.md` mantiene sus columnas, URLs y consumidores existentes. Solo cambia su origen: al existir estado, se proyecta desde éste.

## Riesgos controlados

- JSON inválido o esquema no soportado bloquea antes del guard de workspace y antes de modificar `sync.md`.
- Reintentos no regeneran artefactos existentes ni duplican PRs o nodos.
- PR Plan con repositorio o dependencia desconocidos, o conflicto con plantilla, se bloquea con siguiente acción antes de crear un PR coordinador.

## Riesgo residual

La reconciliación remota de PR/CI y la recuperación de archive se implementan en los prompts 08 y 09. SCRUM-369 solo establece la fuente de verdad inicial.

## Rollback

Revertir el commit de SCRUM-369 restaura el comportamiento previo basado exclusivamente en `sync.md`. No se requiere migración de datos ni rollback de API.
