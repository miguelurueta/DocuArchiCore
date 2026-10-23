# Prueba de planificación contra Jira real

Fecha: 2026-10-23. Solo consultas a Jira; ninguna llamada apply, creación o actualización remota.

Fuente: `Docs/Architecture/GestionRespuesta/AgenteContext/ContextoHistorico/Prompts/01-alcance-arquitectura-consultas-admin-contexto-historico.md`. Ticket previamente documentado: SCRUM-456. Destino de planificación: proyecto SCRUM, tipo 10003, sprint 1888, responsable Miguel Angel Urueta Miranda.

| Prueba | Resultado real |
|---|---|
| Revisión backend automática del prompt | Aprobada sin blockers/major |
| Primera consulta de metadatos | Falló: el endpoint createmeta devuelve la colección `fields`, no `values` |
| Corrección y repetición de plan | Aprobada: permisos, campos, responsable y sprint resueltos contra Jira |
| Reconocimiento de publicación anterior | El comando no tiene mapping ni etiqueta de identidad para el ticket publicado con scripts anteriores; propone create |
| `update SCRUM-456 <prompt> --project SCRUM` | Bloqueado por tamaño: conservar la descripción anterior y anexar el nuevo bloque administrado supera el límite conservador de 32767 caracteres |
| Suite local tras corregir adaptador y fixture | 30/30 PASS |

Se corrigió `jira-batch-repository.cjs` para pedir `fields` al paginador de createmeta y se corrigió la respuesta simulada de su prueba. El diagnóstico de paginación ahora identifica endpoint y colección faltante sin mostrar cuerpos ni credenciales.

El plan de creación obtenido fue `e73b2b74-6940-40ff-9166-5c71ef71ac8b`. Como SCRUM-456 ya representa ese prompt, **no debe aplicarse**. Se conservó exclusivamente como evidencia local renombrándolo a `.opsxj/jira-batch/e73b2b74-6940-40ff-9166-5c71ef71ac8b.diagnostic-only.json`; no está disponible para apply mediante el nombre esperado de plan.

Conclusión: la planificación de creación funciona contra este Jira tras la corrección. La adopción de este ticket antiguo no está resuelta: hace falta una migración explícita que identifique y sustituya solamente el prompt previamente publicado, conserve el contrato común y texto manual, y establezca el mapping sin duplicar contenido. No se implementó ni ejecutó una sustitución automática del contenido histórico. La publicación end-to-end sigue sin probarse en vivo.

## Identificación de contenido actual de SCRUM-456

Consulta GET posterior solicitada por el usuario: `updated=2026-10-23T06:25:56.406-0500`. Se comparó la descripción actual con `be-01-payload.json`, el manifiesto de publicación y ambos archivos fuente. La descripción completa coincide estructuralmente con el payload publicado (hash canónico ADF); no hay cambios adicionales de descripción respecto de esa publicación. No se consultaron comentarios separados del ticket.

| Nodos ADF (índice desde cero) | Contenido confirmado | Tratamiento para una futura adopción |
|---|---|---|
| 0 | Introducción y coordinación con SCRUM-450/453, 443, 442 y 361–364; 377 caracteres | Conservar |
| 1 | Ruta del prompt BE-01 y SHA256 publicado | Incorporar como referencia del bloque administrado; actualizar hash cuando cambie el prompt |
| 2–3 | Prompt BE-01 completo, dividido en dos codeBlock; 14558 caracteres | Administrar únicamente este contenido, sin volver a anexarlo |
| 4 | Ruta y SHA256 del contrato común | Conservar |
| 5 | Contrato-Administracion-Historica-Nucleo-OCR.md completo; 10111 caracteres | Conservar fuera del bloque del prompt |

El prompt concatenado y el contrato coinciden con sus fuentes actuales normalizando saltos CRLF/LF; además, los hashes SHA256 de ambos archivos coinciden exactamente con el manifiesto original. El segundo codeBlock, que empieza con ERR-04, **es continuación del prompt**, no un anexo independiente de la norma de errores.

La descripción serializada actual tiene 26321 caracteres. No contiene marcadores `OPSXJ-MANAGED-BEGIN`. Por tanto, este ticket puede reconocerse de manera verificable por la ruta, hash publicado y comparación completa de sus bloques. En este caso no hace falta cambiar el texto del prompt: la futura adopción debe delimitarlo y registrar su identidad/mapping, conservando introducción y contrato. Debe recalcular tamaño, comparar snapshot antes de escribir y verificar después. Esta identificación no implementa ni ejecuta esa adopción.

Evidencia local: `.tmp/scrum456-current-readonly.json` y `.tmp/scrum456-content-identification.json`. El resultado se limita a SCRUM-456; no presupone que los demás tickets tengan exactamente esta estructura.

## Adopción explícita implementada y planificada

Después de la identificación y con autorización para continuar, se implementó `--adopt-existing`. Comando real ejecutado:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:jira-batch -- update SCRUM-456 "Docs/Architecture/GestionRespuesta/AgenteContext/ContextoHistorico/Prompts/01-alcance-arquitectura-consultas-admin-contexto-historico.md" --project SCRUM --adopt-existing
```

Resultado: plan `bd09d474-991f-4cf7-aac6-b430bf93ea0f`, acción `adopt-existing`, ticket `SCRUM-456`, rango original 1–3 (referencia y ambos bloques del prompt). Introducción y contrato quedan fuera del rango y se conservan. Descripción propuesta: **27029 caracteres**, inferior al límite conservador de 32767. Hash de fuente publicado validado: `525f234214399a23e23c8e61ce45c30858be44020a51ff5067ffd69adb33e8f8`.

El plan se guarda en `.opsxj/jira-batch/bd09d474-991f-4cf7-aac6-b430bf93ea0f.plan.json`; incluye snapshot completo, hash del rango y hashes de los nodos preservados. La limitación anterior de duplicación por append queda resuelta para este caso de adopción verificable. No se ejecutó apply ni se creó mapping para el ticket. Un apply posterior volverá a validar fuente y snapshot remoto antes de escribir.

## Aplicación autorizada y verificada

Tras la instrucción posterior del usuario de continuar, se ejecutó `apply bd09d474-991f-4cf7-aac6-b430bf93ea0f` y después `verify` para el mismo plan contra Jira real. Ambos finalizaron con código 0: `verified: true` y `ok: true, differences: []` respectivamente.

Se compararon snapshots GET inmediatamente anterior y posterior. La descripción final coincide con el ADF planificado; los hashes de introducción y contrato conservados coinciden con el plan. No cambió ninguno de los campos consultados: resumen, etiquetas, estado, responsable, sprint, vínculos, campo de comentarios devuelto por Jira, proyecto ni tipo. Se confirmó mapping local hacia SCRUM-456, hash del bloque y journal `confirmed`.

Resultado: descripción de 27029 caracteres, siete nodos ADF; `updated=2026-10-23T09:30:00.699-0500`. El prompt está vinculado al comando y puede actualizarse mediante update normal. No se crearon tickets ni se adoptaron otros tickets. Esta prueba acredita la adopción/actualización de SCRUM-456, no una creación en lote en producción.

Evidencia local: `.tmp/scrum456-before-adoption.json`, `.tmp/scrum456-after-adoption.json`, `.tmp/scrum456-adoption-verification.json`. Verificador ejecutado: `node .tmp/verify-scrum456-adoption.cjs` (PASS).
