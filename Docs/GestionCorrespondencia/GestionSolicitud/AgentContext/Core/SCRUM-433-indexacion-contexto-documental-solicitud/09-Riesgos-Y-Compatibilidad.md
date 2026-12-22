Implementación vigente: [perfiles Office/OCR y resultados reales](26-Resultado-Perfiles-Office-Y-Regresion.md).604 pruebas aprobadas/0fallos/59guardas omitidas,LEG112 y E2E Office/OCR reales aprobadas. Pendientes del SCRUM: multiarchivo mixto, invalidaciones de negocio E2E, revisión visual integral y CI/reconstrucción inmutable. Los documentos previos conservan resultados históricos de sus snapshots.

# Riesgos y límites

- Máximo 200 documentos completos y 2000 referencias por proyección; no hay barrido masivo paginado implementado. Un inventario incompleto/201 se rechaza antes de efectos.
- Metadata confirmada no certifica existencia física actual. El lector de texto posterior debe revalidar permisos, archivos y artefactos con el núcleo existente.
- Revalidación y CAS detectan las carreras observadas; no convierten en atómicas todas las comprobaciones de permisos/política/vigencia con el commit. No afirmar garantizados todos los eventos tardíos del sistema.
- Admisión inicial interna con principal acreditado y evento estable; seguimiento durable en la misma transacción y reconciliación desde workers existentes. Productores transversales se integran en454. Office y cambios de negocio E2E aún no acreditados.
- Los campos IdSolicitud persistidos por este productor corresponden a ID_RESPUESTA_RADICADO cuando se usa esa referencia; RA/WF mantienen null si no existe. El JSON público no recibe otro campo.
- La cobertura depende del actor; la identidad de contexto lo separa. Una extracción común se comparte entre contextos. Las fases consumidoras deben reutilizar esta derivación antes de consultar persistencia.
- Preparación común y proyección son transacciones separadas. Un fallo posterior del índice puede dejar demanda autorizada ya admitida; su idempotencia permite reintentar, sin prometer exactamente una vez.
- La propuesta de SQL del laboratorio separado fue retirada de la ruta activa y nunca se aplicó. Se reutilizan datos/E2E existentes, con controles de ámbito, procesos propios, originales, colas y restauración ya empleados en los runners previos. No se ejecutará DDL como requisito de esta ruta.
- Los archivos personales de Api conservaron sus SHA256 iniciales. No se tocaron workflows, Program.cs ni configuraciones productivas.
- E2E OCR del indexador aprobado. Antes de publicar/mergear/cerrar restan aceptación de los demás alcances, revisión DOC/LEG/ERR/arquitectura vigente, CI por repo y reconstrucción. El caso Office no se declara aprobado por el recorrido OCR.


## Complemento tarea 9.13

La segmentación de un PDF multipágina cambia sus chunks/hash cuando antes se cruzaban límites de página. Se versionan nuevas admisiones (storage-files-v2-pages); no se prometen hashes anteriores para chunks con contenido distinto. ContentVersion físico puede conservarse si el original es idéntico. Histórico NULL no se completa por aproximación, y no se dispara un reproceso masivo.


## Aclaración de campos de respuesta — tarea9.14

Las propiedades C# legacy del modelo se conservan para compatibilidad binaria; quedan fuera del SELECT y de la lógica de este caso. No hay eliminación de columnas, cambio de Dapper ni DDL. Los consumidores que dependían de inferir Workflow a partir de respuesta deben enviar el origen real; actualizar fixture/frontend y comprobar respuestas existentes.
