# Publicación SCRUM-421 — bloqueo externo de CI

Fecha: 2026-10-19. El comando `opsxj:orchestrate:publish -- SCRUM-421 -NonInteractive` pasó los gates locales y publicó la primera dependencia real:

| Repositorio | Estado | Commit de implementación / PR |
|---|---|---|
| MiApp.Models | PR abierto; CI no inició por facturación/límite de cuenta | `a093b3358a8d4683ded2c57332e1574db6fc9ffe`; https://github.com/miguelurueta/MiApp.Models/pull/131 |
| MiApp.Repository | Commit local verificado; publicación pendiente de Models | `bc91825e32079046147adb4f2761b54866da8af4` |
| MiApp.Services | Commit local verificado; publicación pendiente de Models/Repository | `b3f0624f89d5dbda698f766ef11d11c9111439bc` |
| DocuArchiCore | PR coordinador actualizado; CI no inició por el mismo impedimento | https://github.com/miguelurueta/DocuArchiCore/pull/705 |
| DocuArchi.Api / MiApp.DTOs | Trazabilidad; sin PR vacío ni cambios funcionales SCRUM-421 | Composición y contrato verificados localmente |

Las ramas de Repository/Services se trasladaron sobre los squash merges ya integrados de SCRUM-419; comparación de árboles antes/después sin diferencias. Se evita volver a incluir esa implementación en SCRUM-421.

## Evidencia remota

- Models run `39271080636`, check `118123219828`: GitHub informa que el job no inició porque fallaron pagos recientes o debe incrementarse el límite de gasto de la cuenta.
- Core run `39271103170`, check `118123298017`, y tooling check `118123297393`: mismo mensaje de infraestructura. No se produjo un resultado de compilación/tests remotos.
- Evidencia consultada mediante `gh api repos/miguelurueta/<repo>/check-runs/<id>/annotations`; el estado es FAILURE del servicio, **no PASS ni un diagnóstico de fallo del código**.

Verificación local permanece: 433 aprobadas / 0 fallidas / 8 omitidas; 113 focales aprobadas; reconstrucción build/API PASS con advertencias documentadas. Detalle en `07-Pruebas.md`.

## Continuación

Restablecer GitHub Actions en Billing & plans y reejecutar los checks fallidos. Después revisar/integrar Models y continuar la publicación secuencial Repository → Services → coordinador conforme al plan. No se ejecutaron merges, no se cambiaron repositorios privados a públicos, no se omitieron gates ni se archivó el cambio. Las tareas 8.1/8.2 permanecen abiertas mientras falte publicar y entregar la secuencia completa.

`-Resume` es lectura remota y no publica ni integra por sí mismo. El orquestador inicial actualizó sync.md pero dejó las referencias de PR del JSON sin reconciliar; se registraron las referencias observadas de Models #131 y Core #705, sin inventar resultados de validación ni SHA de merge.

## Reanudación 2026-10-20: diagnóstico actual y prerrequisito

La reejecución de Models run `39271080636`, job `118641650166`, sí inició. Detect Build-Relevant Changes pasó; la reconstrucción falló en `workspace:doctor` antes de restore/build. El artefacto `multirepo-build-reports` contiene cinco errores `disallowed_project_reference`: el diagnóstico interpreta referencias con propiedades MSBuild como referencias de Core a sí mismo. El mensaje de facturación anterior pertenece a otro intento y no describe este fallo.

El workflow satélite obtiene Core desde `main`, mientras la corrección de doctor ya incluida en SCRUM-421 (`64186fd1`) espera la integración final del coordinador. Para separar este prerrequisito se publicó https://github.com/miguelurueta/DocuArchiCore/pull/707, commit `eb5a3431`, únicamente con `workspace-doctor.ps1` y sus pruebas. Verificación local: 10 pruebas aprobadas mediante `npm.cmd --prefix Tools/jira-open run opsxj:test-workspace-doctor`; `git diff --check` sin errores. Checks remotos pendientes al registrar esta actualización.

Siguiente paso: revisar e integrar #707 cuando sus checks pasen, reejecutar CI de Models #131 y continuar Models → Repository → Services → Core. No se acredita todavía compilación remota ni se cierran 8.1/8.2. La reanudación local también encontró cambios ajenos a SCRUM-421 en documentación de Expediente/Opsxj; se preservaron y el prerrequisito se preparó en un worktree aislado.

### Prerrequisito integrado y nuevo bloqueo de cuenta

El PR #707 se integró mediante squash como `37d0a91ea613dc4598b8eecc074301ab9edcce58`, después de aprobar sus cinco checks: detector, pruebas de tooling, validación de unidad inmutable, gate y resumen de CI.

Se reejecutaron los jobs fallidos del run de Models `39271080636`. El nuevo job `118655953287` terminó el 2026-10-20 a las 13:31:08 UTC sin ejecutar pasos. Su anotación indica que no inició debido a pagos recientes fallidos o a la necesidad de aumentar el límite de gasto de la cuenta. Este es un bloqueo de infraestructura observado en el nuevo intento, distinto del fallo de doctor del intento anterior.

Pendiente: restablecer GitHub Actions en la cuenta y reejecutar `gh run rerun 39271080636 --repo miguelurueta/MiApp.Models --failed`. No se acredita aún el build satélite con la corrección integrada; Models #131 permanece sin merge y Repository/Services siguen pendientes de publicación. Las tareas 8.1/8.2 permanecen abiertas.

### Ventana pública autorizada: resultado de compilación

El usuario autorizó utilizar el comando de visibilidad para ejecutar CI y mergear, devolviendo los repositorios a privados. Se cambió temporalmente Models a público con `repo-visibility.ps1` y se reejecutó el run `39271080636`. El job `118656911779` inició y aprobó reconstrucción del workspace y restore; falló en build con CS1503 en `MiApp.Services/Service/Workflow/Terminar/ConsultarTransicionesDisponiblesService.cs:92`: no puede convertir `int?` a `int`.

Diagnóstico: el workflow de Models reconstruye Core/main y los demás satélites/main, incorpora Models del PR y compila la solución completa. El cambio de `WorkflowPreviewSourceRow.FlowId` a nullable requiere el consumidor actualizado de SCRUM-421 en Services, aún pendiente de publicación por la secuencia. El plan declara `repo_build` en satélites y `full_reconstruct` en Core; el workflow satélite ejecuta una reconstrucción completa de una combinación intermedia. Debe resolverse esta incompatibilidad entre validación y composición antes del merge; no se considera este fallo un PASS ni se omitió el check.

Models fue restaurado a PRIVATE en `finally`. La revisión posterior confirmó Repository y Services privados y detectó Core público, que también se restauró mediante el comando de visibilidad. Los cuatro repositorios con implementación quedan privados. Models #131 sigue abierto; no se ejecutó merge con CI fallido ni se cerraron las tareas 8.1/8.2.

### Corrección del alcance de validación

Se alinearon los workflows de Models, Repository y Services con el `repo_build` aprobado: restore/build del proyecto satélite y sus dependencias transitivas. La ejecución manual con `run_tests=true` conserva restore/build de la solución completa antes de sus pruebas. Core mantiene su validación final de integración completa. No se modificó el contrato nullable ni se suprimió el error funcional mediante conversiones.

Verificación local: `dotnet build ../<Repo>/<Repo>.csproj --configuration Release --no-restore -warnaserror:MSB9008` pasó en los tres proyectos. Los tres YAML se analizaron correctamente y se comprobó que checkout precede al build y se conserva el paso manual de pruebas de solución.

Commits de la corrección de CI: Models `9019e50896eb615542a09b14f366e1c112829caf`, Repository `d4010cd9538a646d514cacdc1d65e3d57e0e09cf`, Services `03e36df52a14be93013faeabbd886d00cd515895`. La corrección se limita al workflow; los HEAD funcionales y las evidencias E2E previas conservan su alcance. La aprobación remota y los merges se registrarán después de observarlos.

### Satélites integrados

Los tres CI pasaron con el alcance corregido. Se integraron Models #131 (`56c478ed1e85985ab9fa48aff60ce1d569e196e1`, run `39433780159`), Repository #206 (`5e7b0e82991eb9eaa4404e84eba3de371628beb1`, run `39434790686`) y Services #317 (`2595497de368a49c47b80e203643540d412eb799`, run `39435440232`). Services devolvió un 502 durante la solicitud de merge; una consulta posterior confirmó MERGED y el SHA, sin repetir la operación.

Cada satélite volvió a PRIVATE tras su ventana de validación. Los PR de Repository y Services se publicaron mediante `opsxj:orchestrate:publish -AutoMerge`; los merges posteriores se condicionaron a CI aprobado y al SHA exacto validado. Los cambios locales ajenos fueron respaldados temporalmente y restaurados.

Core #705 dispone ahora de `build-manifest.json` propio, con los siete repositorios y los SHA integrados, y perfiles backend/docs/e2e-node/opsxj. La validación final completa permanece pendiente hasta observar su resultado remoto.

### Corrección de contratos documentales de integración

El run Core `39436916504` aprobó reconstrucción inmutable, preflight, build completo, OPSXJ, E2E Node y estructura documental; falló en un contrato documental de Instrumentos Archivísticos. Los diagramas de SCRUM-395/396 conservaban firmas anteriores a SCRUM-424.

Se actualizaron únicamente los diagramas y sus contratos para reflejar el área principal del usuario, sus áreas autorizadas y el parámetro de área al listar series. No se modificaron código de producto ni pruebas. La ejecución local de los doce grupos de contratos documentales aprobó 51/51 pruebas, sin omisiones. Se actualiza el snapshot del manifiesto para que CI reconstruya esta corrección; el resultado remoto sigue pendiente.
