# Captura 302 y continuidad de la revisión integrada

Alcance vigente por instrucci?n del usuario ?react no?: continuar ?nicamente el cierre backend. React queda como seguimiento externo no resuelto y no bloquea ese cierre; no se declara aceptaci?n frontend. [Decisi?n de alcance](Evidencias/alcance-cierre-backend-sin-react.json). Persisten20.5/10.5/10.6 por integraci?n en ramas/PR can?nicas y revisi?n final del backend;156/159. Las observaciones anteriores conservan su contexto hist?rico.

La continuación de 20.5 incorpora la respuesta real aportada por el usuario de `GET /api/radicacion/estados/302/politica-terminacion`: HTTP200, `success=true`, selección de conector, tarea1116 y tokenVersion2801. La [captura preservada](Evidencias/politica-302-respuesta-aportada-usuario.json) distingue su procedencia de las ejecuciones del coordinador. La URL5173 identifica el frontend/proxy; no demuestra qué commit backend estaba ejecutándose. No se deduce respuesta alguna para el estado199.

Complementa la [preparación del candidato conjunto](49-Integracion-Compatible-Y-Paquete-QA.md) y la [observación real previa del estado300](Evidencias/politica-terminacion-2600496700128-e2e-real.json). La implementación de modalidad30.8–30.11 permanece cerrada externamente según la confirmación del usuario; este incidente corresponde al consumidor de política de terminación y no reabre esas tareas.

## Diagnóstico reproducido en lectura

El parser React actual conserva SHA256 `8ddb371d0e07443893762bb046796ed6105fece850beac204ce649fa5cd2a3f9`, idéntico al observado anteriormente. Se transpilaron sus fuentes en memoria y se ejecutó su función con el cuerpo exacto suministrado por el usuario: `RadicationCompletionPolicyContractError`. El primer desacuerdo es `meta.status`, ausente porque llega `meta.Status`; también difieren `data.Mode`, `Action`, `Workflow` y sus campos. El serializador backend existente conserva nombres C# mediante `PropertyNamingPolicy=null`.

Un control sintético equivalente en camelCase fue aceptado. La transformación del control ocurrió únicamente en memoria; no es una corrección aplicada, nueva respuesta HTTP ni prueba de interfaz. Resultado, hashes, comando, límites y pruebas: [diagnóstico verificable](Evidencias/politica-302-diagnostico-y-pruebas-get.json).

Se conserva además un bloqueo independiente: `RadicacionPage` entrega `completion={{session}}` sin `eligibility`, mientras el coordinador de terminación exige evidencia ligada a la misma sesión y estado. No se infiere autorización del HTTP200 ni se recomienda habilitar la operación con un booleano constante. El cierre directo continúa fuera del alcance de ese componente.

## Pruebas específicas del GET

Las873 pruebas del candidato anterior no incluyen la clase `RadicationCompletionPolicyTests`. No constituyen aceptación de la integración de este GET con React. Se ejecutó ahora esa clase existente sobre el candidato `a248a898bc514653c5c0e6563e628612adfd5f6c`, Release, sin rebuild/restore ni cambios de fuente:

```text
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --configuration Release --no-build --no-restore --filter FullyQualifiedName~RadicationCompletionPolicyTests --logger "trx;LogFileName=politica-get-verificacion-focal.trx" --results-directory ../test-results --verbosity quiet -m:1
```

Resultado: **13 aprobadas, cero fallos u omisiones**. [TRX](Evidencias/politica-get-verificacion-focal.trx) y [salida](Evidencias/politica-get-verificacion-focal.log). Comprueban controlador/servicio/composición directamente, sin pasar por el serializador HTTP Production ni el navegador. Por eso su aprobación coexiste con el fallo confirmado del parser. No se modifica la evidencia anterior ni se presenta esta ejecución como una nueva E2E real.

## Traspaso y criterio de continuidad

Se conserva el [prompt de corrección del consumidor](PromptFront/02-adaptar-politica-terminacion-pascalcase.md) para el agente del repositorio React. Allí se requiere fixture con la respuesta real, adaptación local al modelo interno, tres variantes y regresión de errores/guardias, sin modificar backend ni inferir elegibilidad. El coordinador mantiene React en solo diagnóstico y traspaso.

Para cerrar20.5 se necesita evidencia de la corrección externa y aceptación funcional del contexto final, además de incorporar las versiones compatibles y documentación en ramas/PR reales. El paquete QA de49 conserva sus binarios y hashes: está preparado para pruebas de backend, pero no acredita que este consumidor React funcione. Las tareas10.5/10.6 y la detención de publicación se mantienen. Progreso156/159.

No hubo cambios productivos backend o React, nueva consulta de negocio, POST de terminación, push, merge ni escritura Jira. No se amplía el contrato API: se preserva la revisión ERR previa con sus límites y se exige compatibilidad del consumidor. DOC se valida sobre el alcance documental existente; LEG no incorpora métodos C# nuevos o modificados en esta retoma.
