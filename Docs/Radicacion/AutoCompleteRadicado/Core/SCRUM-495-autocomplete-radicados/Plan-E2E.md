# Plan de aceptación — SCRUM-495

Estado: ejecución real de entrada/salida aprobada con 30 casos en [el reporte posterior al ajuste autorizado](Evidencias/e2e-real-entrada-salida.json), y cambio de usuario aprobado con cinco casos en [8.5](Evidencias/contexto-real-8.5.json). BE-02 y la matriz de aceptación por frontera están completos. La revisión global, publicación y entrega final se acreditan por separado.

Frontera real: login vigente → API completa del nuevo endpoint → servicio/repository/resolver compartido → MySQL local existente. Usar host propio en puerto libre y cerrarlo al finalizar; no reemplazar servicios/BD por dobles en la evidencia etiquetada real. Credenciales y tokens permanecen locales; publicar sólo capturas sanitizadas y hashes/commits/comandos reproducibles sin secretos. No arrancar Docker ni editar React.

Primero inventariar runners `Tools/e2e-agent/run-scrum492-consulta-previa-real.cjs`, `run-scrum494-copiar-datos-real.cjs` y mecanismos de login/consulta de sólo lectura existentes; no ejecutarlos indiscriminadamente porque pueden contener casos de escritura. Crear runner específico del nuevo endpoint y oráculo SQL independiente. Buscar datos actuales entrante/saliente y fuentes de contexto por lectura. Ninguna autorización antigua de fixtures habilita seed nuevo: si falta candidato, registrar cobertura pendiente y preparar autorización específica antes de escribir.

| Prueba de exploración | Verificación | Frontera y evidencia exigida |
|---|---|---|
| BE-01 | Usuario con habilitación equivalente a Consulta Previa | HTTP autenticado real; sin política nueva |
| BE-02 | Cambio de usuario o contexto sin reutilizar la sesión anterior | Login real A→B→A, fuente/oráculo y actor correlacionado; misma empresa, alias y documentos permitidos según la habilitación existente. Ver [runner de 8.5](E2E-8.5-Cambio-Contexto.md). Controlado sólo suplementario. |
| BE-03 | Texto vacío/espacios/1 y máximo 60 | HTTP real y binding Production controlado |
| BE-04 | Límites 1/20, rechazo 0/21/null/fracción | HTTP y comparación de cantidad con oráculo |
| BE-05 | Coincide inicio/medio/final | Datos reales cuando existan y casos controlados identificados |
| BE-06 | Ceros iniciales, %, _, escape literales | Comparación SQL independiente; casos ausentes reales siguen identificados |
| BE-07 | 0/limite/limite+1 y orden/hasMore | API real con oráculo de identidades válidas |
| BE-08 | Casing, ocho campos, null, tipos/fecha/meta | Captura HTTP serializada Production |
| BE-09 | Independencia de filtro Consulta Previa | Evidencia de configuración actual; no deshabilitar en base compartida para probar |
| BE-10 | Dos tablas y detalle correcto | Entrante/saliente reales más casos controlados acotados |
| BE-14 | Ausente/ambigua/IDs cruzados | HTTP controlado con origen/error verificable; sin corromper datos compartidos |
| BE-15 | Repetición sin DML ni consumo de consecutivos | Snapshot independiente antes/después, no sólo inspección del SQL |
| BE-16 | Contexto y asunto largo sin truncar | Campos contra documento real y escritor/mapping acreditado |
| BE-17 | Tabla propia/compartida filtra selección | Real si existe configuración; esquema controlado separado si no hay candidato |
| FE-03 | Request de consumidor coincide con endpoint nuevo | Contrato/puente de consumidor en lectura; ejecución visual fuera de este ticket |
| FE-13 | Transporte no llama query/autocomplete de campos | Comprobación del puente disponible en lectura; tráfico real del navegador sólo si integración externa existe |

Matriz adicional obligatoria: única activa válida por dirección, ausente, default inactiva, activa sin default y dos activas con una/ambas default; esquema incompatible; 400/404/409/500/503 del catálogo. Inducir configuraciones dañadas/indisponibilidad en HTTP controlado, nunca modificando configuración de usuarios reales. No excluir estos escenarios por la regulación de una activa: son pruebas de rechazo.

Errores: causas conocidas/desconocidas y resultado fallido sin excepción, secundaria de dispose cuando aplique, sensibilidad al inicio y tras el límite de truncado, HTTP/log seguro con requestId coincidente en Production. Comparar contratos previos de detalle/alta/acciones/copia. No sustituir esta evidencia por prompt-review/build.

Rendimiento: medir EXPLAIN y tiempos repetidos de contiene de dos caracteres con cardinalidad/índices/proveedor y volumen representativos; documentar criterio y resultado observado antes de aceptar. LIMIT sólo acota salida. No agregar índices/DDL por este plan ni afirmar soporte ejecutado sobre proveedores no probados.

Cada resultado indica `real_api_database`, `controlled_http`, `consumer_contract` o `visual_browser`, estado, caso, comando, hashes/HEAD, alcance y motivo de omisión. Una muestra real no cubre por sí sola todos los escenarios controlados; un caso controlado no se presenta como real. La E2E visual React está fuera de implementación; si el puente no está integrado, registrar su pendiente externo sin afirmar PASS de navegador. Cualquier requisito obligatorio sin evidencia o con datos faltantes permanece pendiente hasta resolución explícita.

## Resultado actual después del ajuste autorizado

Se ejecutaron 30 casos reales de entrada/salida en un contexto, aprobados con SQL independiente, ambos detalles, límites/hasMore, literales, errores y snapshots sin escrituras. La plantilla entrante conserva todos sus campos y la saliente cambió sólo la marca autorizada. Posteriormente, 8.5 acreditó el cambio 141→140→141 en la misma empresa/módulo/alias, cinco casos y actor correlacionado por solicitud. Ver [reporte de entrada/salida](Evidencias/e2e-real-entrada-salida.json), [cambio de contexto](Evidencias/contexto-real-8.5.json) y [aceptación por frontera](Evidencias/aceptacion-e2e.json). La revisión global y el cierre permanecen separados de estos resultados.
