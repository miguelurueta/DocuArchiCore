# SCRUM-503 — Diagnóstico seguro y pruebas HTTP del listado

Estado: segundo bloque aplicado y comprobado en working trees SCRUM-503; no representa aceptación de toda la entrega. Conserva [menú/alcance 14](14-Ajuste-Menu-Cinco-Opciones.md), [primer bloque 15](15-Traspaso-Implementacion-Bloque-1.md) y la evidencia nativa del flujo 022. No modifica módulos ejecutores, permisos, almacenamiento ni concesiones.

## Causa y frontera

El motor ya dispone de QueryResult.Cause interno y código numérico. El repositorio del listado exponía el texto de error, y el operacional reemplazaba el resultado fallido por un genérico sin conservar su causa. Se reutiliza DatabaseOperationDiagnostics para preservar la cadena en memoria dentro de un resultado localizado con JsonIgnore; no se cambia AppResponses o AppError globales.

El servicio proyecta solo tipo/código observado y descripciones controladas a Stage/Operation/TechnicalCode/TechnicalDetail. Excepción no reconocida conserva códigos técnicos null. Un resultado fallido sin excepción conserva su código como RESULTADO_n, sin fingir que sea MySQL. Se distinguen lectura de filas y de total. No se registra excepción, SQL, mensaje original, tokens, radicado, gabinete o rutas privadas. Los logs seguros correlacionan RequestId/usuario resuelto/etapa/operación/código/estado/duración.

Se conservan HTTP 400 de la fachada Consulta y catálogo HTTP operacional, significado de message y códigos publicados existentes; cuando el resultado Repository carecía de código público se usa el GD_LISTA_DOCUMENTOS_QUERY_ERROR existente del componente. Los desafíos JWT previos al Controller conservan el comportamiento del middleware actual.

## Rutas y archivos del traspaso

- Repository: IListaDocumentosRadicadosRepository.cs y nuevo ResultadoLecturaListadoDocumental.cs en Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/.
- Services: los dos servicios del listado y nuevo DiagnosticoListadoDocumental.cs en Service/GestorDocumental/Documentos/ListaDocumentosRadicados/.
- API: Controllers existentes ListaDocumentosRadicadoController.cs y ListaDocumentosRadicadosOperacionalController.cs. Captura controlada de frontera y cancelación preservada. Construcciones históricas conservadas mediante parámetros opcionales.
- Core: Scrum503ListadoHttpProductionTests.cs. Controller/Service/Repository reales en TestServer con JWT sintético firmado, configuración Production y motor/contexto/guard de borrado dobles explícitos. No es E2E ni lectura de BD real. El JSON replica la configuración de casing verificada en Program.cs sin modificarla.

## Obligaciones explícitas

Este traspaso incorpora [AGENTS](../../../../../AGENTS.md), [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) y [OPSXJ_BACKEND_RULES](../../../../../openspec/context/OPSXJ_BACKEND_RULES.md); no se heredan automáticamente en hermanos.

Antes de aprobar: inspeccionar causa/cadena, resultados fallidos sin excepción, sanitización antes de límite, compatibilidad de consumidores y respuestas HTTP serializadas, correlación observable y Production. Código/prueba/resultado y hashes/commits revisados deben registrarse por ERR en apiErrorReview. Métodos nuevos/modificados usan español/XML útiles y revisión semántica por miembro; nombres públicos Query/Create se justifican por compatibilidad. DOC se valida localmente al cierre. No emitir PASS arquitectónico por compilar o por este texto.

## Resultados observados

[Evidencia 023](Evidencias/023-implementacion-http-production-mysql.json) conserva comandos, hashes y TRX: batería focal ampliada 89 correctas, cero fallos y una omitida histórica. Incluye 25 casos nuevos de este bloque, con ambas fachadas HTTP, negociación, tabla/filas/vacío, errores de filas/total/frontera, causas conocidas/desconocidas, correlación y exclusión de datos privados. Controller/Service/Repository son reales; contexto, motor y guard son dobles explícitos. No acredita servidor desplegado o E2E.

Después se sustituyó la prueba MySQL vacía por integración real con MySQL 8.0.36 desechable y DapperCrudEngine real: una prueba correcta, cero fallos y cero omitidas. Comprueba 15 combinaciones de filtro/paginación, tres ámbitos documentales y un filtro de presentación sobre dos radicados sintéticos del mismo gabinete. La primera compilación del test nuevo detectó un import faltante, corregido antes de la ejecución correcta. No se repitió toda la batería después de ese cambio exclusivo del test MySQL.

Se conservaron los cambios privados de configuración/IDE de API y los cambios del bloque anterior mediante precondiciones de hash/estado. No hay commits nuevos, publicación ni aceptación ERR/LEG/DOC final. Resolutores PR/DA/MIG, reconstrucción completa, validación DI de esos resolutores y E2E supervisadas siguen pendientes.
