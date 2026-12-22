# Documento Office real localizado y autorizado

Caso confirmado para continuar la aceptación Office de SCRUM-433: documento **8019**, gabinete **CORRESPO**, radicado **1700456703153**, lector Gestión **136** / DocuArchi **8**. Archivo original **DIG00008019.DOC**,292.864bytes; SHA256`3d9348d3bbdfc1a24da1f1c2c5054e963690f704ff3a4c7412f4ab9867e599cd`. Firma OLE Compound File comprobada, sin extraer contenido.

La búsqueda partió de79tareas Workflow activas del lector136,72contextos únicos y162documentos autorizados en CORRESPO/CONTABIL/CREDITO. Se leyeron21directorios y se encontraron dos candidatos Office:8019(DOC) y8390(XLSX). El8019 es el único documento de su contexto y fue confirmado por HTTP. El8390 queda como alternativa SQL/física; no se declara autenticación HTTP de ese candidato.

Entrada real confirmada por POST`/api/GestionCorrespondencia/solicitudes/contexto-documental`:

```json
{
  "resolutionSource": "WORKFLOW",
  "radicado": "1700456703153",
  "idRutaWorkflow": 9,
  "idTareaWorkflow": 505,
  "workflowAccessMode": "WORKFLOW_INBOX"
}
```

Resultado: **HTTP200**,success=true,SOL_CTX_OK; un documento autorizado, con stableSourceId igual a la identidad canónica de8019. El contexto público continúa partial y PREPARED_CONTEXT_NOT_INTEGRATED conforme al contrato existente; esta consulta no ejecuta el indexador ni el extractor. El modo correcto es WORKFLOW_INBOX: tarea505/ruta9,actividad116,asignación directa al Workflow139 relacionado con Gestión136, sin selección/fin y estados operativos acreditados. IdRespuestaRadicado no es obligatorio.

Existe perfil Office activo legacy-office-conversion-default, extracción/conversión habilitadas y engine3/LibreOfficeHeadless compatible con .doc. Su existencia no acredita todavía ejecución del worker, disponibilidad del ejecutable ni convergencia del índice. No se infiere la página física del DOC a partir de PAG=1 de la tabla legacy.

La lectura usó login normal y host propio en Production con OCR/Office/dispatch deshabilitados. El host quedó detenido; snapshots de negocio/configuración y hashes del original conservaron sus valores. El login conserva sus efectos normales de sesión. No hubo DDL, cambio de permisos/asignaciones, modificación del original, preparación documental ni OCR.

[Resultado y limpieza](Evidencias/Office-Descubrimiento/http-a76663d0-35d0-44fd-acb6-7774e73ca501/resultado.json), [entrada real](Evidencias/Office-Descubrimiento/http-a76663d0-35d0-44fd-acb6-7774e73ca501/entrada-http.json), [salida real](Evidencias/Office-Descubrimiento/http-a76663d0-35d0-44fd-acb6-7774e73ca501/salida-http.json), [búsqueda](Evidencias/Office-Descubrimiento/http-a76663d0-35d0-44fd-acb6-7774e73ca501/busqueda-resumen.json), [tablas antes](Evidencias/Office-Descubrimiento/http-a76663d0-35d0-44fd-acb6-7774e73ca501/tablas-antes.json), [tablas después](Evidencias/Office-Descubrimiento/http-a76663d0-35d0-44fd-acb6-7774e73ca501/tablas-despues.json) y [selección reutilizable](Evidencias/Office-Descubrimiento/seleccion-confirmada.json). Los helpers reutilizados y el comando están en la misma carpeta.

Resuelve la falta de un caso Office accesible. La tarea9.8 permanece abierta: ejecutar la preparación/worker Office y reconciliación reales, además de una variante multiarchivo. Esta selección y el HTTP200 de consulta no se convierten en PASS de la extracción Office ni del SCRUM completo.

Inventario físico ampliado antes de extraer: el DOC tiene el XML acompañante FXL00008019.xml,1000bytes. El preflight de selección anterior solo inventarió DIG*. La primera ejecución del runner detectó la omisión y se detuvo sin login/worker/escrituras de preparación; se corrigió el fixture contra los archivos existentes, sin crear XML. El hash del DOC permanece idéntico.

Actualización: [E2E Office ejecutada y bloqueada por perfil común](24-Resultado-E2E-Office-Bloqueado.md). El indexador admitió8019, pero backfill20 quedó pausado con STORAGE_PROCESSING_PROFILE_INVALID; no hubo extracción. Originales intactos y limpieza aprobada.
