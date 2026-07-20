# Riesgos Y Compatibilidad

## Riesgos

| Riesgo | Impacto | Mitigacion |
|---|---|---|
| Datos vivos no existen | E2E falla en descubrimiento | Crear seed QA minimo o fijar `SCRUM342_E2E_ID_SCRIPT` |
| API local no levantada | E2E falla por conexion | Levantar `DocuArchi.Api` antes de ejecutar |
| Credenciales ausentes | E2E falla antes de login | Configurar `E2E_USER` y `E2E_PASSWORD` |
| Controller legado tiene dependencias a repositories | Observacion arquitectonica | No se corrige en SCRUM-342; endpoint bajo prueba delega al service |
| UI no cubierta por Playwright | Cobertura parcial | Contrato frontend documentado; E2E actual cubre API/metadata real |

## Compatibilidad

- No hay cambios productivos.
- No hay migraciones.
- No se modifica JSON request/response.
- La prueba es opt-in con `RUN_SCRUM342_LIVE_E2E=1`.

## Decision Arquitectonica

La validacion E2E se deja en `Tools/e2e-agent` porque es la herramienta oficial del repo para pruebas reales de API y flujos backend. La prueba no crea endpoints alternos ni bypass de autenticacion.

## Rollback

Como no hay cambios productivos, el rollback consiste en retirar:

- `Tools/e2e-agent/test/scrum342ValidacionDinamicaRadicacionContract.live.e2e.test.js`
- `Docs/Radicacion/Validacion/Core/SCRUM-342-pruebas-e2e-validacion-campos-radicacion/`
- Artefactos OpenSpec asociados a `scrum-342-pruebas-e2e-validacion-campos-radicacion`

No requiere migraciones, reversa de DI, reversa de API ni limpieza de datos.
