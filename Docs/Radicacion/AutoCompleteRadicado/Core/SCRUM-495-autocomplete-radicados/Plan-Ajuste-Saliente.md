# Ajuste propuesto para la prueba real saliente

Estado: propuesta sin ejecutar; requiere autorización específica del usuario. La implementación del endpoint continúa de forma independiente.

La consulta de sólo lectura del 2026-11-18 encontró una única plantilla saliente activa: ID 69, `RAD_GESTIONSALIENTE`, dirección `RADICACION SALIENTE`, `Estado_Plantilla=1`, `util_default_radicado=0`, con 436 documentos. La entrante 67 tiene marca 1. Evidencia: `Evidencias/acreditacion-datos-reales.json`. La búsqueda nueva exige coherencia activa/default por dirección y por eso debe rechazar la configuración saliente actual con 500 CONFIGURACION_INVALIDA.

Propuesta concreta: cambiar únicamente `util_default_radicado` de 0 a 1 en la plantilla 69 de la base local DA, después de revalidar que sigue siendo la única saliente activa. Conservar todos los demás campos, la plantilla entrante, documentos, relaciones y contadores. Auditar preimagen/resultado y ejecutar las E2E reales salientes. No se crean documentos ni fixtures. El cambio se conservaría como configuración operativa coherente; no es una mutación automática del endpoint.

Inspección de consumidores: en los checkouts de Repository/Services revisados, el único acceso directo al campo utiliza el selector por dirección de SCRUM-496. Esta observación no sustituye autorización ni acredita sistemas externos. Antes de ejecutar, revisar nuevamente el estado y suspender si cambió la plantilla, la exclusividad, la marca o la dirección.

SQL delimitado para revisión; NO ejecutado:

```sql
START TRANSACTION;
SELECT id_Plantilla, Tipo_Plantilla, Estado_Plantilla, util_default_radicado
FROM system_plantilla_radicado
WHERE UPPER(TRIM(Tipo_Plantilla)) = 'RADICACION SALIENTE'
  AND Estado_Plantilla = 1
FOR UPDATE;
-- Continuar sólo si se obtuvo exactamente ID 69, con marca 0 y tabla acreditada.
UPDATE system_plantilla_radicado
SET util_default_radicado = 1
WHERE id_Plantilla = 69
  AND Estado_Plantilla = 1
  AND UPPER(TRIM(Tipo_Plantilla)) = 'RADICACION SALIENTE'
  AND util_default_radicado = 0;
-- Exigir exactamente una fila afectada; de lo contrario ROLLBACK.
COMMIT;
```

Reversión delimitada, sólo si se autoriza y la fila conserva las condiciones verificadas: restaurar `util_default_radicado=0` para ID 69, dirección saliente, estado 1 y marca actual 1. No realizar una reversión ciega si hay cambios concurrentes. Cualquier ejecución requiere mecanismo parametrizado, control transaccional y evidencia de filas afectadas; el SQL documental no se ejecuta por sí mismo.

Si no se autoriza el ajuste, conservar la configuración actual, demostrar su rechazo real y mantener pendiente el caso exitoso saliente. No declararlo PASS por el escenario controlado ni por pruebas de otro ticket.
