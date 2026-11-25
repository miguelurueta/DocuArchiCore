# Cobertura de la matriz E2E real acordada — SCRUM-500

Se cierran las tareas **6.14 y 6.15** por los casos reales supervisados y las lecturas independientes indicadas abajo. El cierre corresponde al plan [14](14-E2E-Real-Supervisado.md) y a sus variantes explícitas; no declara ejecución de todas las combinaciones o ramas posibles de la API. La prueba positiva entre clasificaciones que faltaba se completa en [37](37-Caso-Real-Workflow-Cambio-Serie-15398.md); el negativo RA se completó en [36](36-Preparacion-E2E-Radicacion-Sin-Permiso-Carolina.md).

| Caso | Variante observada | HTTP | Informe | Resultado / verificación |
|---|---|---|---|---|
| REAL-WF-01 | Selección de otra serie/subserie | 200 | [informe](37-Caso-Real-Workflow-Cambio-Serie-15398.md) | [323](Evidencias/323-e2e-real-workflow-cruce-15398-resultado.json) / [324](Evidencias/324-e2e-real-workflow-cruce-15398-verificacion.json) |
| REAL-WF-02 | Misma selección, sin auditoría adicional | 200 | [informe](19-Caso-Real-Workflow-Misma-Tipologia-19263.md) | [196](Evidencias/196-e2e-real-workflow-misma-factura-resultado.json) / [197](Evidencias/197-e2e-real-workflow-misma-factura-verificacion.json) |
| REAL-WF-03 | Variante sin permiso WF | 403 | [informe](21-Caso-Real-Workflow-Sin-Permiso-19263.md) | [211](Evidencias/211-e2e-real-workflow-sin-permiso-resultado.json) / [212](Evidencias/212-e2e-real-workflow-sin-permiso-verificacion.json) |
| REAL-RA-01 | Documento sin expediente | 200 | [informe](15-Caso-Real-RA-16281.md) | [157](Evidencias/157-e2e-real-ra-16281-resultado.json) / [158](Evidencias/158-e2e-real-ra-16281-verificacion-independiente.json) |
| REAL-RA-EXP-01 | Adicional RA con expediente | 200 | [informe](16-Caso-Real-RA-19263-Con-Expediente.md) | [167](Evidencias/167-e2e-real-ra-19263-expediente-resultado.json) / [168](Evidencias/168-e2e-real-ra-19263-expediente-verificacion.json) |
| REAL-RA-02 | Variante null rechazado por política obligatoria | 409 | [informe](23-Caso-Real-Retirada-Prohibida-16281.md) | [226](Evidencias/226-e2e-real-retirada-prohibida-resultado.json) / [227](Evidencias/227-e2e-real-retirada-prohibida-verificacion.json) |
| REAL-RA-03-NOOP | Misma selección RA | 200 | [informe](20-Caso-Real-Radicacion-Misma-Tipologia-16281.md) | [202](Evidencias/202-e2e-real-radicacion-misma-factura-resultado.json) / [203](Evidencias/203-e2e-real-radicacion-misma-factura-verificacion.json) |
| REAL-RA-03-PERMISO | WF presente no concede RA | 403 | [informe](36-Preparacion-E2E-Radicacion-Sin-Permiso-Carolina.md) | [311](Evidencias/311-e2e-real-radicacion-sin-permiso-carolina-resultado.json) / [312](Evidencias/312-e2e-real-radicacion-sin-permiso-carolina-verificacion.json) |
| REAL-COM-01 | Variante documento inexistente | 404 | [informe](22-Caso-Real-Documento-Inexistente-Contabil.md) | [218](Evidencias/218-e2e-real-documento-inexistente-resultado.json) / [219](Evidencias/219-e2e-real-documento-inexistente-verificacion.json) |
| REAL-COM-02-CIERRE | Estado temporal autorizado y restaurado | 409 | [informe](24-E2E-Estados-Temporales-Cierre-Y-Firma-19263.md) | [235](Evidencias/235-e2e-real-expediente-cerrado-resultado.json) / [236](Evidencias/236-e2e-real-expediente-cerrado-verificacion.json) |
| REAL-COM-02-FLAG | Flag de firma temporal autorizado y restaurado | 409 | [informe](24-E2E-Estados-Temporales-Cierre-Y-Firma-19263.md) | [242](Evidencias/242-e2e-real-documento-firmado-resultado.json) / [243](Evidencias/243-e2e-real-documento-firmado-verificacion.json) |

## Criterio de cierre

Workflow tiene selección autorizada entre clasificaciones, misma selección sin nuevas auditorías y rechazo sin permiso de módulo. La misma selección de Workflow se ejecutó después del positivo del documento 19263 y conserva su evidencia propia; no se repite el PATCH de 15398 para fabricar otra aceptación. Las tareas seleccionada/no seleccionada tienen evidencia en los casos positivos 19263 y 15398 respectivamente. Radicación tiene selección sin expediente, selección adicional con expediente, null rechazado por configuración obligatoria, misma selección y permiso independiente de WF. Los casos comunes acreditan documento inexistente y bloqueos por expediente cerrado/flags de firma; las transiciones temporales fueron expresamente autorizadas y restauradas, como verifica 246.

El plan 14 permite en REAL-RA-02 registrar rechazo si la política obliga tipología; REAL-COM-01 plantea documento o inventario inexistente y REAL-WF-03 falta de permiso o tarea ajena. Se identifica la variante efectivamente ejecutada. No se transforman esas alternativas en supuestos PASS de ramas que no se probaron. Ningún fixture Kestrel/MySQL desechable se usa como E2E real.

## Fuentes y vigencia

Entre las 60 fuentes del checkpoint histórico 151 y las 61 actuales de 278, **58 archivos conservan hash**. Las diferencias son dos archivos de la frontera HTTP del PATCH y el nuevo enlazador de su parámetro; DTOs, Models, Services y Repository conservan las fuentes de comportamiento correspondientes a los casos reales anteriores. La corrección de causa JSON se verificó en 275/276/277 (25 focales, 97 compatibles y 345 del módulo, con solapamiento declarado) y los casos actuales 311/323 vuelven a ejecutar login y HTTP reales con las fuentes vigentes. No se afirma haber repetido las pruebas históricas con los binarios actuales.

La revisión de matriz no aprueba commits finales todavía inexistentes ni sustituye la reconstrucción/integración 7.13. LEG/ERR/DOC y la revisión arquitectónica global conservan sus alcances; esta última sigue pendiente.

## Variantes sin ejecución real

- No retirada exitosa con política permisiva: la variante acordada admite rechazo si obliga tipología.
- No E2E de documento existente sin inventario: REAL-COM-01 se acredita en su variante de documento inexistente.
- No certificado criptográfico vigente con flags cero: se acreditaron bloqueo por flags y expediente cerrado autorizado.
- No aislamiento real de propietario ajeno con permiso WF concedido: REAL-WF-03 se acredita sin permiso WF.
- No fallos destructivos ni recuperación por caída sobre datos reales; la evidencia de recuperación/concurrencia continúa siendo automatizada y desechable.

Se conservan como límites de cobertura, sin fabricar datos, cambiar permisos por cuenta propia, agregar documentos o mutar almacenamiento para ampliarla. Las pruebas automatizadas por requisito siguen documentadas en 05/25 y no se reclasifican como E2E reales.

El avance pasa a **49/52**. Permanecen **7.13** (integración de commits finales), **8.10** (publicación) y **8.11** (entrega/archivo tras merges). No se publicó, mergeó o cerró Jira en este cierre de pruebas.
