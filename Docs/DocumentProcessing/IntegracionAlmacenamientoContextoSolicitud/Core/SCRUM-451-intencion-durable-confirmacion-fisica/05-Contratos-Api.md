# Contrato de almacenamiento

API existente: POST `/api/gestor-documental/almacenamiento`, controller `DocuArchi.Api/Controllers/GestorDocumental/AlmacenamientoDocumental/AlmacenamientoDocumentalController.cs`, autenticación y claims existentes. No se añade endpoint.

Éxito conserva `success=true`, `message=OK`, `data` con Documento/metadata existentes, `errors=[]` y `meta.RequestId`/ResponseVersion. El controller resuelve estado de error mediante el catálogo del primer AppError, conservando ese mecanismo.

Error mantiene significado técnico de message, catálogo público Code/UserMessage y requestId. La factory añade `meta.Metadata.Stage`, `Operation`, `TechnicalCode`, `TechnicalDetail` y `CompensationFailed`. TechnicalCode/Detail son null si no existe causa controlada conocida; no se repite el código genérico como supuesta causa precisa. Se conserva la cadena original solo en memoria. No se serializan excepciones ni detalles del proveedor.

Dos fronteras: fallo requerido de admisión antes de commit revierte almacenamiento; fallo posterior de confirmación conserva el éxito y recuperación pendiente. OCR no participa en el HTTP de carga.

Pruebas Production usan el controller real, serializer configurado en Program (nombres preservados), use case real y fallos inyectados en su orchestrator. No son carga viva sobre el almacenamiento real. `failed_result` HTTP representa ausencia de causa del proveedor; otra prueba recorre Store.Enlist/Rows con QueryResult.Success=false y Cause=null.

ERR-01..08 aplica como `existing_api_errors`. Aprobación final requiere revisión de código/evidencias y commits finales; ver 07-Pruebas y architecture-review.json cuando esté disponible.
