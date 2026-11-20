# Reconciliacion del workspace backend

Fecha UTC: 2026-11-20T16:46:53.358039+00:00

La ubicacion activa es la carpeta principal DocuArchiCore y sus repositorios hermanos. Las copias aisladas se conservan como historico, no como lugar activo de SCRUM-248.

| Repositorio | Rama | HEAD verificado |
|---|---|---|
| DocuArchiCore | scrum-248-comunicacion-certicamara-email-service | 95642552baad21d9d769aad19568a8635cf8e432 |
| MiApp.Services | main | a34517ad3b5513878ddd06713b5a597e8de62465 |
| MiApp.Repository | main | c67b7f15dbaaea4d948a38465c511a97ad83aa4f |
| MiApp.Models | main | ede0679275325b07ac94b05639323bfd1fb7166f |
| MiApp.DTOs | main | 7db250c3b093b08c340d863a7a2db25ac60ec5f1 |
| DocuArchi.Api | main | c51c35f1150f73f97d57d55f43302f8b52701392 |
| DocuArchiCore.Abstractions | main | d3208150e16bdebeeddbbb50b018fedd77f0fd65 |

## Trabajo preservado

Se respaldaron 100 archivos modificados y 461 archivos nuevos de siete repositorios. Los archivos nuevos se apartaron individualmente; los modificados tienen copia y parche binario. Los commits anteriores siguen disponibles en referencias locales safety/pre-reconcile-*. No se descartaron las copias aisladas.

Los 11 archivos del avance SCRUM-248 se trasladaron a este checkout, incluidas las 11/41 tareas completas y la evidencia inicial. El contenido de la primera inspeccion en refinement.md e implementation-start.json es historico: sus HEAD corresponden a la composicion aislada anterior; esta tabla identifica la composicion principal actual.

Las diferencias antiguas quedaron separadas para revision, no aprobadas ni publicadas por esta reconciliacion. No reintroducir automaticamente configuracion versionada antigua: sus originales estan respaldados. Los perfiles privados ignorados se mantienen; no se inicio API/Worker ni se enviaron correos.

main local del coordinador se actualizo a origin/main conservando su referencia anterior. La rama SCRUM-248 conserva su commit remoto inicial y sus avances locales; no se fusiono ni publico ningun cambio remoto.

## Respaldo y recuperacion

Respaldo local (fuera de Git): .local/r/reconciliation/apply-20261120-162929/. Contiene plan.json, copias files/, parches working.patch/index.patch por repositorio y originales apartados en original-untracked/. Incluye configuracion privada: no publicar el respaldo.

Antes de recuperar un archivo, comparar su copia con la version actual y aplicarlo en una rama de recuperacion separada. No aplicar los parches completos encima de main/SCRUM-248: contienen versiones historicas y configuracion local.

Compilacion y pruebas se registran en validation.json del respaldo y TestResults/scrum248-reconciled/workspace-reconciled.trx. La validacion de workspace no acredita envio Certimail ni resuelve contrato/DDL pendientes.

## Resultado verificado

Solucion DocuArchiCore.sln compilada con --no-restore: exit code 0, 0 errores; se conservaron advertencias de compilacion/dependencias existentes. Regresion focal: 80 aprobadas, 0 fallidas, 0 omitidas. Respaldo: 561 copias y 461 originales apartados verificados por SHA256. No se hizo push, merge remoto ni modificacion de Jira.
