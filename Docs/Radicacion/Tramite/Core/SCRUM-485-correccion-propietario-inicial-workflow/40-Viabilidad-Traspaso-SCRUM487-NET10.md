# Viabilidad del traspaso local de SCRUM-487 al entorno principal .NET10

Actualización posterior: el usuario autorizó continuar y [la integración principal y el envío0128se completaron](../../../../Workflow/Terminar/Core/SCRUM-487-envio-inicial-radicacion-manual/11-Integracion-Principal-Y-Flujo-0128.md),conHTTP200. Las secciones siguientes conservan la revisión previa de viabilidad, anterior a aplicar los cambios.

Fecha: 2026-11-05. Alcance solicitado: revisar por qué la versión probada no está en la API principal y determinar cómo trasladarla. Revisión de solo lectura y `git apply --check`; no se aplicaron parches productivos, copiaron assemblies, compilaron proyectos, reiniciaron hosts ni ejecutaron nuevos POST.

## Resultado

No se identificó una incompatibilidad de .NET10 que impida incorporar la corrección localmente. El motivo del503 de la última prueba es que el arnés lanzó el conjunto principal de assemblies, que no contiene los cambios aislados487, como se documentó en [39 — procedencia de versiones](39-Rectificacion-Version-Probada-SCRUM487.md). La corrección no se propaga automáticamente entre worktrees.

Se contrastaron los `.csproj`, los `ProjectReference`, los manifests del host compilado y las diferencias productivas de cada checkout. Resultado:

| Frontera | Comprobación |
|---|---|
| TargetFramework de API/Services | net10.0 en ambos worktrees |
| DocuArchi.Api.runtimeconfig.json | Contenido JSON equivalente en ambos, Microsoft.NETCore.App y Microsoft.AspNetCore.App10.0.0 |
| DocuArchi.Api.deps.json | Mismo conjunto de bibliotecas/versiones; no hay claves exclusivas de una versión |
| Código productivo487 | 14 archivos entre cuatro repositorios, incluido un archivo nuevo de Repository |
| Base de los archivos afectados | La carpeta principal conserva la base original de esos cambios al normalizar CRLF/LF; no hay cambios funcionales ajenos sobre esos mismos archivos |
| Aplicabilidad de los parches | Cuatro `git apply --check --recount` con salida0, sin aplicar cambios |

La igualdad de nombres/versiones del manifest no implica igualdad de contenido de las DLL. Los hashes muestran que las cuatro assemblies sí son diferentes entre principal y487. Tampoco `apply --check` prueba compilación ni regresión: prueba aplicabilidad textual sobre el estado inspeccionado.

## Qué debe integrarse

| Repositorio | Archivos productivos | Responsabilidad |
|---|---:|---|
| DocuArchi.Api | 1 | Registrar IWorkflowRadicacionManualContextRepository y su implementación en la extensión DI existente |
| MiApp.Services | 3 | Preparar contexto inicial manual, coordinarlo con ejecución/topología y conservar diagnóstico |
| MiApp.Repository | 8 | Leer contexto DA/WF, revalidarlo dentro de la transacción y ampliar el contrato de topología/persistencia |
| MiApp.Models | 2 | Transportar contexto confiable y causas tipadas internas |

La lista exacta por archivo y sus hashes están en la evidencia. El código Services corregido depende del nuevo contrato de Repository y del contexto de Models. Por ello la sustitución de solo MiApp.Services.dll no completa la corrección. El registro DI del host también forma parte del cambio.

Los cambios locales actuales de SCRUM-485 sobre alta, fechas, expediente, relacionados y toma están en otros archivos; deben conservarse. Sustituir carpetas/repositorios completos con los del worktree487 descartaría ese trabajo del productor. Integrar únicamente el delta487 compatible y los tests/documentación propios de487; no acumular su documentación de implementación en la carpeta485.

## Cómo debe llegar al host principal

Los ProjectReference de `../DocuArchi.Api/DocuArchi.Api.csproj` apuntan a los repositorios hermanos inmediatos `../MiApp.Services`, `../MiApp.Repository`, `../MiApp.Models`, DTOs y Abstractions. No apuntan a `.tmp/scrum487-workspaces/`. Compilar la API principal con las fuentes actuales vuelve a construir el comportamiento anterior; copiar DLL sin integrar fuentes dejaría esa divergencia reproducible en el siguiente build.

Secuencia de integración local revisada: incorporar el delta completo487 preservando485; trasladar sus pruebas y documentación al checkout correspondiente manteniendo separación por SCRUM; compilar la API desde ese conjunto coherente; ejecutar pruebas focales/HTTP y regresión del alta/terminación; arrancar/reiniciar el host correcto verificando hashes; reconsultar política/preview y ejecutar la E2E del flujo0128 con la intención/idempotencia y reconciliación apropiadas. No presentar esta secuencia como ejecutada.

Para probar la versión aislada no hace falta copiarla a la principal: se puede arrancar explícitamente la API del worktree487 con todas sus dependencias. El arnés anterior de487 hizo precisamente eso para0126. La aceptación de ese caso Ruta Normal no certifica todavía el caso Flujo22/conector258 del radicado0128.

Los pendientes de487 —otras variantes E2E y revisión integral— condicionan su cierre/publicación; no constituyen una prohibición técnica de probar o integrar localmente. No se exige publicar o mergear como requisito para una validación local. Esta revisión no ejecuta ni autoriza publicación/merge.

## Evidencia

[Comprobación de integración local](Evidencias/viabilidad-integracion-local487.json): inventario de14archivos, hashes planeados, bases compatibles, resultado por repositorio del chequeo de parches y comparación de manifests. Generada mediante `.tmp/comprobar-traspaso487.py`. Los parches de comprobación están en `.tmp/`, no aplicados. No se modificó código productivo por este análisis.
