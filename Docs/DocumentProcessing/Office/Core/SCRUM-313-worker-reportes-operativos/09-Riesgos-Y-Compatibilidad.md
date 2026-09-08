# Riesgos Y Compatibilidad

## Compatibilidad

- No rompe API publica.
- No crea tablas nuevas.
- Mantiene extractor Office existente.
- Agrega seleccion Office en Document Processing para extensiones Office.

## Riesgos Residuales

- E2E real con MySQL y Office controlado queda pendiente de ambiente.
- La cancelacion de `processing` no mata procesos externos; queda fuera de alcance por seguridad operativa.
- El retry usa columnas existentes y conserva motivo en `error_message`.
- Reportes por rango aplican filtro en memoria para mantener compatibilidad con `QueryOptions`.
