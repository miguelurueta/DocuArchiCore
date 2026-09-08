# Riesgos y Compatibilidad

| Riesgos | Compatibilidad |
| --- | --- |
| Frontend no envía `SourceModule`. | La lista funciona y eliminar queda bloqueado. |
| Adaptador UI no interpreta `client_event`. | Debe usar la ruta y mapeo documentados. |
| DELETE rechaza por regla o permiso. | La fila se conserva; no se reporta éxito local. |
| E2E requiere frontend y gabinete de prueba autorizado. | Pruebas unitarias y de contrato: 19 superadas; build de proyectos afectados exitoso. |

`DocumentId` legacy se conserva. `IdAlmacen` agrega el identificador explícito y no modifica el valor de `ID`.

## Rollback

El rollback consiste en revertir los commits de SCRUM-368 en los repos impactados. No hay cambio de schema ni migración; al revertir, frontend debe dejar de enviar `SourceModule` y mantener eliminada la acción según el contrato previo.
