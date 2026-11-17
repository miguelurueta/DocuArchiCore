# Cambios técnicos — SCRUM-493

## Responsabilidades y antecedentes

El [diseño anterior de resolución](../SCRUM-491-resolucion-documental-compartida/01-Resumen.md) acredita índice/configuración/fila; [SCRUM-492](../SCRUM-492-consultas-consulta-previa/02-Cambios-Tecnicos.md) conserva las lecturas de Consulta Previa. Este ticket documenta su propio delta, contratos y evidencias. No repara índices históricos ni inventa otra fuente de configuración.

Models añade identidad origen/destino y alias a los comandos internos y contexto al resultado de lectura. Repository conserva las firmas públicas y delega a parciales de lecturas/transacciones. Services prepara ambas identidades y preserva validadores/permisos; API conserva sus rutas y delegación a la fachada modular. La composición existente ya registra el resolvedor; no se añaden registros individuales a Program.cs.

## Lecturas y transacción

GetRadicadoAsync resuelve el consecutivo globalmente y proyecta una sola fila por PK, plantilla y consecutivo. Ausencia de índice devuelve nulo; ambigüedad, contradicción o fallo técnico no se degradan a ausencia. Se conserva QueryResult.Cause incluso si el motor devuelve Success=false sin lanzar excepción.

Confirmar=false no crea transacción ni escribe: su resultado es una previsualización, no una reserva. Confirmar=true abre una conexión propia, valida su contexto y usa SERIALIZABLE. El resolvedor recibe conexión/tx prestadas; se vuelve a consultar globalmente sin filtros opcionales que oculten una nueva ambigüedad. Se ordenan extremos por tabla/ID y se comparan todas las partes de la identidad preparada.

Antes de escribir se exigen tablas InnoDB del esquema observado. El alcance ejecutado de confirmaciones es MySQL/MariaDB; no se afirma portabilidad a otro motor. La configuración y constraints reales están en [02-Esquema-Baseline.md](02-Esquema-Baseline.md).

Anexo exige que el expediente del origen siga siendo el preparado, que exista una fila única y que el consecutivo quepa en el vínculo externo. UPDATE documental delimita PK/plantilla/consecutivo; insert/update del vínculo utiliza PK/consecutivo. Conteos y lectura final garantizan coherencia; cero filas modificadas es válido sólo si el estado final coincide.

Relación delimita siempre plantilla/ID/consecutivo del hijo y conserva las tres claves del padre. Agrega detecta duplicado dentro de la transacción. Remplaza conserva una PK, elimina otros padres de ese hijo y actualiza la conservada, con comprobación final de un solo padre. Respuesta usa ra_relacion_radicados_respuestas; relacionado/antecedente/otro conservan ra_entr_relacion_radicados. No se amplía el significado histórico de TipoRelacion.

## Errores, cancelación y recursos

DatabaseOperationDiagnostics conserva causa/operación primaria y secundarios de rollback/dispose/logging. Sólo el coordinador confirma/libera. Los comandos Dapper nuevos reciben el token; el motor previo de preparación observa cancelación antes/después, sin prometer interrumpir SQL ya enviado. Tras cancelación se intenta rollback cuando corresponde y se propaga la misma OCE con diagnóstico interno.

CommitAttempted y CommitConfirmed se distinguen. Si el servidor confirma y el cliente recibe fallo, el estado puede estar persistido: no se afirma reversión ni se reintenta. La integración controlada ejecutó este caso y comprobó estado coherente antes de restaurar únicamente sus fixtures.

La fábrica scoped de acciones reutiliza catálogo y proyección compartida; añade cuatro campos técnicos seguros y registra correlación sin mensaje crudo ni contenido. Se mantiene el significado de message, Code, UserMessage y HTTP. Timeout conserva prioridad; MySqlException publica únicamente su Number real controlado. El detalle de commit advierte comprobar el estado. La causa permanece en memoria y nunca en JSON/logs.

## Límites

No cambia DTOs públicos, autenticación global, permisos, configuración de plantillas, constraints ni React. Copia y referencias especiales previas siguen inventariadas por compartir archivos, pero no se atribuyen al nuevo comportamiento transaccional. Las pruebas usan fixtures nuevos aprobados en la base local existente; no son ejecución sobre documentos históricos de negocio. Los fallos inducidos sobre MySQL se distinguen de E2E HTTP.
