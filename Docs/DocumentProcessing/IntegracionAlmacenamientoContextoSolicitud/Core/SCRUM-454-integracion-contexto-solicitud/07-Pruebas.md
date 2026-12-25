# Plan de pruebas y evidencia inicial

Estado: E2E454 no ejecutado; no se trasladan como PASS de esta conexión los resultados históricos de433/434/435/453.

## Inventario local ejecutado

Comando inicial: npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope "contexto solicitud OCR almacenamiento" --format json. La búsqueda conjunta devolvió cero coincidencias. Se repitió por ticket433/434/453 y se completó con inspección de archivos; conservar los reportes en Evidencias/Inventario-E2E/. No interpretar una coincidencia como ejecución.

Reutilización: run-scrum433-worker-live.cjs (worker/seguimiento); run-scrum433-invalidaciones-reversibles.cjs (revocación/desvinculación/restitución); run-scrum434-existing-results.cjs y src/scrum435PreparedHttpChecks.cjs (HTTP/oráculo/tablas); run-scrum453-live.cjs y almacenamiento451/452 (productor común). Extender entradas/observaciones y no copiar otro framework.

## Aceptación exigida

| Caso | Entrada que debe ser real | Resultado exigido |
|---|---|---|
| Admisión inicial | Operación del productor existente sobre contexto autorizado | Evento durable → worker → índice → HTTP; no llamada directa del runner al indexador como sustituto |
| Reinicio | Evento persistido; interrupción antes/después del físico o del índice | Recuperación desde otra instancia, conjunto confirmado y replay idempotente |
| OCR/Office | Documentos reales existentes y sus perfiles/resultados | Fragmentos/páginas/hash/versiones del núcleo; sin segundo extractor |
| Dos solicitudes+búsqueda | Mismo documento/version autorizado en ambos contextos | Misma extracción y fragmentos, asociaciones independientes |
| Mezcla de disponibilidad | Listo junto a pendiente/excluido/fallido | Cobertura parcial coherente y cero nuevos jobs desde HTTP |
| Permiso/vínculo/archivo | Revocación/desvinculación/reemplazo autorizados y restituibles | Sin evidencia retirada ni restauración por evento viejo |
| Contrato de errores | Falla conocida/desconocida y compensación en Production | HTTP/envelope compatibles, causa preservada, diagnóstico limpio y logs correlacionados |

Conservar comandos, JSON de entrada/salida, parámetros y consultas SQL, tablas antes/después, conteos de jobs y hashes de archivos. Separar regresión con dobles, integración DB y E2E vivo. No usar JWT sintético ni declarar PASS por ejemplo o compilación. El usuario aplica SQL de esquema si el inventario demuestra que falta.
