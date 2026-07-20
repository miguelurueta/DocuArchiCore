# Resumen

SCRUM: SCRUM-342

Modulo: Radicacion / Validacion dinamica de campos

Objetivo: validar con E2E real que el flujo de asignacion dinamica en radicacion carga metadata de plantilla, inactiva el destino configurado, invoca el endpoint real y retorna campos destino con valor, origen y solo lectura.

Repos impactados:

- `DocuArchiCore`: prueba E2E, documentacion tecnica y artefactos OpenSpec.
- `DocuArchi.Api`: sistema bajo prueba, sin cambios productivos en este SCRUM.
- `MiApp.Services`: sistema bajo prueba, sin cambios productivos en este SCRUM.
- `MiApp.DTOs`: sistema bajo prueba, sin cambios productivos en este SCRUM.
- `MiApp.Repository`: sistema bajo prueba, sin cambios productivos en este SCRUM.

Rutas de codigo modificadas:

- `Tools/e2e-agent/test/scrum342ValidacionDinamicaRadicacionContract.live.e2e.test.js`
- `openspec/changes/scrum-342-pruebas-e2e-validacion-campos-radicacion/`

Documentacion relacionada:

- `Docs/Radicacion/Validacion/Core/SCRUM-341-asignacion-campos-validacion-dinamica/`

Contratos afectados: no se modifica contrato productivo. Se valida `POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos`.

Funciones agregadas/modificadas: solo funciones de prueba E2E en `Tools/e2e-agent`.

DI afectado: no aplica.

Flujo funcional validado:

1. Autenticacion real con JWT.
2. Descubrimiento real de script activo, relacion fuente/destino y fila fuente en MySQL.
3. Consulta real a `GET /api/PlantillaRadicado/listaPlantilla`.
4. Validacion de destino dinamico unico.
5. Consulta real a `POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos`.
6. Validacion de `data.campos`, `soloLectura=true`, `origen=VALIDACION_DINAMICA`.
7. Validacion negativa de `IdScript` invalido.
8. Validacion negativa sin token.

Pruebas ejecutadas: documentadas en `07-Pruebas.md`.

Riesgos residuales: el test cubre API y metadata; la prueba UI Playwright queda fuera de esta implementacion porque el flujo real disponible en este repo se ejecuta desde `Tools/e2e-agent` contra backend/API.
