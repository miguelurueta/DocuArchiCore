# Entrega backend y publicación — SCRUM-490

Captura de GitHub: 2026-11-08T02:18:35.040Z. Los cuatro PRs funcionales quedaron integrados en el orden autorizado, con el SHA esperado y sus checks aprobados. La integración final de Core se valida después de consolidar este documento; consultar el estado vigente de [Core #761](https://github.com/miguelurueta/DocuArchiCore/pull/761).

| Repositorio | PR integrado | Commit de merge | CI remoto |
|---|---|---|---|
| MiApp.DTOs | [#204](https://github.com/miguelurueta/MiApp.DTOs/pull/204) | e954ae77480ea308e302566c3bd25538b05ec545 | [PASS](https://github.com/miguelurueta/MiApp.DTOs/actions/runs/42435214623) |
| MiApp.Repository | [#220](https://github.com/miguelurueta/MiApp.Repository/pull/220) | bd0747f1ab29bd1ffa511ffee79d723974fb982a | [PASS](https://github.com/miguelurueta/MiApp.Repository/actions/runs/42436318223) |
| MiApp.Services | [#331](https://github.com/miguelurueta/MiApp.Services/pull/331) | 77395d2f05ac932acfca26b2d3911f79e6ebfc91 | [PASS](https://github.com/miguelurueta/MiApp.Services/actions/runs/42436933190) |
| DocuArchi.Api | [#258](https://github.com/miguelurueta/DocuArchi.Api/pull/258) | 6c4789063f68fcabf0cd359adf3123dace3ae57d | [PASS](https://github.com/miguelurueta/DocuArchi.Api/actions/runs/42437416555) |

[Observaciones verificadas y límites](Evidencias/ConciliacionPlan/publicacion-satelites-verificada.json). El CI de los satélites acredita reconstrucción, restore y build; **Test backend solution quedó skipped** por la configuración existente. No se presenta como ejecución remota de la regresión funcional. DTOs tuvo un fallo inicial de SDK, corregido en el workflow existente con global-json-file; no se agregaron jobs ni se desactivaron controles. Las DLL temporales se excluyeron del PR antes de integrar. [Conciliación y diagnóstico](09-Conciliacion-Plan-Publicacion.md).

## Pruebas funcionales ejecutadas localmente

Regresión final: **280 aprobadas, cero fallidas y una omitida**, [resultado real](Evidencias/scrum490-backend-final-corregido.json). La omitida requiere su fixture MySQL específico y no se cuenta como aprobada. Las fuentes C# de los commits integrados conservan los hashes de esas pruebas; el cambio posterior de DTOs afecta únicamente al SDK de CI. Los resultados históricos permanecen ligados a sus commits originales.

E2E inicial autorizada: un caso, 48 comprobaciones y 13 HTTP 200, [cuerpos y resultado](07-E2E-Operativa-Real.md). Matriz adicional: **ocho casos, 140 comprobaciones, 32 peticiones funcionales**, [resultados uno a uno](08-Matriz-E2E-Operativa.md). Sólo fixtures propios autorizados; se conservaron documentos, relaciones y estados. No se repitieron altas ni se mutó el radicado ajeno 2600466700143 para publicar.

DOC estructural y LEG se volvieron a ejecutar al adoptar el plan. LEG: 28 miembros, sin hallazgos. Las evidencias ERR-01..08 acreditan HTTP serializado en Production, compatibilidad, causa, sanitización y correlación; el gate oficial pasó sin ForceIncompleteTasks ni desactivar revisiones. DOC no certifica por sí solo comportamiento completo.

## Contrato y resultado real de API

Las tres entradas documentales entregan ContextoDocumental con la FK concreta y dirección persistida. [Contrato](05-Contratos-Api.md). En la captura GET de la API corregida aislada del radicado 2600466700143 se obtuvo HTTP 200, IdEstadoRadicado=314, IdRadicado=1036, IdTipoTramite=298 y TipoPlantillaTramite=RADICACION ENTRANTE. Tipologías V2 con esos parámetros devolvió HTTP 200 y 15 opciones. La captura previa de IIS devolvía clasificación 1 y omitía dirección. [Campos seleccionados, fechas y hashes de los cuerpos originales](Evidencias/ConciliacionPlan/comparacion-api-radicado-143.json). Estas son capturas previas conservadas, no una nueva petición ni una captura Network del navegador.

## Límites y continuidad

No se ejecutó despliegue en IIS en este flujo. Integrar código en main no acredita actualización de sus binarios. No hay aceptación UI React ni PASS atribuido a una ejecución frontend interrumpida por el usuario. FE-01 conserva su alcance de normalización y precedencia del contexto; [traspaso](06-Documento-Tecnico-Frontend.md). La modalidad Workflow directo no requiere un contexto RADICACION ficticio.

Los índices, archivos, HEAD y ramas originales se conservaron al preparar los worktrees. Se actualizaron referencias remotas y se añadieron las ramas/worktrees del cambio, sin reemplazar el trabajo local ajeno. Se conservan el bootstrap original, la autorización explícita de su corrección, la identidad del cambio y el flowRunId. El estado de merge final de Core y el archivo del cambio se registran por el flujo oficial.

## Manifiesto de integración de Core

La ejecución previa de Core [42437425614](https://github.com/miguelurueta/DocuArchiCore/actions/runs/42437425614) reconstruyó un snapshot histórico (functionalSha 3dbfd004a0bfffce0d3d8f034fe30e69b1ba9ff9) al faltar un build-manifest.json propio de SCRUM-490. Compiló el backend y pasó 14 contratos de documentación de Email, pero falló al compilar el proyecto de pruebas completo con dependencias antiguas que no contenían tipos Workflow ya presentes en las fuentes revisadas. No se atribuye ese fallo al contrato de Radicación ni se declara PASS de esa ejecución.

Se incorpora un manifiesto propio con los cuatro commits de merge verificados, Models/Abstractions de contexto y un commit funcional del coordinador, conservando el plan fallido como evidencia. Se valida contrato, alcance, alcanzabilidad remota y combinación de fuentes; el CI del nuevo encabezado debe pasar antes del merge de Core. No se modifica ni se omite ninguna prueba para resolver este desajuste.
