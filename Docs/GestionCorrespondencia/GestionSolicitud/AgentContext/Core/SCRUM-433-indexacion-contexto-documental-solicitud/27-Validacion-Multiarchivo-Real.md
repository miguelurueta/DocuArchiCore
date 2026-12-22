# Aceptación multiarchivo real — SCRUM-433, tarea9.8

Continuación autorizada del flujo. Se reutiliza el runner509/433 con el contexto Workflow de ruta9/tarea555, radicado1800466703200 y lector136. Descubrimiento sobre162documentos/21directorios:8258 y8259 tienen un TIF principal y un acompañante `.00000`, más su XML. La API debe revalidar el acceso actual antes de admitir efectos.

La aceptación exige considerar ambos archivos, no declarar ready por uno solo, conservar versiones/referencias por archivo y reutilizar resultados con política deshabilitada. El alcance aprobado exige cobertura parcial honesta, no extracción completa de cualquier mezcla de formatos bajo una sola clave de perfil. Office8019 ya quedó acreditado en26; no se añade como requisito una política nueva por archivo ni otra cola.

Primera ejecución: reproducir el rechazo observado por inspección del código, que reconoce solo sufijos numéricos de cuatro dígitos. Después corregir la discrepancia con nombres reales de cinco dígitos si se confirma, probar compatibilidad de cuatro dígitos, detección por firma, archivo extra y conjunto parcial, y repetir E2E hasta índice.

Sin DDL, cambios de permisos/asignaciones ni alteración de originales. SHA256 de cada TIF/acompañante/XML se conserva en el fixture y antes/después. La política del scope de prueba se restaura y el host propio se detiene; historial derivado se retiene. Las pruebas controladas con archivos temporales se distinguen de esta E2E real.

Traspaso a Services: aplicar [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [DOC-01..08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) y [ERR-01..08 cuando aplique](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md). Sin contrato HTTP nuevo, cambio de permisos ni renombrado general. Contexto multirrepositorio: `openspec/context/multi-repo-context.md`.

## Resultado ejecutado

Ejecución `scrum433-e2ed-4c820adcc082484ea2a5ff3b64fb0649`: **PASS, 5 casos y 11 intercambios HTTP**. Login normal, datos originales y base existente; trabajadores OCR y reconciliador del host habitual. La admisión inicial del indexador se invoca mediante el driver interno de integración, no mediante un endpoint nuevo ni una API de contexto preparado de434/435. Sin dobles de repositorio/servicio en esta E2E.

| Documento real | Archivos del manifiesto | Trabajos OCR | Resultado del índice | Fragmentos | Caracteres leídos |
|---|---|---|---|---|---|
| CORRESPO8258 | DIG00008258.TIF y DIG00008258.00000 | 148 low_quality,149 ready | partial | 2 | 626 |
| CORRESPO8259 | DIG00008259.TIF y DIG00008259.00000 | 150 low_quality,151 ready | partial | 2 | 425 |

Contexto42: inventario completo,2documentos encontrados,0ready,2partial,0pending y0failed. Intenciones29/30 completed,backfills34/35 completed,padres255–258. El worker recuperó el lease abandonado del evento345 y actualizó automáticamente el contexto antes de otra invocación manual. El replay con la política deshabilitada reutilizó trabajos, versiones y referencias. La revisión del contexto avanzó hasta4 por las invocaciones posteriores; no creó otra extracción.

`partial` es deliberado: cada conjunto conserva un archivo con calidad baja. El lector común permite recuperar los artefactos disponibles; el índice exige calidad/estado por archivo y no convierte esos conjuntos en `ready`. No se redujeron umbrales ni se alteraron perfiles para aprobar. La extracción contiene cuatro fragmentos/1.051caracteres; eso no acredita reconocer cada palabra. `page_number=1` en cada fragmento es la página local del respectivo archivo, no una numeración global1–2 deducida del sufijo.

## Corrección concreta

`StorageProcessingPhysicalManifest.EsArchivoAcompananteNumerado` reconoce cuatro o cinco dígitos ASCII. Lo reutilizan `StorageProcessingBackfillPreparation.PrepareAsync`, `StorageProcessingPhysicalManifest.VerifyAsync` y `StorageProcessingFileSourceResolver.ResolveAsync`: principal antes de acompañantes, detección de formato por firma para preparar copia de trabajo y rechazo si aparece otro acompañante fuera del manifiesto. No cambia originales, contratos HTTP, esquema ni Dapper.

Ruta productiva de los tres archivos: `MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/`. Las firmas y responsabilidades completas están en [04-Funciones-Resumen.md](04-Funciones-Resumen.md); el recorrido con decisiones está en [Flujo-Tecnico-Operacion.txt](Diagramas/Flujo-Tecnico-Operacion.txt).

La reproducción previa falló realmente con `STORAGE_PROCESSING_FORMAT_UNSUPPORTED` en `scrum433-e2ed-ae53f16ca4d0445588f676c11b0baa3a`. Después de corregir el código, `scrum433-e2ed-12f9209d06fd43f78de100604ca1ae19` agotó la espera porque el runner aún exigía todos los archivos `ready`, aunque los trabajos habían terminado en ready/low_quality. Se corrigió la expectativa explícita del fixture y se repitió la E2E completa; esos fallos históricos se conservan.

## Entradas, salidas y tablas

Evidencia de la ejecución aprobada:

- [Comandos reales](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-4c820adcc082484ea2a5ff3b64fb0649/commands.json).
- [Entrada del indexador](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-4c820adcc082484ea2a5ff3b64fb0649/entrada-indexador-pending.json), [entradas HTTP](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-4c820adcc082484ea2a5ff3b64fb0649/entradas-http.json) y [salidas HTTP](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-4c820adcc082484ea2a5ff3b64fb0649/salidas-http.json).
- [Salida final y referencias persistidas](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-4c820adcc082484ea2a5ff3b64fb0649/Indexador/partial-policy-disabled/resultado.json) y [lector de los dos documentos](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-4c820adcc082484ea2a5ff3b64fb0649/ocr-todos-los-documentos.json).
- [Tablas antes](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-4c820adcc082484ea2a5ff3b64fb0649/tablas-antes.json), [tablas después](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-4c820adcc082484ea2a5ff3b64fb0649/tablas-despues.json) y [verificación SQL independiente de solo lectura](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-4c820adcc082484ea2a5ff3b64fb0649/verificacion-sql-final.json).
- [SQL para consultar el texto real](Sql/consulta-ocr-multiarchivo-8258-8259.sql). El contenido está en `ra_ocr_text_chunk`; `ra_contex_solic_document_fragment` guarda referencias, archivo y página. Se consultan además manifiestos, intenciones, despachos, trabajos y eventos existentes. No hay DDL nuevo.

La evidencia publicada conserva identificadores, longitudes y hashes; no publica el texto documental privado. Los seis originales TIF/acompañante/XML conservaron SHA256. Política restaurada, host propio detenido, filas anteriores preservadas y auditoría/derivados retenidos: cleanup aprobado.

## Verificación local y límites pendientes

Build sin errores. Reproducción unitaria anterior11PASS/1FAIL, focal47PASS y regresión611PASS/0FAIL/59guardas omitidas. No sumar baterías solapadas. Revisión LEG117 aprobada por hash. [Resultados y comandos](Evidencias/Multiarchivo/resultados.json), [fuentes y runtime](Evidencias/Multiarchivo/fuentes-y-runtime.json), [TRX](Evidencias/Multiarchivo/regresion.trx) y [revisión visual integral](Evidencias/Multiarchivo/revision-visual.json).

Se completan9.8,5.7 y5.8. Permanecen9.9 las invalidaciones reales de negocio y los controles finales de commits/CI/reconstrucción inmutable. DOC conserva esos pendientes explícitos: no se declara aprobación integral, publicación, merge ni cierre.
