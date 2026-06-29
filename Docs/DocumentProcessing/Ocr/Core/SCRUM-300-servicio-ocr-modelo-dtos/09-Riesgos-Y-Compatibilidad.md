# Riesgos Y Compatibilidad

## Riesgos

| Riesgo | Mitigacion |
|---|---|
| Tablas no aplicadas en ambiente. | Resolver usa fallback appsettings cuando no hay perfil/motor valido. |
| Perfil DB mal configurado. | `is_active=0` permite desactivar perfil sin deploy. |
| Paths de binarios en DB se vuelven fuente obligatoria. | La implementacion conserva paths desde `RespuestaHistoricalOcrOptions`. |
| Ejecucion OCR real accidental. | Este SCRUM solo prepara job y snapshot. |

## Compatibilidad

- OCR actual de ContextoHistorico sigue funcionando.
- Office no se modifica.
- No cambia API publica.
- No cambia frontend.

## Rollback

1. Desactivar perfiles DB con `is_active=0`.
2. Usar fallback appsettings.
3. Si se requiere eliminar tablas en ambiente no productivo, aplicar `rollback-001-ra-ocr-configuracion.sql`.
