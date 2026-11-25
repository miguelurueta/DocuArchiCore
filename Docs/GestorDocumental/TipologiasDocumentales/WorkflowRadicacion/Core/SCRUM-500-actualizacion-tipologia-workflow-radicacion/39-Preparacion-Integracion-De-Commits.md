# Preparación de la integración por commits — SCRUM-500

Estado: cinco commits funcionales locales creados y compilados; integración coordinada 7.13 pendiente. No se hizo push ni publicación de PRs durante esta preparación. Continúa el [cierre E2E 38](38-Cobertura-E2E-Real-Acordada.md), sin repetir mutaciones de los documentos reales.

| Repositorio | Commit funcional local | Archivos | Compilación |
|---|---|---:|---|
| MiApp.DTOs | 9b24f259366c997f0264b80e5d87abf739bc29e5 | 2 | PASS |
| MiApp.Models | bdcaffebe88549756182dcd8cbf9bb7c964cd3e0 | 16 | PASS |
| MiApp.Repository | dc77938a2adeb4380d9248edf1cc80a3b54b4bb8 | 10 | PASS |
| MiApp.Services | 68f1b7c536ab182d718335691e819ef36e3e3c32 | 27 | PASS |
| DocuArchi.Api | dac6749e7ad6bb3551be0dd68d0fdfc0663c6484 | 6 | PASS |

[332](Evidencias/332-commits-funcionales-repositorios.json) registra bases, ramas, rutas exactas y hashes; [333](Evidencias/333-compilacion-commits-funcionales.json) conserva compilación/log por SHA. Solo se incluyeron las 61 fuentes productivas verificadas. Temporales, configuraciones privadas y cambios ajenos quedaron fuera del índice. El checkout API efectivo es el aislado que usaron las pruebas, no el principal del usuario.

La API aislada conserva sus ProjectReference normales y su compilación local usa el ajuste de referencias ya existente para esa ubicación. La reconstrucción coordinada debe colocar los siete repositorios con la topología hermana del catálogo y compilar sin ese ajuste. El coordinador requiere su propio commit funcional con pruebas, documentación, evidencias y herramientas de SCRUM-500; las exploraciones ajenas de listado de documentos deben quedar fuera.

## Validación prevista para 7.13

Se preparará un directorio de integración separado, con checkouts de los commits funcionales exactos del coordinador y las cinco capas, más el commit actual de Abstractions sin cambios del ticket. No se copiarán credenciales ni overrides del usuario. Se ejecutará workspace-reconstruct con restore, build y validación API reales del flujo nativo, sin DryRun ni omitir etapas. Se registrarán los SHA utilizados y los reportes propios del workspace.

Git normaliza finales de línea en estos repositorios. Cualquier conservación de bytes para validar documentación deberá demostrar que el blob Git normalizado coincide con el commit previsto y que no cambia el árbol funcional. La revisión por hash de fuentes continúa vigente sobre los archivos originales; no se confundirá una diferencia CRLF/LF con un cambio funcional ni se afirmará igualdad de bytes sin comprobarla.

La evidencia de integración local por commits previstos precede a la publicación. El manifiesto remoto de entrega final y los merges exigidos por el PR Plan se comprobarán en sus etapas correspondientes; esta preparación no los acredita. No generar un manifiesto desde baselines que omitan la implementación ni reutilizar reportes de otro SCRUM.

## Revisiones y publicación

La revisión arquitectónica global permanece pendiente hasta acreditar la composición y sus commits. Se conservan las revisiones semánticas LEG, ERR y la validación DOC por sus hashes actuales. Los traspasos deben citar [AGENTS.md](../../../../../../AGENTS.md), [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) y [DOC-01..08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), como indica [09](09-Traspaso-Repositorios.md). Los commits de esta tabla sustituyen a los baselines como versiones funcionales a revisar, sin afirmar merges o entrega.

El avance sigue en 49/52. No se modificaron almacenamiento, esquema de negocio, permisos o documentos reales en esta preparación. Gestión Respuesta y frontend conservan el alcance previamente acordado.
