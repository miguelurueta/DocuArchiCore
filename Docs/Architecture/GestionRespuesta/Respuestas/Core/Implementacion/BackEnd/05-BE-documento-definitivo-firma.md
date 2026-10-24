# 05 — Documento definitivo y firma propia

## ROL ESPERADO

Arquitecto y desarrollador senior ASP.NET Core/.NET 10, Dapper, Workflow y gestión documental. Implementar en repos hermanos; este repositorio coordinador contiene documentación y tooling.

## CONTEXTO Y FUENTES OBLIGATORIAS

Leer antes de editar:
- [Decisiones y flujo vigente](../../Exploracion/Exploracion-Arquitectura-Formalizacion-Firma-Envio-Cierre.md).
- [Contraste de código, BD y prompts](../../Exploracion/Contraste-Decisiones-Codigo-Prompts-Formalizacion-Despacho-Cierre.md).
- [Flujo legacy](../../Exploracion/Exploracion-Flujo-Legacy-Gestion-Respuesta.md).
- [Guía de implementación](../README.md).

Revalidar el checkout y AGENTS de cada repo. Las observaciones Development/E2E no certifican producción. No copiar estados legacy sin revisar lectores y escritores; no asumir que un ticket finalizado acredita integración. Consultas BD inicialmente de solo lectura; migraciones versionadas y aplicadas únicamente en entorno autorizado. No exponer credenciales ni datos personales.

Raíz backend: D:/imagenesda/GestorDocumental/DocuArchiCore/. Repos: DocuArchi.Api, MiApp.DTOs, MiApp.Models, MiApp.Services, MiApp.Repository y abstracciones existentes. Frontend consumidor: D:/imagenesda/React/DocuArchiCore.react. Registrar commits y archivos efectivamente inspeccionados.

## OBJETIVO

Generación, firma requerida y almacenamiento; no confirma negocio ni envía correo.

## DEPENDENCIAS Y ALCANCE

02–04; contrato real del firmador verificado antes de conectar.

El alcance de este corte es el descrito aquí; no implementar por anticipado todas las capacidades del paquete. No reabrir decisiones funcionales aprobadas.

## IMPLEMENTACION REQUERIDA

1. Componer el documento desde snapshot aprobado del editor y número saliente resuelto, incorporar obligatoriamente el grafo del firmante autorizado conforme a la tarea siguiente y convertir a PDF. Reutilizar conversión disponible tras inspección; no asumir que FullSave genera PDF ni que consulta firma-electronica ejecuta firma.
2. Verificar contrato del firmador propio desde consumidor legacy y configuración autorizada; documentar endpoint efectivo backend, payload, resultado y reconciliación. No inventar API del proveedor ni exponer login/PIN/credenciales en React o logs; localhost del navegador no equivale al host del backend.
3. Política util_firma_digital_protocolo_respuesta: 1 firma requerida; 0/NULL no requerida; otro valor inválido; fallo de consulta no equivale a NULL.
4. Seleccionar certificado del firmante autorizado, no del actor. Sin asociación usar default válido. Certificado asociado expirado/revocado, consulta fallida o ambigüedad no son ausencia y no habilitan fallback silencioso.
5. Fijar hash y versión de entrada/salida, verificar resultado según contrato real y conservar evidencia de firma. Evitar sobrescribir la única copia del definitivo ante resultado incierto; reconciliar antes de reintentar.
6. Almacenar el definitivo mediante servicio existente e incorporarlo con 04. Devolver identidad verificable de documento, versión y resultado; fallo de firma obligatoria impide formalizar o enviar sin firma.
7. Auditar actor, firmante y certificado efectivo separados. Mantener transacciones locales breves y recuperación de artefactos.

## TAREA EXPLICITA — INCORPORAR FIRMA VISIBLE O GRAFO DEL FIRMANTE

Requisito expreso del usuario: el documento definitivo debe incorporar la imagen de firma o grafo del usuario seleccionado y autorizado para firmar la respuesta, junto con su nombre y cargo. No sustituirlo por el usuario autenticado cuando sean personas distintas. La imagen visible es independiente de la firma criptográfica: util_firma_digital_protocolo_respuesta=0/NULL no autoriza omitir el grafo exigido aquí.

Evidencia de partida (2026-10-24, base configurada en Development, no producción): contexto RAD_GESTION_RESPUESTA=1, regla activa=1, plantilla=1 y versión=1 activa/publicada. El HTML contiene UsuarioResponsable, CargoResponsable y AreaResponsable, pero ningún marcador ni imagen de firma. ServiceInitialContentEditor sustituye tokens al crear el contenido inicial; FullSave conserva HTML editado y plantilla/versión. Revalidar estos datos al implementar: no codificar los IDs de Development como reglas.

1. Identificar la relación real entre firmante de Gestión y usuario Workflow y resolver su grafo por backend, después de validar autorización. Inspeccionar ServiceFirmaTemporalUsuarioWorkflow y su repositorio para reutilizar lectura/normalización. La API actual firma-temporal utiliza IdUsuarioWorkflow del claim, entrega PNG temporal y no acredita acceso a la firma de otro firmante. No suplantar claims ni reutilizar automáticamente la imagen del actor; definir acceso interno autorizado y preservar aislamiento por empresa. No aceptar una imagen arbitraria del navegador como firma oficial.
2. Definir un bloque de firma identificable y persistente en el modelo HTML del editor, compatible con sanitización, edición, guardado y renderizado. Incluir grafo, nombre y cargo del firmante efectivo; preservar área cuando corresponda con datos verificados. Actualizar plantilla mediante nueva versión y documentar contrato/marcadores, sin modificar retrospectivamente la versión publicada. No asumir que los tokens iniciales siguen presentes en el borrador guardado.
3. Resolver expresamente borradores existentes sin bloque de firma. No regenerar el documento desde la plantilla perdiendo las ediciones, ni sustituir nombres por coincidencias de texto. Implementar adaptación controlada con identificación inequívoca y revisión; si no puede determinarse ubicación de forma segura, bloquear formalización y solicitar adecuación explícita. Conservar versión y aprobación; si cambia el contenido aprobado, reevaluar aprobación según la regla aplicable. No colocar automáticamente la firma en una posición arbitraria.
4. Componer sobre una versión de trabajo derivada del snapshot aprobado, materializando la imagen autorizada de forma durable para renderizar. No dejar URL temporal expirable como único recurso del definitivo. Preservar proporción, legibilidad, dimensiones y ubicación sin recortar ni superponer texto; incluir nombre/cargo del firmante seleccionado, no datos desactualizados del responsable inicial.
5. Si falta grafo, relación de identidad, nombre/cargo requerido, o la imagen es inválida, informar error funcional y conservar operación recuperable sin declarar documento definitivo completo. No usar firma genérica, del actor ni del certificado default como sustituto. Los reintentos no deben duplicar el bloque ni cambiar silenciosamente de firmante/grafo; fijar identidad y versión/hash del recurso en la operación.
6. Convertir la composición completa a PDF con imágenes, fuentes y paginación verificadas. DocumentProcessing contiene conversión Office, pero no acredita por sí sola renderizado fiel del HTML del editor. No utilizar el fallback de reconstrucción desde texto extraído como definitivo si pierde grafo, formato o contenido. Validar PDF resultante antes de aplicar certificación digital cuando corresponda; después de firmar criptográficamente no alterar sus bytes.
7. Almacenar/incorporar el PDF definitivo mediante 04, manteniendo vínculo con borrador, plantilla/versión, firmante, grafo efectivo y hash del resultado. No persistir imagen de firma, datos personales o URLs sensibles en diagnóstico técnico/logs generales. Documentar trazabilidad protegida, errores y recuperación bajo ERR-01 a ERR-08.

Entregable verificable: PDF de prueba sanitizado con grafo legible y nombre/cargo del firmante autorizado, evidencia del origen autorizado, conservación del texto editado y relación de versiones. Esta tarea pertenece a formalización; no modifica la preparación 06A/11A ni requiere insertar el grafo al abrir el formulario.

## TAREA EXPLICITA — EVALUAR Y SELECCIONAR CONVERSOR HTML A PDF/A

No declarar elegida ni licenciada una herramienta por este prompt. Primera candidata: iText Core + pdfHTML con licencia comercial compatible con el despliegue de DocuArchi. La inspección del 2026-10-24 encontró referencias a itext 9.6.0 y su adaptador criptográfico en MiApp.Services.csproj; esto no acredita licencia comercial, presencia de pdfHTML ni compatibilidad de versiones. Revalidar el checkout antes de actuar.

1. Inventariar paquetes, usos actuales, runtime/OS de destino y evidencia de licencia sin mostrar claves. Verificar cobertura de Core, pdfHTML y modalidad de despliegue/distribución prevista. No asumir que instalar un NuGet concede licencia comercial ni dar por compatible AGPL con un producto propietario. Si falta cobertura, documentar el bloqueo para producción y usar únicamente una evaluación autorizada por el proveedor; no comprar ni activar servicios por ejecutar este prompt.
2. Construir una prueba de aceptación local con HTML representativo del editor, bloque de grafo autorizado, imágenes y fuentes controladas. Fijar versiones compatibles y reproducibles; no actualizar bibliotecas compartidas sin verificar regresiones en sus consumidores. No enviar documentos reales, datos personales o firmas a conversores públicos. Usar fixtures sintéticos/sanitizados.
3. Definir y documentar el perfil PDF/A requerido por la política documental; no elegirlo silenciosamente ni afirmar que cualquier PDF/A es equivalente. Configurar fuentes embebidas, perfil de color y metadatos necesarios. Verificar el resultado con un validador independiente como veraPDF, cuya versión, perfil y condiciones de uso/despliegue también deben verificarse. Guardar reporte y hash del archivo validado; un PDF legible o una conversión sin excepción no acredita conformidad.
4. Exigir fidelidad con respuestas extensas, tablas multipágina, listas, tildes, imágenes, grafo, nombre/cargo, encabezados/pies y saltos de página. Verificar texto seleccionable, ausencia de pérdidas, recortes o páginas inesperadas y estabilidad de paginación con fuentes fijadas. El cumplimiento PDF/A no sustituye la inspección visual ni la comparación de contenido. No aceptar eliminación de contenido como reparación automática de conformidad.
5. Ejecutar conversión fuera de la petición de preparación, mediante trabajador integrado con operación durable 02 y límites de tiempo, memoria, tamaño y concurrencia. Restringir recursos a imágenes/fuentes autorizadas y materializadas para la operación. Bloquear URLs arbitrarias, acceso a servicios internos/metadatos, redirecciones no autorizadas y lectura libre del sistema de archivos. Deshabilitar ejecución de scripts cuando el motor la soporte y no sea necesaria. Aislar procesos y temporales; no desactivar protecciones del motor para conseguir que funcione. Probar HTML/recursos maliciosos sin acceso externo efectivo.
6. Flujo de aceptación: HTML aprobado + grafo + recursos controlados -> conversión -> validación PDF/A y fidelidad -> API propia de firma digital si aplica -> validación final sin alterar bytes -> almacenamiento e incorporación. Comprobar conformidad PDF/A después de la firma y evidencia criptográfica según el contrato real del firmador. Si falla, mantener operación recuperable, sin regenerar/reparar el archivo ya firmado ni publicar un definitivo inválido. No sustituir la API propia de firma por capacidades del conversor sin autorización.
7. Si iText/pdfHTML no supera licencia, fidelidad o despliegue, evaluar Syncfusion HTML Converter (Blink) + PDF con licencia compatible como alternativa. Documentar dependencias de navegador y consumo de recursos, y repetir la misma batería. LibreOffice existente continúa como opción Office; no adoptarlo para HTML ni usar reconstrucción desde texto sin demostrar integridad. No implementar ni mantener varios motores en producción por anticipado: seleccionar uno con evidencia.
8. Registrar decisión técnica con matriz de alternativas, alcance de licencia sin secretos, versiones, plataforma, perfil PDF/A, rendimiento medido, controles de recursos, casos visuales, reportes del validador, limitaciones y criterio de selección. Documentar adaptador detrás de una interfaz de conversión del dominio, reusando abstracciones existentes cuando sirvan, para no acoplar la formalización al SDK. Contrastar errores y recuperación con ERR-01 a ERR-08; no exponer HTML, grafo, rutas o mensajes crudos del proveedor.

Fuentes oficiales consultadas (revalidar al ejecutar): [iText HTML a PDF/A](https://kb.itextpdf.com/itext/improved-html-to-pdf-a), [licenciamiento iText](https://itextpdf.com/how-buy/AGPLv3-license), [Syncfusion Blink](https://help.syncfusion.com/document-processing/pdf/conversions/html-to-pdf/net/blink), [PDF/A Syncfusion](https://help.syncfusion.com/document-processing/pdf/pdf-library/net/working-with-pdf-conformance), [perfiles veraPDF](https://github.com/verapdf/verapdf-validation-profiles). Estas fuentes acreditan capacidades documentadas, no pruebas del sistema ni aprobación de licencia.

## ESCENARIOS ESPECIFICOS DE ACEPTACION

Certificación digital omitida por política válida conservando el grafo visible obligatorio, certificado asociado/default, certificado inválido, proveedor timeout con efecto incierto, fallo almacenamiento, bytes/hash del resultado, credenciales ausentes en contrato/logs, no doble firma.

La selección del conversor requiere evidencia de toda la batería anterior: licencia/plataforma, HTML real representativo, fidelidad, perfil PDF/A y validación antes/después de firma, recursos externos bloqueados, límites de ejecución y recuperación idempotente. Una prueba sintética aislada no acredita todas las plantillas; declarar cobertura y restricciones del corte antes de habilitarlo.

Probar firmante distinto del actor, firma no autorizada/ausente/corrupta, bloque único en documento nuevo, borrador existente sin bloque y adaptación sin pérdida de ediciones, tokens iniciales ya sustituidos, cambio de firmante y reevaluación de aprobación. Verificar imagen embebida/materializada aunque expire el acceso temporal, nombre/cargo correctos, proporciones y paginación del PDF, rechazo de fallback que pierda el grafo y reintento sin duplicarlo. Aportar evidencia visual sanitizada del PDF y verificaciones automatizadas de contenido/recursos; compilación o presencia de un nombre de campo no acreditan inserción real.

## ESTRUCTURA AFECTADA Y RUTA ESPERADA

Patrón canónico: DocuArchi.Api/Controllers/<Dominio>/<Componente>/, MiApp.DTOs/DTOs/<Dominio>/<Componente>/, MiApp.Models/Models/<Dominio>/<Componente>/, MiApp.Services/Service/<Dominio>/<Componente>/ y MiApp.Repository/Repositorio/<Dominio>/<Componente>/.
Para este paquete resolver Dominio=GestionCorrespondencia y Componente=GestionRespuesta, con subcarpetas Core y la capacidad concreta. Son ubicaciones propuestas para piezas nuevas; ubicar y reutilizar las existentes antes de crear duplicados. No crear una capa si el corte no la necesita.

Revisar Service/GestorDocumental/Editor/ServiceFullSaveEditorDocument.cs, Service/GestorDocumental/Expedientes/CrearExpedienteUseCase.cs, Service/GestorDocumental/AlmacenamientoDocumental/, Service/Workflow/Terminar/ y Repositorio/Workflow/Terminar/. El ejecutor de firma no es el endpoint GET de consulta.

DI mediante DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs; reutilizar GestionCorrespondenciaRespuestaServiceCollectionExtensions cuando corresponda. Program.cs únicamente invoca builder.Services.Add<Modulo>(builder.Configuration), sustituyendo Modulo por la extensión real. Revisar lifetimes, scopes de worker y configuración; no crear nombres literales con placeholders.

## FLUJO OFICIAL Y RESTRICCIONES CRITICAS

Cliente -> Controller -> Service/use case -> Repository -> persistencia -> AppResponses<T>. Controller delgado con [ApiController], [Authorize] y validación de contrato: no SQL, no acceso directo a repositories; delegar a service/use case. Reutilizar [Authorize]/políticas reales y claims; autorización por objeto/empresa/área en backend.
Repository con DapperCrudEngine + QueryOptions y transacciones compartidas existentes. Prohibido SQL concatenado; no introducir Entity Framework. Parametrizar valores y resolver tablas dinámicas solo por catálogo confiable. No mantener transacción durante llamadas externas.

Swagger/OpenAPI documenta request/response, códigos HTTP, errores, autorización, idempotencia y ejemplos sanitizados. Definir rutas finales tras inventario de colisiones y consumidores; no afirmar que una ruta propuesta existe. Los contratos se acuerdan en 01 y se implementan en el corte dueño; no exponer endpoints ficticios que devuelvan éxito.

Reutilizar núcleo de terminación y almacenamiento; no escribir directamente estados Workflow desde otro módulo. Preservar versión y aprobación del documento. No reabrir por constancias o devoluciones. No actualizar datos maestros por corregir el destino de un envío.

EMAIL-SERVICE queda diferido por instrucción del usuario. No modificar sus prompts/tickets ni configurar el proveedor. Conservar intenciones pendientes y contratos de integración, sin fingir envío, entrega o certificación.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API nueva en capacidades nuevas; API existente cuando se amplía un contrato o su manejo de errores. Aplican [ERR-01 a ERR-08](../../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md). Para cortes internos y verificación, comprobar la propagación hasta la frontera HTTP consumidora; no crear una API solo para cumplir esta sección. Declarar scope y razón por operación en architecture-review.json.apiErrorReview.

ERR-01/02: Separar errors[].Code estable y errors[].UserMessage funcional, conservar message y meta.RequestId. Publicar diagnóstico sanitizado en respuesta HTTP: meta.Metadata.Stage, Operation, TechnicalCode y TechnicalDetail disponibles. No inventar causa desconocida.
ERR-03: Preservar causa y cadena entre repositorio, servicio y frontera HTTP, incluso resultado fallido Success=false. Distinguir causa principal y fallos secundarios de rollback/compensación.
ERR-04: Sanitizacion antes de truncar. No exponer ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces ni datos personales/documentales. Preferir descripciones controladas cuando la limpieza del proveedor no esté garantizada.
ERR-05: Correlacionar respuesta y logs por requestId. Registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.
ERR-06: Diagnóstico seguro disponible en Production, visible en Network, sin depender de stdout ni Development. Console requiere implementación frontend y no se promete automáticamente.
ERR-07: Inspeccionar consumidores, serializadores y resolución de HTTP status; conservar significado de message, códigos y estados existentes. Exigir evidencia y pruebas de compatibilidad. Si ya hay diagnóstico equivalente, documentar contrato alternativo y equivalencia, sin migración general de APIs.
ERR-08: Ejecutar pruebas de contrato, sanitización, propagación de causa, compatibilidad y correlación observable. Inspeccionar código, no solo declaraciones textuales. Reutilizar ErrorCatalog, ErrorDescriptor y ErrorResponseFactory existentes; crear extensiones focales solo si falta cobertura.

Registrar evidencia por requisito en architecture-review.json.apiErrorReview con scope/razón, rutas y hashes SHA256 de código, pruebas y resultados, comandos ejecutados, configuración Production y commits revisados. Incluir la norma y estas obligaciones en cada traspaso a repos hermanos: el AGENTS del coordinador no se hereda. No declarar cumplimiento por PASS textual, compilación o presencia de campos.

## PRUEBAS OBLIGATORIAS

Inventariar primero pruebas existentes en Tools/e2e-agent/ (e2e:inventory o exploración E2E documentada). Reutilizarlas antes de crear nuevas. Ejecutar build y pruebas unit/focal pertinentes, contract HTTP serializado, DI y repository/transacción; E2E en entorno autorizado para el recorrido del corte. Documentar comandos reales y resultados; no inventar evidencia ni activar CI/workflow solo por editar documentación.
Cubrir causa conocida/desconocida, resultado fallido sin excepción, fallo secundario, sanitización antes de truncado, correlación y Production. Incluir regresión del consumidor existente, aislamiento de empresa/área, concurrencia e idempotencia. Las pruebas específicas de este prompt son obligatorias además de esta base.

## DOCUMENTACION TECNICA

Ubicar documentación existente y actualizarla cuando se modifique una capacidad; enlazarla desde el paquete, sin duplicar contratos obsoletos. Para capacidad nueva usar patrón Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/ sustituyendo el ticket por el real cuando exista. Mientras no haya ticket, documentar bajo Docs/Architecture/GestionRespuesta/Respuestas/Core/Implementacion/Documentacion/ con subcarpeta del número de prompt; no inventar SCRUM.
Entregar 01-Resumen.md, 02-Cambios-Tecnicos.md, 02-Modelo-De-Requerimientos.md, 03-Funciones.md, 04-Contratos.md, 05-Contratos-Api.md, 05-Pruebas.md, 06-Documento-Tecnico-Frontend.md, 06-Observabilidad.md y 09-Riesgos-Y-Compatibilidad.md.
Diagramas/01-Casos-De-Uso.md, Diagramas/02-Secuencia.md, Diagramas/03-Estados.md y Diagramas/04-Clases.md con Mermaid. Documentar funciones, parámetros, retorno, errores, permisos, transacción, dependencias y recuperación. Para worker incluir configuración, activación, reintento y operación; para persistencia incluir migración y reversión sin pérdida de evidencia. Los nombres son entregables requeridos durante implementación, no archivos runtime ya existentes.

## CRITERIOS DE ACEPTACION

Todos los escenarios específicos y las dependencias del corte tienen evidencia; no hay éxito simulado ni cambio implícito de reglas aprobadas. Contratos/consumidores compatibles o migración explícita aprobada, sin degradar seguridad. No pendientes críticos ocultos bajo una compilación exitosa. Si falta un contrato externo indispensable, documentar bloqueo preciso y completar trabajo independiente sin inventarlo.

## ENTREGABLE FINAL

Archivos modificados por repo, commits inspeccionados, decisiones de compatibilidad, pruebas y resultados, documentación actualizada, revisión ERR-01..08 con evidencia y limitaciones reales. No publicar, desplegar ni modificar Jira por la sola ejecución de este prompt.

