# Búsqueda focal de E2E reutilizables — SCRUM-499

Inspección de código y evidencia histórica el 2026-11-10. No se ejecutaron endpoints ni escrituras. Buscar solamente el scope SCRUM-499 había informado cero resultados; eso no demuestra ausencia de pruebas del recorrido en otros tickets.

## Recorrido ya implementado en los arneses

| Archivo | Ubicación | Cobertura comprobada en código |
|---|---|---|
| Tools/e2e-agent/test/scrum418ManagedDestinationCompletion.live.e2e.test.js | test técnico desde línea 424; caso real desde 624 | Login real, política/preview, POST gestionado, cierre de origen, sucesor, estado DA=2, auditoría, bandeja y replay idempotente. |
| Mismo archivo | loginAsDestination línea 184 y verifyDestinationInboxWhenCredentialIsAvailable línea 191; llamada desde 1005 | Login del destinatario y verificación de su bandeja con sesión propia. La credencial destino es opcional en el arnés histórico; sin ella marca not-executed. |
| Tools/e2e-agent/src/scrum421Managed.js | runManaged línea 6 | Variante modular exportada del recorrido policy -> POST -> persistencia -> replay con fixtures desechables y limpieza. No llama Preparación. |
| Tools/e2e-agent/src/scrum421ManagedFixtures.js | discoverSeed línea 38 y createFixture línea 104; cleanupFixture | Helpers exportados de fixtures DA/WF. Clonan filas del entorno fuente: hay que usarlos con semillas sintéticas en el entorno aislado; no reutilizar automáticamente datos históricos ni asumir que separan actores A/B. |
| Tools/e2e-agent/test/scrum472PreparacionRespuesta.live.e2e.test.js | test línea 12; GET línea 57; recarga línea 70; conflicto línea 76 | Login/JWT real, GET autorizado, no confirmación, sin adjuntos, correlación, referencia estable y snapshot sin escrituras; tarea cruzada 409 y anónimo 401. Parte de un registro existente y no ejecuta terminación previa. |
| Tools/e2e-agent/src/workflowLiveFixtures.js | connectionString línea 26; queryRows/executeSql | Cliente MySQL existente con overrides SCRUM421_RADICACION_CONNECTION_STRING y SCRUM421_WORKFLOW_CONNECTION_STRING, más helpers HTTP y snapshot. No requiere Docker. |
| Tools/e2e-agent/run-scrum485-real.cjs | startApi línea 49; exports línea 201 | Arranque exportado de API completa en Production, puerto libre, directorios propios y workers OCR/Office desactivados. Permite overrides de conexión; no requiere Docker. Su filtro de logs debe adaptarse para capturar correlación de Preparación sin secretos. |

## Evidencia histórica contrastada

- Docs/GestionCorrespondencia/GestionRespuesta/Core/SCRUM-472-preparacion-formulario/Evidencias/09-E2E-Login-Real.json: status=passed, ejecución 2026-10-26T00:29:37.980Z, entorno Development, login/GET/repetición/409/401. No acredita Production ni entrega A -> B.
- Docs/Workflow/Terminar/Core/SCRUM-418-terminar-tarea-completar-gestion/Evidencias/e2e-real.json y e2e-real-2600466700075.json: status=passed para entrega, persistencia y replay. En ambas, after.destinationInbox.status=not-executed por ausencia de E2E_SCRUM418_DESTINATION_PASSWORD. No acreditar login efectivo de B a partir del PASS global.
- Los scripts de alta SCRUM-485 preservan responsable, propietario y asignación y aportan arranque/API/fixtures, pero run-scrum485-workflow-transfer.cjs declara un alta sin cierre y no consulta Preparación. El nombre transfer no demuestra el puente completo.

## Ampliación mínima que debe planificarse

1. Reutilizar login/auth/HTTP/MySQL, arranque Production y el recorrido gestionado existente; no crear otro framework ni supeditarlo a Docker.
2. Preparar fixture sintético con A propietario y actor de origen, B responsable en otra área y C sin relación. El helper histórico puede alinear actor y destino: parametrizar esa distinción antes del POST, nunca reparar campos después de terminar.
3. Tras el POST real, autenticar B y ejecutar las aserciones de Preparación de SCRUM-472 con los IDs de ese mismo fixture. Añadir rechazo A/C, caso coincidente y negativos de permiso/empresa/contexto.
4. Hacer obligatorias las sesiones que necesita SCRUM-499, sin heredar la credencial destino opcional como PASS. Registrar snapshots de propietario/responsable/área, estados, auditoría e idempotencia antes/después; reutilizar replay existente.
5. Comprobar primero si existe un MySQL/almacenamiento de prueba aislado utilizable y configurar los overrides. Solo provisionar lo que falte. Un daemon Docker apagado no implica indisponibilidad de MySQL real ni de estos arneses.

La inspección no encontró en los arneses revisados un único escenario que una POST gestionado A -> B con GET de Preparación autenticado como B, preservando propietario A y rechazando A/C. Sí encontró ambos extremos ejecutables y las piezas para enlazarlos. La cobertura pendiente es esa unión y sus condiciones, no el recorrido entero ni el arnés de infraestructura.
