# Verificación SCRUM-490

Estado: backend, regresión y E2E autorizada ejecutados; plan conciliado y cuatro PRs funcionales integrados. [Entrega y CI real](10-Entrega-Backend-Y-Publicacion.md).

| Ejecución | Aprobadas | Fallidas | Omitidas | Evidencia |
|---|---:|---:|---:|---|
| Batería backend final | 278 | 0 | 1 | [Resultado por prueba](Evidencias/scrum490-backend-final.json) |
| Capturas HTTP Production adicionales | 14 | 0 | 0 | [Resultado](Evidencias/scrum490-capturas-http.json) |
| Regresión diagnóstica adicional | 9 | 0 | 0 | [Resultado](Evidencias/scrum490-diagnostico-regresion.json) |
| Límite transaccional/commit | 24 | 0 | 0 | [Resultado](Evidencias/scrum490-limite-commit.json) |

Las ejecuciones adicionales son verificaciones focales; no sumar sus conteos como cobertura única. La omitida es `RegistrarRadicacionEntranteServiceTests.PropietarioIntegracion_MysqlRealConservaActorRespuestaYRechazoSinFilas`: no dispone de su habilitación/configuración particular. No se cuenta como PASS. Los reportes TRX originales y sus SHA256 están referenciados en cada resultado; conservan los nombres y resultados ejecutados.

[Comandos, entorno y alcance](Evidencias/ejecuciones.json). El runner local suministró privadamente la conexión únicamente a los esquemas MySQL sintéticos propios del fixture. No publicar su valor. Los esquemas se crean/retiran por el fixture; la cardinalidad de alta/estado y catálogos 302/303 con igual clasificación se verificó antes de su disposición. Esa batería sintética no creó registros operativos. Posteriormente se ejecutó el ciclo operativo autorizado descrito en 07-E2E-Operativa-Real.md.

La prueba adicional de commit fallido comprueba que una proyección preparada no se devuelve como alta confirmada: respuesta fallida sin data, transacción sin commit confirmado y rollback intentado. No se simula pérdida de ACK ni se afirma que un rollback resuelva un commit incierto.

El ciclo sintético de repositorios comprobó alta → activo → envío a pendiente → toma → recuperación y catálogos distintos para claves concretas con igual clasificación. Se verificó modalidad 1 sin Q08/contexto RADICACION. Es una prueba de repositorios con BD real y esquema propio, separada de la E2E operativa y de las pruebas HTTP con dependencias simuladas.

Las pruebas HTTP ejecutan Kestrel con Environment=Production y leen el cuerpo serializado. Cubren las tres entradas, clave concreta, dirección entrante/saliente/no válida/nula, campos previos, soporte sin Workflow y tareas no inventadas. Los casos de diagnóstico cubren causa conocida/desconocida, resultado fallido sin excepción, causa secundaria de toma, correlación y marcadores sensibles después de prefijos largos. [Alta](Evidencias/http-alta-fixture-sintetico.json), [activo](Evidencias/http-activo-fixture-sintetico.json) y [toma](Evidencias/http-toma-fixture-sintetico.json) son cuerpos realmente capturados con datos sintéticos; no corresponden al mismo radicado operativo.

La reconstrucción final del workspace aislado obtuvo Build=PASS y ApiValidation=PASS, estado global WARN: guard advisory y doctor warning, Restore=SKIPPED. [Reporte completo](Evidencias/workspace-reconstruction-report.json). No convertir esas advertencias ni una compilación en aceptación funcional. La revisión LEG inicial verificó 27 miembros sin hallazgos, con revisión semántica individual y excepciones de nombre compatibles: [revisión](Evidencias/code-readability-review.json), [resultado](Evidencias/code-readability-result.json).

DOC-01..08 valida localmente inventario, firmas, casos y cuatro diagramas de 388 símbolos en el alcance declarado. [Reporte estructural final](Evidencias/documentacion-local-final.json). No acredita fidelidad completa de comportamiento ni aceptación UI. ERR-01..08 tiene código/prueba/resultado/comando/hash en [architecture-review.json](../../../../../openspec/changes/archive/2026-11-07-scrum-490-be-01-corregir-el-contexto-documental-de/architecture-review.json); la revisión inicial quedó pendiente por el bootstrap; la revisión final enlazada está aprobada y conserva ese antecedente.

## E2E operativa ejecutada con autorización

El usuario autorizó crear el radicado y documento propios y exigió resultado/salida real de API. Se comprobó cuenta sin activo y se ejecutó alta → catálogo → upload/almacenamiento → pendiente → toma → recuperación. Resultado: un test aprobado, 48 comprobaciones aprobadas y 13 respuestas HTTP 200. Radicado 2600456700139, estado 311, tarea 1124, documento CORRESPO/10061 e inventario 23326; registros conservados y estado final 0. No se ejecutó UI React.

[Salida real de API y resultado operativo](07-E2E-Operativa-Real.md). [Comando, commits e incidencias previas al alta](Evidencias/E2E/ejecucion-y-fuentes.json). Los cuerpos HTTP se conservaron exactamente como fueron recibidos, con SHA256 y metadatos de transporte. No son las muestras de dependencias simuladas de la sección anterior. Al cierre de esa ejecución inicial estaba activo el fixture propio; la matriz posterior lo conservó en pendiente. Ese dato es histórico y no declara el activo actual de la cuenta. No repetir el test completo para obtener capturas.

## Integración y trazabilidad

[Manifiesto de fuentes y checkouts](Evidencias/fuentes-y-checkouts.json) contiene commits/base/archivos/hash. Las ramas originales se consultaron sin modificar; se comparan los estados inicial/final del índice/árbol y la ausencia de actividad HEAD durante la tarea según reflog, sin atribuir comparación de bytes que no se capturaron al inicio. Los cuatro cambios funcionales se publicaron e integraron con sus checks aprobados; los SHAs y PRs reales están en 10-Entrega-Backend-Y-Publicacion.md. El usuario autorizó corregir la declaración inicial y se adoptó el plan de dependencias, conservando identidad, bootstrap y PR coordinador existente. Los cuatro worktrees administrados coinciden con los commits/hash revisados y conservan los checkouts originales. Véase 09-Conciliacion-Plan-Publicacion.md; publicación satélite completada y Core pendiente de su integración final al registrar la entrega. No usar ForceIncompleteTasks ni un PASS fabricado para avanzar.

Los cuatro [parches de implementación](Evidencias/Parches) se conservan junto con los commits/hash para que los cambios sean revisables y recuperables sin depender de las carpetas temporales. Aplicarlos sólo sobre las bases indicadas del manifiesto; la compilación y las pruebas descritas usaron los clones aislados.

## Matriz operativa y regresión posterior

[Resultados uno a uno y respuestas reales](08-Matriz-E2E-Operativa.md): 8 casos, 140 comprobaciones, 32 peticiones funcionales. Se detectó y corrigió focalmente el contrato del rechazo de flujo sin inicio. Regresión final posterior: 280 aprobadas, 0 fallidas y 1 omitida; LEG final 28 miembros y DOC final sobre 389 símbolos. Los cuerpos y resultados anteriores quedan conservados como historia. No se ejecutó UI React.

Services final está en el manifiesto actualizado; [parche acumulado final](Evidencias/Parches/MiApp.Services-final.patch) y [delta de la corrección](Evidencias/Parches/MiApp.Services-flujo-sin-inicio.patch). Los cuatro parches iniciales siguen representando la entrega previa.
