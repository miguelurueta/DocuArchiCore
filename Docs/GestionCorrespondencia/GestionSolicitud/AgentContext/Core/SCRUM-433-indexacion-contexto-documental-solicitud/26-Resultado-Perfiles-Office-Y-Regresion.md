# Resultado de perfiles Office y regresión OCR — SCRUM-433

Las tareas10.1–10.9 están implementadas y verificadas localmente. La política, admisión, preparación/recuperación, dispatcher y repositorio transaccional usan el catálogo del procesador. La clave explícita no se sustituye por un perfil de otra familia. Huella Office propia, identidad/hash OCR históricos conservados y JSON público compatible. Sin DDL ni cambio de Dapper.

| Verificación | Resultado real |
|---|---|
| Compilación Api y satélites | 0 errores; advertencias conservadas en evidencia |
| Regresión |604aprobadas,0fallos,59omitidas por guardas; no se suman a las focales|
| LEG |112miembros por hash, aprobado localmente|
| Office |8019/CORRESPO,job89,intención24,backfill27,contexto38,asociación61|
| Texto Office |1fragmento,2717caracteres; pageNumber=null|
| Office E2E |5casos,10HTTP,índice automático tras lease abandonado,replay y política deshabilitada|
| OCR E2E |9701/9702,contexto39,OCR143 multipágina,5casos,16HTTP,páginas1–4 por SQL|
| Limpieza |política restaurada,host propio detenido,filas anteriores y originales intactos|

## Prerrequisito Windows corregido

LibreOffice creó texto en los intentos intermedios pero falló al generar el artefacto convertido: perfil de usuario dentro de un árbol profundo, ExitCode=0 sin archivo. Diagnóstico comparado sobre el mismo DOC/SHA: [perfil largo182](Evidencias/Perfiles-Office/diagnostico-perfil-largo.json) falló y [perfil corto80](Evidencias/Perfiles-Office/diagnostico-perfil-corto.json) generó el DOCX. LibreOfficeDocumentConverter.ConvertAsync usa ahora el helper de consola existente, invocación directa con ArgumentList, captura concurrente de salidas y timeout/cancelación del árbol propio. El perfil temporal único se ubica fuera del árbol de artefactos y se limpia en finally sin ocultar la causa principal. No se cambió configuración persistida del motor ni su proveedor/perfil/límites.

## Entradas, salidas y tablas reales

Office: [comando](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-8b764953bd2d40b7902b9ea063a91dd4/commands.json), [entrada del indexador](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-8b764953bd2d40b7902b9ea063a91dd4/entrada-indexador-pending.json), [HTTP entradas](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-8b764953bd2d40b7902b9ea063a91dd4/entradas-http.json), [HTTP salidas](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-8b764953bd2d40b7902b9ea063a91dd4/salidas-http.json), [salida del índice](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-8b764953bd2d40b7902b9ea063a91dd4/Indexador/ready/resultado.json), [replay con política apagada](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-8b764953bd2d40b7902b9ea063a91dd4/Indexador/ready-policy-disabled/resultado.json), [texto recuperado: conteos y referencias](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-8b764953bd2d40b7902b9ea063a91dd4/texto-todos-los-documentos.json). El contenido privado está redactado con longitudes/hashes; el SQL siguiente permite consultarlo en la base real.

[Tablas antes](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-8b764953bd2d40b7902b9ea063a91dd4/tablas-antes.json), [tablas después](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-8b764953bd2d40b7902b9ea063a91dd4/tablas-despues.json), [SQL independiente Office](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-8b764953bd2d40b7902b9ea063a91dd4/verificacion-sql-final.json), [SQL independiente OCR](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-172d39c9f6064942a1df06a2a7860a3c/verificacion-sql-final.json). Se utilizaron tablas existentes: ra_docproc_storage_policy/backfill/intent/manifest/manifest_file/dispatch/extraction_link,ra_docproc_job,ra_office_job/artifact/text_chunk y ra_contex_solic_context_index/document_index/document_fragment/document_event. Los archivos de tablas contienen los nombres reales exactos y las filas agregadas/fingerprints de las anteriores. No se crea tabla ni columna.

[SQL para consultar el texto Office8019](Sql/consulta-office-8019.sql). El texto Office está en ra_office_text_chunk; el índice de solicitud guarda referencias, no otra copia del texto. pageNumber=null es correcto cuando no se acredita una página física. La extracción Office no constituye OCR de imágenes incrustadas ni garantiza reconocer cada palabra del original.

## Contrato HTTP y seguridad

La administración conserva DTO/rutas/claims/códigos. La selección Office admite su clave existente. Las pruebas de Kestrel/servicio real en Production verifican200activo,400perfil inactivo y500fallo de consulta, correlación y sanitización de respuesta/log. Son pruebas de contrato con repositorios dobles; la E2E real usa login normal,base/originales reales y workers existentes. No hay endpoint nuevo de indexación. La lectura online conserva su contrato y no ejecuta extracción.

## Recorrido y evidencia vigente

[Radiografía textual completa](Diagramas/Flujo-Tecnico-Operacion.txt), [funciones con rutas](04-Funciones-Resumen.md), [visor119vistas](Diagramas/Visor.html), [pruebas/comandos](Evidencias/Perfiles-Office/resultados.json), [fuentes y runtime por hash](Evidencias/Perfiles-Office/fuentes-y-runtime.json). Los fallos anteriores permanecen como antecedentes24 y ejecuciones E2E fallidas; no se reescriben como aprobados.

## Límites y estado del SCRUM

Este documento conserva el resultado y snapshot del incremento de perfiles. La continuación [27-Validacion-Multiarchivo-Real.md](27-Validacion-Multiarchivo-Real.md) acredita el conjunto físico multiarchivo8258/8259 y completa9.8; también termina la revisión visual integral. Vigentes:611regresiones/0fallos,LEG117 y121vistas. Permanecen9.9 las invalidaciones reales de negocio, DOC_PENDING por dichos pendientes y commits/CI por repo/reconstrucción inmutable. No se declara cierre ni merge del SCRUM. Los valores604/112/119 de este informe identifican su ejecución histórica, no la última batería.
