# Integración compatible y paquete QA — SCRUM-485

La continuación de 20.5 produjo un candidato local conjunto SCRUM-485 + SCRUM-487. Complementa la [revisión incremental de 485](48-Revision-Incremental-Y-Preparacion-Publicacion.md) y enlaza la [versión del consumidor 487](../../../../Workflow/Terminar/Core/SCRUM-487-envio-inicial-radicacion-manual/19-Version-Compatible-Con-SCRUM-485.md). No cierra la aceptación funcional ni levanta la detención de publicación.

## Versión comprobada

Se preservó el workspace de validación de 485 y se construyó una segunda copia en `.tmp/s485int-1793966973998`. Los commits del productor son antecedentes de los commits compatibles del consumidor. Se conservaron separados los cambios y parches de cada SCRUM, sin cambiar ramas o índices de los repositorios originales.

| Repositorio | HEAD del candidato local |
|---|---|
| MiApp.Repository | `060a241f7e77debe51193ec74377040dfc73a59c` |
| MiApp.Services | `aeca41ffa75c3c13eb49e2669a4a946d1d029269` |
| DocuArchi.Api | `b6b7be2f209a8e4f0aa0294f85235b2720cd18fd` |
| MiApp.Models | `eee0650a541f57a3604080aa9bb057eb12630a84` |
| DocuArchiCore, pruebas | `a248a898bc514653c5c0e6563e628612adfd5f6c` |

DTOs y Abstractions conservan sus HEAD originales. El coordinador del candidato contiene commits de pruebas; el paquete documental vigente permanece en este checkout y debe incorporarse antes de la publicación formal. Las fuentes efectivas están limpias en los clones. La comparación de 140 entradas de inventario y pruebas conserva hashes del código probado y distingue los cambios CRLF/LF introducidos por el segundo checkout; no hay diferencias de texto normalizado frente a las fuentes primarias.

Se excluyeron el diagnóstico temporal de `RadicationCompletionPolicyController`, la configuración local de la API y React. Su trabajo externo sigue atribuido a la confirmación del usuario, sin ejecución de navegador por este coordinador.

## Comprobaciones

| Comprobación | Resultado |
|---|---|
| Restore locked de solución y proyecto de pruebas | Aprobados con NuGet.config |
| Solución Release | Cero errores; advertencias conservadas |
| Suite conjunta Workflow y Radicación | 842 aprobadas, cero fallos, una omitida; 843 resultados |
| Integración Workflow MySQL | 31 aprobadas, cero fallos u omisiones |
| Total de estas dos ejecuciones con filtros separados | 873 aprobadas, cero fallos, una omitida |
| LEG del diff conjunto | 133 miembros, cero hallazgos |
| Publicación Release y empaquetado canónico | Aprobados; `doctor` sin fallos |

La omisión requiere Docker y se identifica en el TRX. Se excluyeron integración antigua de propietario y SQL Server físico. MySQL utilizó exclusivamente fixtures propios, con conexión privada en memoria. No se crearon nuevas altas de negocio. Los binarios de pruebas y dependencias se reconstruyeron después de fijar los commits del consumidor; la publicación utilizó esos productos Release con `--no-build --no-restore`.

Comandos exactos, resultados, omisión, hashes fuente, referencias y límites: [informe conjunto](Evidencias/rq28-integracion-compatible.json). No se suman estas pruebas a las anteriores como casos únicos ni se declara completa la matriz global de SCRUM-487.

La comprobación DOC conserva separados el contexto primario y el candidato: la validación primaria de 485 mantiene sus referencias originales; para el candidato se copiaron las referencias necesarias desde el paquete y el runtime local hacia los clones. Se preservaron contratos de revisión específicos de ese contexto, con los mismos inventarios documentados y digests nuevos de referencias. Los informes del [candidato485](Evidencias/rq28-documentacion-candidato-compatible.json) y del [consumidor487](../../../../Workflow/Terminar/Core/SCRUM-487-envio-inicial-radicacion-manual/Evidencias/compatibilidad485-documentacion-candidato.json) acreditan correspondencia estructural únicamente. No se convierte una exportación de inventario en PASS ni se altera el contrato primario para ocultar la referencia ausente de 487.

## Entrega local para QA

Carpeta completa:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\.tmp\s485int-1793966973998\paquete-qa
```

Contiene los 160 archivos del [manifiesto con hashes](Evidencias/rq28-paquete-qa-manifest.json). Se generó con `dotnet publish` Release y `publish-package` desde la publicación resultante, siguiendo la [guía canónica de IIS](../../../../Publicacion/IIS-DocuArchiApi.md). [Resultado de doctor](Evidencias/rq28-paquete-qa-doctor.log).

Entregar y copiar la carpeta completa al entorno de pruebas. Antes de arrancar, configurar los placeholders `__SET_IN_IIS__` de conexiones, JWT y rutas mediante la configuración de QA descrita en la guía. El paquete excluye `appsettings.Development.json` y sanea los campos previstos por la herramienta; no contiene las conexiones privadas usadas en las pruebas. Para probar política y cierre de soporte sin respuesta, habilitar en ese entorno `FeatureFlags__RADICACION_TERMINATION_POLICY=true`, como en el [caso autorizado anterior](24-Implementacion-Soporte-Sin-Solicitud-Respuesta.md). No se modificó una configuración persistida de IIS.

La primera invocación directa de la herramienta fue rechazada por la política de firma de scripts; se ejecutó después con el comando `powershell -NoProfile -ExecutionPolicy Bypass -File` documentado en la guía. El destino nuevo se verificó dentro del workspace aislado y se exigió que no existiera. No se ejecutó `prepare`, se detuvieron sitios ni se desplegó en IIS.

## Continuación pendiente

La procedencia del consumidor ya está fijada localmente y probada junto al productor. Falta su adopción en las ramas y PRs reales, con la versión compatible completa. API y Models tienen cambios productivos propios de SCRUM-487: la clasificación `traceability_only` del plan de 485 describe únicamente 485 y no permite omitir esas dependencias al publicar la combinación.

Antes de 10.5 deben quedar satisfechos 20.5, la aceptación funcional de QA, revisión final y evidencia del contexto real de publicación. No se reutiliza la evidencia cacheada de SCRUM-451. Progreso: 156/159; pendientes 20.5, 10.5 y 10.6. No hubo push, merge o escritura Jira. Las tareas globales 4.3 y 4.5 de SCRUM-487 permanecen abiertas.
