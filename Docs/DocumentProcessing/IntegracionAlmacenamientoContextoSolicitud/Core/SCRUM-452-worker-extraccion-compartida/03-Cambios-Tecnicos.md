# Cambios t?cnicos

Se ampl?a el componente DocumentProcessing existente, con documentaci?n separada de [SCRUM-450](../SCRUM-450-politica-identidad-persistencia/README.md) y [SCRUM-451](../SCRUM-451-intencion-durable-confirmacion-fisica/README.md). Las rutas indicadas son relativas al repositorio hermano correspondiente.

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Models | Models/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud | Modelos internos | Contratos de claim, retry, resultados y tablas | Identidad y versiones | Modelos tipados | SCRUM-452 |
| MiApp.Repository | Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud | Repository | Claim, fencing, reserva transaccional, retry y backfill | Scope/claim/archivo | Filas y decisiones durables | MySQL 5.1 |
| MiApp.Services | Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud | Service | Despacho, fuente exacta, resultados comunes y backfill | Claim y manifiesto | Referencias/estado/checkpoint | Sin extractor nuevo |
| DocuArchi.Api | Infrastructure/DependencyInjection y HostedServices; Controllers/DocumentProcessing/Core | DI, host y Controller | Composici?n y GET compatible | Alias autenticado/jobId | AppResponses y ejecuci?n scoped | Sin endpoint nuevo |
| MiApp.DTOs | DTOs/DocumentProcessing | DTO existente | Conservado sin cambios | Contrato anterior | Shape compatible | Sin diff |


Las tablas nuevas son ?nicamente ra_docproc_storage_dispatch_attempt, ra_docproc_storage_dispatch y ra_docproc_storage_backfill. [Contrato SQL](Sql/README.md): MySQL 5.1, InnoDB, ?ndices acotados y FK restrictivas, sin procedimientos, triggers ni SQL din?mico. No se cambia la unicidad hist?rica de operation_id.

La reserva inserta padre, hijo OCR/Office y dispatch en la misma conexi?n/transacci?n. La clave can?nica depende de identidad de extracci?n y descriptor del archivo, no de IDs autoincrementales. El replay devuelve la pareja persistida. No queda una ventana de commit entre padre e hijo. La proyecci?n de artefactos toma un lock sobre el padre para evitar duplicados entre worker y reconciliaci?n.

Los leases usan UTC_TIMESTAMP del servidor DB. Cada adquisici?n registra snapshot efectivo separado del envelope v2 de admisi?n, incrementa revisi?n y expira intentos anteriores. Las escrituras de lease y links comprueban propietario, revisi?n y vencimiento. El lock del perfil/motor serializa el presupuesto distribuido incluso sin pol?tica base. Cada documento mantiene como m?ximo un hijo activo; tambi?n se cuenta el cupo real del proveedor.

Los archivos soportados se copian con verificaci?n hash a .docproc-input/<clave>/input.<formato> dentro del almacenamiento compartido. El worker nunca depende de un temporal local para que otro proceso abra la fuente. Una copia alterada no se sobrescribe. Los archivos .0000 se reconocen por firma; un formato desconocido queda no soportado.

El motor nativo OCR reutilizado implementa extracci?n con snapshot por trabajo. Solo la integraci?n storage-dispatch/storage-file utiliza ese contrato; las rutas de ejecutables y Enabled siguen siendo configuraci?n de servidor. Se instancia una vista de opciones independiente, sin mutar opciones globales. El camino s?ncrono previo conserva su selecci?n.
