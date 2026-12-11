# Entrega local final del conjunto mergeado

SCRUM-505. Evidencia posterior a la integración candidata del [informe 13](13-Integracion-Candidata-Core.md). Core #807 se fusionó el 11 de diciembre de 2026 en `55b0e27cae33216190e41cf753c43540505a0de7`; las cinco implementaciones backend también están fusionadas. Se completa la tarea 8.3 mediante el helper oficial de entrega local, sin omitir gates.

## Commits entregados

Los siete checkouts primarios quedaron en `main`, con estos HEAD:

| Repositorio | SHA |
|---|---|
| DocuArchiCore | `55b0e27cae33216190e41cf753c43540505a0de7` |
| DocuArchi.Api | `9a01001b7bccd77e5161bb71f2cb5c1a7265c0a2` |
| DocuArchiCore.Abstractions | `d3208150e16bdebeeddbbb50b018fedd77f0fd65` |
| MiApp.DTOs | `64152dd99483d8a7721444a4d0e096e2646f5817` |
| MiApp.Models | `4f388c04bb117c6dd1cd2451fc6440203e90c247` |
| MiApp.Repository | `f7e7a56b75bf7567767c148bb1beaba1b4d1f01e` |
| MiApp.Services | `1ff5daad5e4b0c993a3c883afcc7a6ed8a2f9803` |

## Verificaciones observadas

`opsxj:orchestrate:local-delivery -- SCRUM-505 -Stage final -NonInteractive` devolvió `verified`. El helper obtuvo los commits de los remotos, comprobó la ascendencia de los SHA fijados, los ProjectReference y el workspace primario, conservó respaldos por repositorio y completó el build Debug. El receipt privado permanece en `.git/opsxj/local-delivery/SCRUM-505/final.receipt.json`; su hash y el resultado saneado se conservan en [validación final](evidencias/entrega-local-final/validacion.json). El diario privado contiene datos de recuperación y no se exporta a documentación.

Además se ejecutó `dotnet build DocuArchiCore.sln --configuration Release -property:SatelliteRoot=.. --no-restore`, con salida 0. Un host propio arrancó con los binarios Release entregados en Production: Swagger respondió HTTP 200 con 177 rutas; se verificaron los seis comandos, sus respuestas declaradas y ausencia de DELETE en RBAC. Una lectura RBAC sin token respondió 401. El host quedó detenido. Esta comprobación final no realizó comandos ni mutaciones RBAC en la base real.

Los seis commits de dependencias son exactamente los materializados en la ejecución de 206/206 pruebas, cero fallos/omisiones y 16 APIs con 64 solicitudes TCP. Entre el snapshot funcional Core `5ade0171968850dc664db15b5536a3acc139bf30` y el merge solo cambian documentación y evidencia: cero rutas funcionales diferentes. Por esa equivalencia verificada se conserva la [evidencia de pruebas y APIs](evidencias/integracion-candidata-core/validacion.json); no se afirma una repetición de esa suite después del merge. La reconstrucción aislada Release del informe 13, los commits remotos y el receipt final aportan comprobaciones complementarias del mismo código.

El [CI del último commit del PR](https://github.com/miguelurueta/DocuArchiCore/actions/runs/48832311928) y el [CI de main después del merge](https://github.com/miguelurueta/DocuArchiCore/actions/runs/48832930762) terminaron correctamente, reutilizando la unidad remota ya validada. Los seis repositorios de la ventana operativa conservan visibilidad PRIVATE.

## Configuración, trazabilidad y límites

Se conservaron sin cambio las huellas de `DocuArchi.Api.csproj.user`, `appsettings.Development.json` y los tres perfiles privados originales utilizados para la validación. Los cambios locales del usuario permanecen en API; sus valores y los contenidos del respaldo no se publican. No se modificó código C# en este cierre: se mantienen los 47 miembros LEG y la integridad de las 24 referencias ERR-01..08. Tres archivos se materializaron con CRLF en el checkout final: se actualizaron sus hashes de bytes conservando el hash LF anterior y la comprobación de equivalencia; no cambia código ni pruebas. La validación documental local contrasta las fuentes mergeadas, firmas, inventario, casos y diagramas, con evidencia propia vigente; no certifica por sí sola comportamiento. El envoltorio `docs-review SCRUM-505` busca las antiguas ramas del cambio y, después de la entrega en main, rechaza ese selector. Se ejecutan sus dos comprobaciones reales por separado: el comando oficial `opsxj:docs-validate-local` con mapa explícito de los checkouts entregados y `Test-DocsReview` sobre esta carpeta. No se modifica el validador ni se presenta el intento rechazado del envoltorio como un PASS.

El estado, la tarea 8.3 y esta evidencia se registran localmente después del merge. Archivo OpenSpec y cierre Jira continúan en su flujo propio. No se declara despliegue productivo ni aceptación visual React; artefacto, configuración, secretos, SQL y humo del ambiente destino requieren su comprobación correspondiente. Se conservan las evidencias históricas y los contratos de [SCRUM-504](../SCRUM-504-base-segura-consultas-rbac/README.md), junto con las normas [DOC](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), [LEG](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [ERR](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md).
