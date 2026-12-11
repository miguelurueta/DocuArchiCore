# Pruebas y evidencia SCRUM-505

Resultado vigente registrado el 11 de diciembre: 206/206 pruebas, cero fallos y omitidas; 16/16 APIs TCP con 64 solicitudes, lectura posterior, replay y comprobación SQL independiente. La base sintética MySQL fue eliminada. [Resultado backend](evidencias/resultados-pruebas.json), [matriz E2E](07-Matriz-E2E-Por-Api.md) y [resultado TCP](evidencias/e2e-http-por-api.json).

El [historial detallado](05-Pruebas.md) conserva las ejecuciones incrementales; [cierre de R13/OpenAPI](12-Cierre-Diagnostico-Edicion-Y-OpenApi.md) identifica las últimas aserciones. Las fuentes, pruebas y resultados de ERR-01..08 se vinculan por SHA256 en `architecture-review.json.apiErrorReview` del cambio OpenSpec. Comprobar su hash no equivale a volver a ejecutar la suite.

## Comandos y alcance observado

`dotnet build DocuArchiCore.sln --configuration Release --no-restore -property:SatelliteRoot=.. -warnaserror:MSB9008` compiló el conjunto local con cero errores y 573 advertencias en la ejecución documentada. No acredita todavía los SHA mergeados finales.

El runner `Tools/e2e-agent/run-scrum505-rbac-mysql.ps1` ejecuta `dotnet test` sobre `DocuArchi.Api.Tests`, configura el fixture aislado y comprueba su eliminación. La ejecución de cierre usó `-MinimumTests 206`, `-RealLoginConfigPath` y `-HostPrivateConfigPath` con perfiles privados explícitos. Se mantienen fuera de este documento credenciales y tokens. [Comando exacto y hashes](../../../../../openspec/changes/archive/2026-12-11-scrum-505-rbac-02-gestionar-perfiles-y-asignacione/architecture-review.json).

La regresión de login real y menú conserva 71 pasos y comprobaciones adicionales, separada de las 206 pruebas. Las comprobaciones visibles autorizadas sobre docuarchi se describen en [su propio informe](08-Validacion-Visible-Datos-Reales.md); no se equiparan a las mutaciones del fixture.

## Límites pendientes

CI intermedio `repo_build` valida compilación y puede omitir el paso de pruebas del conjunto; se contrasta con la suite local, sin atribuirle esa cobertura. Quedan la publicación de toda la cadena, reconstrucción de SHA mergeados, entrega local final y aceptación visual de SCRUM-507. No hay evidencia de despliegue productivo en este ticket.

[Integración candidata de Core con los cinco backends fusionados](13-Integracion-Candidata-Core.md): manifiesto de siete SHA, reconstrucción Release PASS, 206 pruebas, 16 APIs TCP y Swagger Production. Fotografía previa al merge; el cierre posterior se acredita en el informe 14.

[Entrega local final del conjunto mergeado](14-Entrega-Local-Final.md): siete checkouts en main, receipt verified, Debug/Release, Swagger Production y configuración preservada.
