# Pruebas de aceptación — SCRUM-494

Agente oficial: `Tools/e2e-agent/`. [Informe agregado](Evidencias/aceptacion-e2e.json) y [detalle histórico](05-Pruebas.md). Entorno real: API completa Production, login/JWT real y MySQL local existente; sin Docker ni JWT sustituto. Credenciales, nombres y respuestas completas quedan privadas.

| Nivel / comando | Casos y esperado | Resultado y evidencia |
|---|---|---|
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File .tmp/scrum494-probar.ps1` | Repositorio/servicio, contrato HTTP Production, causa, sanitización, cancelación y regresión del componente | 163/163, cero omitidas; [controladas](Evidencias/pruebas-controladas.json). Fixtures/dobles aquí no se etiquetan como históricos reales. |
| `node Tools/e2e-agent/run-scrum494-copiar-datos-real.cjs --live --current-test-db --with-form-metadata` | Cinco documentos existentes, agrega/remplaza, colisiones de dominios, ausencia y cuatro negativos HTTP | 14/14, almacenamiento idéntico; [HTTP inicial](Evidencias/e2e-http-real.json). |
| `node Tools/e2e-agent/run-scrum494-copiar-datos-real.cjs --live --current-test-db --additional-existing` | Tres documentos existentes de tabla saliente: identidad/índice/tabla correctos, textos preservados, sugerir sin referencias por mapeo no acreditado | 6/6 y SQL idéntico; [salientes](Evidencias/e2e-http-real-salientes.json). |
| `node Tools/e2e-agent/run-scrum494-copiar-datos-real.cjs --live --current-test-db --owned-fixture` | Alcance aprobado: documento 5/plantilla 67 e índice 7, interno inactivo 178 y externo 7; luego IDs cero sólo en fila propia; ambos modos | 4/4 HTTP 200; referencia externa válida conservada, interna inactiva omitida, cero IDs en sugerir sin referencias; [fixture](Evidencias/e2e-http-real-fixture-minimo.json). |

El alcance propio ejecutó dos INSERT, un UPDATE sólo al documento nuevo y dos DELETE por identidad completa. El preview ejecutó cero escrituras. Snapshots completos antes/después de cada fase prueban lectura; la comparación final acredita limpieza y ámbito ajeno/configuración/catálogos/AUTO_INCREMENT idénticos. Host propio detenido y puerto cerrado. [Limpieza](Evidencias/limpieza-fixture-minimo.json). Un intento anterior se detuvo antes del seed por el límite de stdout del lector; [registro](Evidencias/intentos-fixture-minimo.json).

El puente de consumidor usa las respuestas y metadata reales con normalizador/adaptador/request originales de React en lectura: 10 casos, cero altas enviadas, fuentes intactas; [evidencia](Evidencias/puente-consumidor-real.json). No se ejecutó interacción visual del navegador porque corresponde al prompt FE-04 separado y no hay autorización de implementación React. Se inducen fallos de proveedor y corrupción/configuración en pruebas controladas, evitando alterar metadatos compartidos de MySQL.

La versión completa de la preparación/compilación y cada resultado conserva siete commits, hashes de DLL y comandos. CI remota y entrega posterior al merge no se sustituyen por estas pruebas locales.
