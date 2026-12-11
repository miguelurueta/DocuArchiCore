# Integración candidata de Core — SCRUM-505

El 11 de diciembre de 2026 se reconstruyó un workspace temporal administrado con siete SHA fijados por el [manifiesto del cambio](../../../../../openspec/changes/archive/2026-12-11-scrum-505-rbac-02-gestionar-perfiles-y-asignacione/build-manifest.json). La materialización obtuvo cada commit desde su remoto autorizado y comprobó su HEAD. El coordinador usa el snapshot funcional `5ade0171968850dc664db15b5536a3acc139bf30` de la rama aprobada; los cambios posteriores del coordinador hasta preparar la integración eran únicamente evidencia y estado.

## SHA revisados

| Repo | SHA | Situación |
|---|---|---|
| DocuArchiCore | `5ade0171968850dc664db15b5536a3acc139bf30` | Candidato previo al merge de Core |
| DocuArchi.Api | `9a01001b7bccd77e5161bb71f2cb5c1a7265c0a2` | Commit de main; las cinco implementaciones backend están fusionadas |
| DocuArchiCore.Abstractions | `d3208150e16bdebeeddbbb50b018fedd77f0fd65` | Commit de main; las cinco implementaciones backend están fusionadas |
| MiApp.DTOs | `64152dd99483d8a7721444a4d0e096e2646f5817` | Commit de main; las cinco implementaciones backend están fusionadas |
| MiApp.Models | `4f388c04bb117c6dd1cd2451fc6440203e90c247` | Commit de main; las cinco implementaciones backend están fusionadas |
| MiApp.Repository | `f7e7a56b75bf7567767c148bb1beaba1b4d1f01e` | Commit de main; las cinco implementaciones backend están fusionadas |
| MiApp.Services | `1ff5daad5e4b0c993a3c883afcc7a6ed8a2f9803` | Commit de main; las cinco implementaciones backend están fusionadas |

## Resultados observados

La reconstrucción oficial concluyó PASS en modo MANIFEST_INTEGRATION, con restore y build Release correctos. Las fuentes declaradas en los cinco alcances documentales se compararon entre el checkout revisado y el materializado: no hay diferencias; los SHA de merge conservan las implementaciones previamente aprobadas. Los 24 hashes code/test/result de ERR-01..08 mantienen su integridad. [Resumen, cabezas y equivalencia de fuentes](evidencias/integracion-candidata-core/validacion.json).

Se ejecutaron 206/206 pruebas, cero fallos y cero omitidas, usando el runner existente contra MySQL 5.1.37-community en una base sintética con propietario. El recorrido adicional de las 16 APIs realizó 64 solicitudes TCP con JWT de login real, seis comandos, lectura posterior y replay, denegaciones y observación SQL de eventos/estado. El fixture se eliminó y los hosts de prueba se detuvieron. No hubo mutaciones RBAC en docuarchi. [Pruebas y persistencia](evidencias/integracion-candidata-core/pruebas-mysql-http.json) y [recorrido por API](evidencias/integracion-candidata-core/e2e-http-por-api.json).

Un host aislado con los binarios Release del conjunto materializado respondió Swagger HTTP 200 en Production y 401 para RBAC sin token. El documento contiene 177 rutas; se verificaron los seis comandos, sus respuestas declaradas y ausencia de DELETE en RBAC. Las pruebas del fixture usan su compilación de pruebas y el mismo código fijado; no se presenta su configuración de build como una ejecución Release de tests. Las respuestas HTTP de pruebas sí se observan en Production.

## Reproducción y evidencia

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/jira-open/workspace-reconstruct.ps1 -RepoRoot <coordinador> -WorkspaceRoot <temporal-aislado> -ManifestPath <build-manifest.json> -NonInteractive -Output json
dotnet restore <API>/tests/DocuArchi.Api.Tests/DocuArchi.Api.Tests.csproj --configfile <Core>/NuGet.config
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/e2e-agent/run-scrum505-rbac-mysql.ps1 -PrivateConfigPath <perfil-privado> -MinimumTests 206 -RealLoginConfigPath <login-privado-del-host-aislado> -HostPrivateConfigPath <perfil-del-host>
```

Las credenciales permanecieron en perfiles privados temporales y se eliminaron de la carpeta de validación al terminar. No se modificaron los perfiles originales ni se usó el proceso primario para atribuirle un binario actualizado. Los reportes previos, incluido el cierre R13/OpenAPI y la evidencia visible autorizada, se conservan en sus rutas; esta ejecución tiene evidencia propia.

## Contratos, aprovisionamiento y límites

Se conservan seis comandos y las ampliaciones compatibles de R02/R06, con AppResponses, idempotencia durable, revisión de impacto y causas sanitizadas. [Contratos](05-Contratos-Api.md), [funciones](04-Funciones.md) y [traspaso ERR/LEG/DOC](TRASPASO-REPOS.md). El SQL manual de capacidades y su comprobación histórica permanecen en [validación visible](08-Validacion-Visible-Datos-Reales.md); esta reconstrucción no aprovisiona la base real, agrega columnas ni implementa eliminación física.

Quedan el CI de Core sobre este manifiesto, su merge y la entrega local final. El helper de entrega final exige que el SHA de Core sea ancestro del main remoto; ese receipt se acredita después de fusionar Core. Antes del merge se entregan esta validación del candidato y sus límites. No se declara el conjunto final mergeado, el despliegue productivo ni aceptación visual de React; artefacto, configuración, secretos, SQL y humo del ambiente destino requieren su comprobación propia.
