# Contratos y compatibilidad

SCRUM-491 no introduce una ruta HTTP ni modifica controllers/DTOs públicos. No cambia verbo, parámetros, autorización ni códigos HTTP de las APIs existentes. SuggestedHttpStatus es metadata interna nueva; ningún controlador existente la consume en este cambio. El TestServer de pruebas aplica esa sugerencia en un adaptador exclusivamente de prueba.

Las tres operaciones del servicio figuran completas en [04-Funciones](04-Funciones.md). Entradas: alias/actor backend, correlación, identidad explícita o consecutivo completo, dirección interna y recursos opcionales emparejados. El llamador conserva transacción y conexión. Resolver no concede permisos ni permite tablas SQL aportadas por React.

Tabla/identidad retornan AppResponses con dato contrastado o AppError controlado. Nuevos códigos DOCUMENTAL_* distinguen validación, ausencia, ambigüedad, huérfana, contradicción y fallo técnico. Mensajes funcionales permanecen separados de Stage/Operation/TechnicalCode/TechnicalDetail. Excepciones no se serializan ni se pasan al logger; causa conocida/no clasificada/no disponible y secundarios se mantienen en DatabaseOperationDiagnostics interno. Se proyectan descripciones constantes antes de cualquier límite; no se trunca texto crudo para hacerlo seguro.

Selección operativa conserva el código funcional PLANTILLA_RADICACION_DEFAULT_NOT_FOUND y el mensaje de plantilla por defecto del consumidor anterior. Se delegan códigos reconocidos del selector; si existe causa no clasificada se indica esa condición sin declararla ausente. RequestId válido admite el separador ':' del contexto HTTP y coincide con el evento seguro.

ERR: no hay frontera pública modificada (not_applicable para existing_api_errors en este delta). Ello no dispensa revisar causa y sanitización interna: las pruebas ejercitan clasificación conocida, desconocida, sin excepción y secundaria; serialización Production en host controlado. La adopción posterior exige pruebas del endpoint real, autorización, compatibilidad de su HTTP y nuevo apiErrorReview aplicable, no reutilizar este host como E2E de Consulta Previa.
