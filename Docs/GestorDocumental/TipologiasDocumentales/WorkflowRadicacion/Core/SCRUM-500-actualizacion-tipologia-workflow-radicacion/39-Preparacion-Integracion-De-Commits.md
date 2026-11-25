# Preparación de la integración por commits — SCRUM-500

Estado: integración funcional de los commits comprobada; tarea 7.13 cerrada con revisión arquitectónica vinculada al snapshot funcional. No se hizo push ni publicación de PRs durante esta preparación. Continúa el [cierre E2E 38](38-Cobertura-E2E-Real-Acordada.md), sin repetir mutaciones de los documentos reales.

| Repositorio | Commit funcional local | Archivos | Compilación |
|---|---|---:|---|
| MiApp.DTOs | 9b24f259366c997f0264b80e5d87abf739bc29e5 | 2 | PASS |
| MiApp.Models | bdcaffebe88549756182dcd8cbf9bb7c964cd3e0 | 16 | PASS |
| MiApp.Repository | dc77938a2adeb4380d9248edf1cc80a3b54b4bb8 | 10 | PASS |
| MiApp.Services | 68f1b7c536ab182d718335691e819ef36e3e3c32 | 27 | PASS |
| DocuArchi.Api | dac6749e7ad6bb3551be0dd68d0fdfc0663c6484 | 6 | PASS |

[332](Evidencias/332-commits-funcionales-repositorios.json) registra bases, ramas, rutas exactas y hashes; [333](Evidencias/333-compilacion-commits-funcionales.json) conserva compilación/log por SHA. Solo se incluyeron las 61 fuentes productivas verificadas. Temporales, configuraciones privadas y cambios ajenos quedaron fuera del índice. El checkout API efectivo es el aislado que usaron las pruebas, no el principal del usuario.

La API aislada conserva sus ProjectReference normales y su compilación local usa el ajuste de referencias ya existente para esa ubicación. La reconstrucción coordinada debe colocar los siete repositorios con la topología hermana del catálogo y compilar sin ese ajuste. El coordinador requiere su propio commit funcional con pruebas, documentación, evidencias y herramientas de SCRUM-500; las exploraciones ajenas de listado de documentos deben quedar fuera.

## Validación ejecutada para 7.13

Se materializaron los siete commits en un workspace aislado: coordinador `dc950f726b7dd02100e3501e21648153937ecf14`, las cinco capas de la tabla y Abstractions `d3208150e16bdebeeddbbb50b018fedd77f0fd65`. [336](Evidencias/336-workspace-integracion-commits-materializados.json) conserva la topología. La reconstrucción aislada [337](Evidencias/337-reconstruccion-workspace-local.json) compiló, pero rechazó el arranque porque la política exige entregar la API al checkout primario. No se eludió ese control.

Git normaliza finales de línea en estos repositorios. Cualquier conservación de bytes para validar documentación deberá demostrar que el blob Git normalizado coincide con el commit previsto y que no cambia el árbol funcional. La revisión por hash de fuentes continúa vigente sobre los archivos originales; no se confundirá una diferencia CRLF/LF con un cambio funcional ni se afirmará igualdad de bytes sin comprobarla.

La evidencia de integración local por commits previstos precede a la publicación. El manifiesto remoto de entrega final y los merges exigidos por el PR Plan se comprobarán en sus etapas correspondientes; esta preparación no los acredita. No generar un manifiesto desde baselines que omitan la implementación ni reutilizar reportes de otro SCRUM.

## Revisiones y publicación

La revisión arquitectónica global registra los siete commits funcionales y las evidencias de composición en `architecture-review.json`; su SHA debe mantenerse vigente antes de publicar. Se conservan las revisiones semánticas LEG, ERR y la validación DOC por sus hashes actuales. Los traspasos deben citar [AGENTS.md](../../../../../../AGENTS.md), [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) y [DOC-01..08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), como indica [09](09-Traspaso-Repositorios.md). Los commits de esta tabla sustituyen a los baselines como versiones funcionales a revisar, sin afirmar merges o entrega.

El avance pasa a 50/52; publicación y cierre tras merges siguen pendientes. No se modificaron almacenamiento, esquema de negocio, permisos o documentos reales en esta preparación. Gestión Respuesta y frontend conservan el alcance previamente acordado.

## Resultados y recuperación de la entrega

La entrega de desarrollo nativa [342](Evidencias/342-entrega-local-desarrollo.json) quedó `verified`: siete commits materializados y compilación completa correcta. [344](Evidencias/344-preservacion-entrega-local.json) confirma nueve archivos del usuario controlados por hash y las 61 fuentes vigentes. Los dos intentos interrumpidos, los respaldos y la reanudación del diario sin modificar controles están registrados en [346](Evidencias/346-incidentes-entrega-local-desarrollo.json). Se excluyeron únicamente cachés DLL generadas mediante `.git/info/exclude` local; [341](Evidencias/341-higiene-local-cache-referencias.json) acredita 888 archivos conservados, sin borrar archivos ni modificar commits. No se afirma una causa raíz definitiva de las excepciones ocultadas por el wrapper.

La reconstrucción nativa desde primarios [343](Evidencias/343-reconstruccion-nativa-primarios.json), runId `a113dcd16f7645c59bc187ee50114c68`, terminó sin errores: bootstrap con restore real, build PASS y API/Swagger PASS; host detenido. El campo superior `restore` aparece SKIPPED porque el recorrido legacy ejecuta restore dentro de bootstrap, donde `skipped=false` y `exitCode=0`; no se omitió por parámetro. El resultado global conserva WARN de higiene, guard y doctor. El build también conserva advertencias de paquetes preexistentes; no constituyen una corrección de esas dependencias.

Sobre los commits del workspace aislado, sin overrides de referencias, [339](Evidencias/339-pruebas-commits-integracion.json) registra 345/345 pruebas del módulo y [340](Evidencias/340-pruebas-commits-integracion.json) 97/97 de compatibilidad, con cero fallos u omisiones. Usan MySQL desechable y no repiten E2E sobre documentos reales. [345](Evidencias/345-leg-commits-integrados.json) verifica los 230 miembros LEG sin hallazgos. Las variantes reales no ejecutadas conservan los límites del documento 38.

Los commits posteriores del coordinador que incorporen estas evidencias deberán mantener los controles de publicación vigentes. La entrega de desarrollo y esta reconstrucción local no acreditan merges, manifiesto remoto ni cierre de Jira.
