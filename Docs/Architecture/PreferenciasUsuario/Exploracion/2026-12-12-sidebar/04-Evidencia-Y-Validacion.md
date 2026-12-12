# Evidencia, validación pendiente y traspaso

## Fuentes conservadas

- [Contrato original](Fuentes/03-Contrato-Propuesto-Backend.md): copia íntegra de la entrada local; SHA256 esperado `45b7fd220bcd2adb158d8a4fb18267ad5aa0f79c4b8eb58db86e5a7c77590320`.
- [Exploración de base de datos](Evidencias/exploracion-bd-sanitizada.json): copia exacta de la evidencia registrada inicialmente en `.tmp/sidebar-preferencias-exploracion-2026-12-12/evidencia-sanitizada.json`.
- [Trazabilidad](Evidencias/trazabilidad-fuentes.json): rutas de origen relativas al coordinador, commits actuales al consolidar y hashes de los archivos revisados. Los commits actuales no se presentan como commits capturados durante cada SELECT.
- [Validación local de la consolidación](Evidencias/validacion-documental.json): enlaces, copias, JSON y alcance del diff.

La copia original mantiene su título, rutas y diagramas. Las decisiones posteriores se expresan en el anexo; no se modifica el original para aparentar que ya incluía el diseño físico.

El original enlaza cuatro imágenes no aportadas: `diagramas/backend-casos-de-uso.svg`, `diagramas/backend-acceso.svg`, `diagramas/backend-consulta.svg` y `diagramas/backend-guardado.svg`. No estaban en la carpeta `diagramas` junto al documento recibido. Se conservan sus enlaces como referencias históricas; los bloques Mermaid completos permanecen en el texto original. La verificación registra estas cuatro dependencias ausentes como limitaciones conocidas y exige que todos los enlaces propios del anexo resuelvan. No se atribuye a esta consolidación generación ni renderizado de los SVG originales.

## Contexto inspeccionado

| Repositorio | Archivos/directorios de contexto | Relevancia |
|---|---|---|
| DocuArchi.Api | Program.cs | Configuración efectiva de JSON y organización Swagger |
| MiApp.DTOs | DTOs/Autenticacion/UsuarioAutenticadoDTO.cs | Identificadores que varían por módulo |
| MiApp.Models | Modelos de usuario de Gestión, Workflow y DocuArchi | PK, relaciones y estados |
| MiApp.Services | TokenService; CurrentUserService; InicioSesionL; inicios de módulo y validación de usuarios | Claims, acceso, vínculos y mecanismos reutilizables |
| MiApp.Services | RbacAdministracionSeguridad | Referencia de validación de claims y propósito, sin trasladar permisos ADM a preferencias propias |
| MiApp.Repository | RemitDestInternoR; DbConnectionFactory; DapperCrudEngine; DatabaseOperationDiagnostics; proyecto | Búsqueda inversa, conexión, transacción, filas afectadas, causa y versión del conector |
| DocuArchiCore.react | ApiResponse, Clienteaxios, appResponseError | Sobre, URL base, autenticación y diagnóstico consumidor |
| DocuArchiCore | Matriz de rutas, SCRUM-231, organización Swagger y normas locales | Antecedentes y obligaciones para la futura entrega |

El manifiesto concreta los archivos y hashes, con estado de existencia. No se declara cobertura de todos los métodos ni de todas las APIs de esos repositorios. Se excluyen binarios, configuración privada, contenido de credenciales, datos personales, código histórico fuera del contexto e inventario exhaustivo de símbolos porque se documenta una exploración. No se adjuntan secretos ni cadenas de conexión.

## Observación de base de datos

Consultas SELECT de metadatos y agregados en las bases locales docuarchi, workflowtconta y workflowdocument. No se hicieron migraciones, DML, bloqueos FOR UPDATE ni reparaciones. Se usó el conector local MySql.Data 6.9.12 sobre .NET Framework para la inspección.

El proyecto actual de repositorio declara MySql.Data 9.5.0. No se ha probado aquí su conexión contra el servidor local 5.1.37: no se afirma compatibilidad ni incompatibilidad. Antes de implementar, verificar la ruta de ejecución real con el mismo conector, configuración y fábrica que usará la API.

Los agregados no prueban que todos los usuarios sean autorizables ni certifican otros entornos. Las consultas ocurrieron sucesivamente; los resultados no forman una instantánea transaccional única. El JSON consolidado conserva resultados y método, pero no todas las consultas originales ni una transcripción completa del cliente. Los hashes acreditan identidad de archivos, no autenticidad independiente de una ejecución.

## Matriz de evidencia pendiente

| Grupo | Verificación requerida antes de aprobar la implementación |
|---|---|
| Identidad | Gestión y cada módulo soportado resuelven al propietario correcto; mismo propietario comparte preferencia; propietarios distintos permanecen aislados |
| Autorización | Token ausente/expirado, recuperación, claims contradictorios, empresa/módulo/alias incorrectos, origen o propietario inactivo/vencido, vínculo 0, inexistente y discrepante |
| Binding | JSON serializado real; campos obligatorios; null, tipos, enteros fuera de rango, campos extra, ids ajenos y nombres exactos |
| Catálogos | Los seis colores, seis patrones y 36 pares; rechazo de espacios, mayúsculas distintas, CSS, URLs y códigos desconocidos |
| GET | Defaults sin INSERT; lectura real tras guardado; falla de dependencia devuelve error, sin éxito simulado; no-store |
| PUT | Primera fila revisión 1; cambio real; conservación de creación; mismo par conserva revisión y fecha; reset mediante PUT |
| Concurrencia | Dos primeras escrituras y dos cambios con revisión común: un ganador y un 409; sin duplicados ni actualización parcial; usar conexiones independientes y coordinar la carrera |
| Revisión límite | Revisión 2147483647: mismo contenido conserva estado; cambio produce error controlado; nunca overflow |
| Filas/causas | Success con cero filas; resultado fallido sin excepción; Cause preservada; fallo principal y secundario de rollback diferenciados |
| Confirmación incierta | Respuesta perdida o commit incierto: diagnóstico veraz y reconciliación GET; sin reintento ciego |
| Durabilidad | Persistencia tras reinicio de aplicación, nueva sesión y acceso desde otro equipo; logout conserva fila |
| Fechas | UTC pese a sesión local UTC−5; misma fecha persistida en PUT/GET; sin fracciones ficticias ni timestamps impuestos por cliente |
| Migración | FK/tipos/motor/collation efectivos; una fila por propietario; política de borrado compatible; despliegue y reversión sin pérdida silenciosa |
| ERR-01..ERR-08 | Respuesta HTTP y logs correlacionados en Production; causa conocida/desconocida, sanitización antes de truncar y ausencia de datos sensibles; compatibilidad del consumidor |
| Integración | VITE_API_URL sin duplicar /api, grupo Swagger correcto, enum/nulabilidad/status en OpenAPI y rutas existentes preservadas |

Estas pruebas no se ejecutaron porque la capacidad aún no está implementada. Las pruebas que escriban datos deberán ejecutarse en un entorno de prueba autorizado, sin utilizar las cuentas operativas observadas como fixtures.

## Obligaciones del futuro traspaso

La implementación tendrá una carpeta documental propia identificada por su SCRUM y enlazará esta exploración. No reutilizar SCRUM-506 ni la carpeta de la reorganización Swagger para acumular cambios de preferencias.

Los repos hermanos no heredan AGENTS del coordinador. Todo prompt o traspaso debe enlazar expresamente:

- [ERR-01 a ERR-08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md): identificar contrato y consumidores antes de editar; reutilizar diagnóstico; preservar causas; ejecutar pruebas HTTP de sanitización, correlación y Production; registrar evidencia por requisito en architecture-review.json.apiErrorReview con rutas y commits revisados.
- [LEG-01 a LEG-08](../../../Core/REGLA-LEGIBILIDAD-METODOS.md): métodos nuevos o modificados con nombres descriptivos en español, Async cuando corresponda, XML útil en métodos/interfaces/constructores, parámetros y retornos reales; excepciones justificadas y revisión semántica con hashes vigentes. No ordenar renombrado histórico general.
- [DOC-01 a DOC-08](../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md): al adoptar la política documental local, contrastar la documentación de la implementación con código, inventario semántico, diagramas, firmas y casos; conservar evidencia local vigente antes de publicar. No trasladar esa validación a CI ni presentarla como prueba de fidelidad completa.

En la entrega nueva, apiErrorReview tendrá alcance new_api y evidencia real de los requisitos aplicables; no copiar un passed desde esta exploración. Identificar explícitamente el acuerdo final de errores para claims inválidos, vínculos contradictorios y límite de revisión.

## Validación de esta carpeta

La comprobación local se limita a existencia y resolución de enlaces Markdown, validez de JSON, identidad de las copias preservadas, hashes de contexto y contenido documental sin modificaciones de producción. No equivale a validación Roslyn, renderizado Mermaid, ejecución del backend ni pruebas de base de datos. El reporte contiene el comando realmente usado y sus límites.
