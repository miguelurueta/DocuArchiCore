> Evidencia documental histórica de la entrega parcial del adaptador. Para el estado implementado actual consultar [README](../README.md), el contrato y las pruebas finales. Las tareas pendientes mencionadas abajo pertenecen a ese momento anterior.

# Inventario inicial E2E — inspección estática

Rutas relativas a la raíz del coordinador. Huellas en [inventario-estatico.json](../Evidencias/Refinamiento/inventario-estatico.json). Ningún caso se ha ejecutado para SCRUM-431.

| Fuente | Cobertura observada | Decisión y límite |
|---|---|---|
| Tools/e2e-agent/src/auth.js, config.js, httpClient.js | Login normal configurable e intercambio HTTP. | Reutilizar para la nueva ruta; no registrar tokens. |
| Tools/e2e-agent/test/scrum392ContextoDocumental.live.e2e.test.js | Login real, descubrimiento SQL de contexto RA/WF, GET contexto por radicado. | Reutilizar helpers/criterios de fixture; esa ruta no es el POST de solicitud. |
| Tools/e2e-agent/test/scrum430AgentContext.live.e2e.test.js | Pipeline HTTP del histórico y envelope común. | Reutilizar aserciones comunes; fixture con JWT sintético, no prueba login ni solicitud. |
| Tools/e2e-agent/run-scrum453-live.cjs | Lectura, extracción y workers comunes en entorno propio. | Referencia de dependencia, no ejecutar sus escrituras como si fueran necesarias para la base contractual. |
| Tests/TramiteDiasVencimiento.Tests/AgentContextContractTests.cs | Envelope común y fixtures, incluida solicitud-empty. | Regresión de contratos; fixture aislado no acredita endpoint de solicitud. |
| Tests/TramiteDiasVencimiento.Tests/AgentContextHistoricalErrorHttpTests.cs | Errores serializados del histórico. | Reutilizar patrón de pruebas Production; crear casos del nuevo endpoint. |
| Tests/TramiteDiasVencimiento.Tests/ListaDocumentosRadicadosRepositoryTests.cs e IntegrationTests | Consulta legacy y acceso MySQL según fixture. | Regresión de dependencia; revisar configuración y skips antes de declarar integración. |

Casos futuros: documentos autorizados con preparación faltante, listado autorizado vacío, request inválido, partial, contrato tool-calling, autenticación y denegaciones sin filtrado de datos, ningún byte/path original, causa conocida/desconocida sanitizada y correlación Production. La rama de idSolicitud aislado depende de la decisión pendiente.
