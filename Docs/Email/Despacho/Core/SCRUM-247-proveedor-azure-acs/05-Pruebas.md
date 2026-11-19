# Pruebas y resultados locales

Ejecutadas en los checkouts preparados de SCRUM-247, sin modificar datos DA/WF ni enviar correos externos.

| Comprobacion | Resultado observado |
|---|---|
| Build solucion Release | 0 errores; 570 advertencias existentes de la solucion/dependencias. |
| Focal ACS/remitente/adjuntos/diagnostico | 68 pruebas correctas; adicionalmente dos exportaciones estructurales, que no se cuentan como aprobacion documental. |
| Revision LEG -Verify | 16 miembros afectados revisados; cero hallazgos. |
| Regresion MySQL desechable | 311 correctas, 2 omitidas, 0 fallos. MySQL desechable; no envia correos externos. |
| Validacion documental del delta | 97 simbolos; cuatro diagramas Mermaid y un esquema TXT con 17 referencias exactas. Validacion final local y reporte por hashes. |
| Prueba de mutaciones de documentacion SCRUM-247 | 9 correctas: nominal, ausencia, sintaxis, simbolo, propietario, parametros, retorno, dependencia y firma de texto. |
| Regresion de herramientas documentales existentes | 37 correctas, sin omisiones. |

El fallo historico de SCRUM-245 se corrigio con autorizacion explicita del usuario: el diagrama de proveedores ahora referencia el mapper y los metodos actuales, con inventario de 645 simbolos. Los nueve diagramas de SCRUM-246 permanecen intactos. Las dos pruebas omitidas son EnviarCorreo_EndpointReal_PropagaTrazabilidad y VerifyPersistedSenderAndNoDuplicateOutbox, que requieren API/base viva; no se cuentan como ejecutadas.

Pruebas nuevas: InvalidPersistedContentIsRejectedBeforeSdk, InvalidLocalLimitsNeverInvokeSdk, MappingPreservesEachBodyBoundaryRecipientsAndAttachmentBytes, RemoteExceptionIdentityAndHttpStatusArePreservedWithoutRetries, LinkedTimeoutCancelsTheSingleSdkCallWithoutCancellingItsCaller, CallerCancellationStopsBeforeSdkInvocation, MissingAcceptedOperationIdRemainsAnUnknownOutcome, ActivityAndLogsExposeControlledMetadataWithoutRawErrorOrBody, PassiveHealthDistinguishesDisabledInvalidAndRemoteNotChecked, ModularDiUsesTheRegisteredMapperAndRetainsPublishedConstructor y ParallelSendsDoNotShareMutableMessageContent. Son pruebas de SDK simulado y DI, no de entrega real.

## Comandos desde la raiz de DocuArchiCore preparado

```powershell
dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --configuration Release --no-restore --filter FullyQualifiedName~Scrum247AzureProviderTests
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tests/EmailRepository.Tests/Run-LocalMySql.ps1 -MySqlBin "<ruta local mysql/bin>"
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-247 --format json
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/documentation-tests/prepare-scrum247-references.ps1
npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath Docs/Email/Despacho/Core/SCRUM-247-proveedor-azure-acs/documentation-local.json -Refresh
node --test Tools/documentation-tests/validate-scrum247-local.test.mjs
```

Para el build completo se uso un alias temporal R: a la composicion preparada, por rutas largas de documentos historicos en Windows; dotnet build R:\DocuArchiCore\DocuArchiCore.sln --configuration Release --no-restore -p:UseSharedCompilation=false. No se excluyen archivos ni se modifica el registro. Desactivar el compilador compartido evita que un servidor previo no vea el alias del proceso.

Las referencias semanticas son DLL locales de la composicion compilada y ASP.NET 10. prepare-scrum247-references.ps1 las copia a ubicaciones locales, no descarga dependencias ni aprueba documentacion. Si cambia una DLL o fuente, el sourceDigest exige nuevo contraste; exportar no equivale a PASS.

Inventario E2E: local_read_only, specificCoverageFound=false. Se eligieron pruebas locales de contenido, cancelacion, concurrencia y regresion del Worker. No se ejecuta login ni envio remoto no declarado. La prueba documental demuestra correspondencia estructural, no comportamiento completo ni cobertura total. No se agregan tareas a CI.
