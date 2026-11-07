# Verificación SCRUM-490

Estado: backend implementado en clones aislados y revisado localmente. Aprobación integral y publicación pendientes.

| Ejecución | Aprobadas | Fallidas | Omitidas | Evidencia |
|---|---:|---:|---:|---|
| Batería backend final | 278 | 0 | 1 | [Resultado por prueba](Evidencias/scrum490-backend-final.json) |
| Capturas HTTP Production adicionales | 14 | 0 | 0 | [Resultado](Evidencias/scrum490-capturas-http.json) |
| Regresión diagnóstica adicional | 9 | 0 | 0 | [Resultado](Evidencias/scrum490-diagnostico-regresion.json) |
| Límite transaccional/commit | 24 | 0 | 0 | [Resultado](Evidencias/scrum490-limite-commit.json) |

Las ejecuciones adicionales son verificaciones focales; no sumar sus conteos como cobertura única. La omitida es `RegistrarRadicacionEntranteServiceTests.PropietarioIntegracion_MysqlRealConservaActorRespuestaYRechazoSinFilas`: no dispone de su habilitación/configuración particular. No se cuenta como PASS. Los reportes TRX originales y sus SHA256 están referenciados en cada resultado; conservan los nombres y resultados ejecutados.

[Comandos, entorno y alcance](Evidencias/ejecuciones.json). El runner local suministró privadamente la conexión únicamente a los esquemas MySQL sintéticos propios del fixture. No publicar su valor. Los esquemas se crean/retiran por el fixture; la cardinalidad de alta/estado y catálogos 302/303 con igual clasificación se verificó antes de su disposición. No se crearon radicados operativos ni se adjuntaron documentos a datos operativos.

La prueba adicional de commit fallido comprueba que una proyección preparada no se devuelve como alta confirmada: respuesta fallida sin data, transacción sin commit confirmado y rollback intentado. No se simula pérdida de ACK ni se afirma que un rollback resuelva un commit incierto.

El ciclo sintético de repositorios comprobó alta → activo → envío a pendiente → toma → recuperación y catálogos distintos para claves concretas con igual clasificación. Se verificó modalidad 1 sin Q08/contexto RADICACION. Es una prueba de repositorios con BD real y esquema propio, separada de la E2E operativa y de las pruebas HTTP con dependencias simuladas.

Las pruebas HTTP ejecutan Kestrel con Environment=Production y leen el cuerpo serializado. Cubren las tres entradas, clave concreta, dirección entrante/saliente/no válida/nula, campos previos, soporte sin Workflow y tareas no inventadas. Los casos de diagnóstico cubren causa conocida/desconocida, resultado fallido sin excepción, causa secundaria de toma, correlación y marcadores sensibles después de prefijos largos. [Alta](Evidencias/http-alta-fixture-sintetico.json), [activo](Evidencias/http-activo-fixture-sintetico.json) y [toma](Evidencias/http-toma-fixture-sintetico.json) son cuerpos realmente capturados con datos sintéticos; no corresponden al mismo radicado operativo.

La reconstrucción final del workspace aislado obtuvo Build=PASS y ApiValidation=PASS, estado global WARN: guard advisory y doctor warning, Restore=SKIPPED. [Reporte completo](Evidencias/workspace-reconstruction-report.json). No convertir esas advertencias ni una compilación en aceptación funcional. LEG verificó 27 miembros sin hallazgos, con revisión semántica individual y excepciones de nombre compatibles: [revisión](Evidencias/code-readability-review.json), [resultado](Evidencias/code-readability-result.json).

DOC-01..08 valida localmente inventario, firmas, casos y cuatro diagramas de 388 símbolos en el alcance declarado. [Reporte estructural final](Evidencias/documentacion-local-final.json). No acredita fidelidad completa de comportamiento ni aceptación UI. ERR-01..08 tiene código/prueba/resultado/comando/hash en [architecture-review.json](../../../../../openspec/changes/scrum-490-be-01-corregir-el-contexto-documental-de/architecture-review.json); su estado integral permanece pending.

## E2E operativa pendiente

Se conservó [inventario local](Evidencias/e2e-inventory.json). Se reutilizarán autenticación/cliente y lecturas de verificación de Tools/e2e-agent; los runners SCRUM-485 se inspeccionaron como referencia, pero contienen referencias/actores/configuración particular y no se ejecutan como sustituto de SCRUM-490. El ciclo nuevo requiere un fixture explícito: cuenta sin activo, plantilla/trámite de modalidad 2/3 y un documento propio autorizado. Antes de POST incierto, reconciliar intención con BD; no repetir alta ni liberar activos ajenos. El arnés operativo y su ejecución siguen pendientes hasta concretar el fixture y sus efectos autorizados. No se ha ejecutado UI FE-01.

Esta autorización está exigida por el prompt del ticket: «Antes de mutaciones E2E, obtener autorización del usuario para fixture/efectos y verificar disponibilidad del activo». Véase [design.md](../../../../../openspec/changes/scrum-490-be-01-corregir-el-contexto-documental-de/design.md). La autorización para continuar implementación no se registra como aceptación de un fixture operativo concreto.

## Integración pendiente

[Manifiesto de fuentes y checkouts](Evidencias/fuentes-y-checkouts.json) contiene commits/base/archivos/hash. Las ramas originales se consultaron sin modificar; se comparan los estados inicial/final del índice/árbol y la ausencia de actividad HEAD durante la tarea según reflog, sin atribuir comparación de bytes que no se capturaron al inicio. Los cambios funcionales están guardados en cuatro commits locales, sin push. El plan bootstrap aún declara esos satélites como traceability_only: reconciliar por el flujo soportado antes de publicar, preservando identidad y PR coordinador existente. No usar ForceIncompleteTasks ni un PASS fabricado para avanzar.

Los cuatro [parches de implementación](Evidencias/Parches) se conservan junto con los commits/hash para que los cambios sean revisables y recuperables sin depender de las carpetas temporales. Aplicarlos sólo sobre las bases indicadas del manifiesto; la compilación y las pruebas descritas usaron los clones aislados.
