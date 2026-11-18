# Pruebas — SCRUM-495

Estado: pruebas controladas ejecutadas; E2E real y aceptación completa pendientes de sus reportes propios. No se ejecutó E2E visual ni se cambió React. No Docker, nuevos documentos, reparación de históricos o seeds.

Matriz focal: 67 pruebas de SugerenciasRadicadosHttpProductionTests, SugerenciasRadicadosRepositoryTests y SugerenciasRadicadosComposicionTests. Incluye serialización HTTP Production con controller/servicio/DI reales y dependencias controladas, binding/tipos/rangos/null, selección, contexto, fecha civil, página/hasMore, catálogo, causas conocidas/desconocidas/nulas, liberación/log secundario y sanitización con sensibles tras 4000 caracteres. Repository verifica SQL parametrizado/aislamiento/orden/límite, referencia cruzada, esquema, cancelación y cero llamadas de escritura. Swagger y composición DI fueron generados/resueltos, no sólo inspeccionados textualmente.

Regresión focal: 225 pruebas de resolución compartida, selector y contratos de Consulta Previa/copia/acciones. Comandos y TRX vigentes: Evidencias/pruebas-controladas.json al consolidar la evidencia; logs privados bajo .tmp/scrum495-pruebas-cierre y .tmp/scrum495-regresiones. Se conserva la ejecución fallida de OpenAPI anterior a la corrección de las anotaciones; no se presenta como PASS.

E2E real prevista/runner: Tools/e2e-agent/run-scrum495-autocomplete-real.cjs --live --current-test-db, previa entrega local development verificada. Login real, host Production propio, datos MySQL existentes, oráculo SQL independiente, ida al detalle actual, literales/páginas/repetición y snapshots de documentos/índice/relaciones/configuración/contadores. No es el host controlado ni un JWT simulado. EXPLAIN usa SQL capturado del repositorio/motor con dos caracteres; registrar coste y duración HTTP sin inferir escalabilidad de LIMIT.

Preflight de sólo lectura encontró plantillas 67/69, 948 entradas/436 salidas, cuatro consecutivos duplicados en entrantes y marca default saliente 0. No se corrigieron durante la lectura. El caso exitoso real saliente requiere resolver la configuración con autorización específica; ver Plan-Ajuste-Saliente.md. Casos faltantes no se dan por aprobados. Los reportes reales se conservarán separados de los controlados, con hashes y commits del conjunto, limpieza del host y sin respuestas privadas en documentación pública.

[Matriz de aceptación](Plan-E2E.md). Evidencia histórica de otros SCRUM es antecedente, no prueba nueva. DOC local sólo acredita consistencia estructural del alcance documentado.
