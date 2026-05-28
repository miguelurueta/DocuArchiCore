## Context

- Jira issue key: SCRUM-229
- Jira summary: AGENTE-PRUEBAS-E2E
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-229

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

Prompt 1: MVP del agente y probe tecnico automatico Objetivo Implementar el MVP del agente de pruebas E2E en: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent Este primer alcance debe crear una herramienta CLI capaz de: Leer configuracion local. Autenticarse contra DocuArchi.Api . Obtener y reutilizar JWT. Leer Swagger/OpenAPI. Descubrir endpoints. Ejecutar pruebas tecnicas automaticas. Generar reporte JSON y HTML. Ejecutar modo dry-run. Clasificar endpoints no ejecutables. Proteger secretos y credenciales. No debe implementar todavia: Flujos reales complejos de negocio. Concurrencia avanzada. Mutaciones destructivas reales. Integracion directa con BD. Contexto del repo API local esperada: http://localhost:5022 Swagger esperado: /swagger/v1/swagger.json Login esperado: POST /api/accout/ValidaUserAplicacion Nota: la ruta actual esta escrita como accout , no account . Respuesta esperada: data.token Estructura obligatoria Crear: Tools/e2e-agent/
  package.json
  README.md
  .gitignore
  config.local.example.json
  src/
    cli.js
    config.js
    auth.js
    openapi.js
    payloadFactory.js
    probeRunner.js
    httpClient.js
    reporter.js
    masking.js
    utils.js
  reports/ reports/ debe quedar ignorado por git. Tecnologia permitida Usar Node.js. Dependencias permitidas: axios commander dotenv Evitar: Frameworks pesados. ORMs. Dependencias innecesarias. Para pruebas unitarias del propio agente, preferir node:test antes de agregar frameworks adicionales. Comandos oficiales Instalacion desde la raiz del repo: npm --prefix Tools/e2e-agent install En este entorno Windows, documentar tambien: npm.cmd --prefix Tools/e2e-agent install Probe: npm --prefix Tools/e2e-agent run probe -- --config config.local.json En Windows: npm.cmd --prefix Tools/e2e-agent run probe -- --config config.local.json Tambien debe funcionar: cd Tools/e2e-agent
npm run probe -- --config config.local.json Dry run: npm run probe -- --config config.local.json --dry-run Configuracion Crear config.local.example.json : {
  "baseUrl": "http://localhost:5022",
  "openApiUrl": "/swagger/v1/swagger.json",
  "environment": "local",
  "auth": {
    "loginUrl": "/api/accout/ValidaUserAplicacion",
    "method": "POST",
    "tokenPath": "data.token",
    "body": {
      "IdEmpresa": 1,
      "IdModulo": 1,
      "User": "${E2E_USER}",
      "Password": "${E2E_PASSWORD}"
    }
  },
  "probe": {
    "includeMethods": ["GET", "POST", "PUT", "DELETE", "PATCH"],
    "allowDestructiveMethods": false,
    "defaultRequiresAuth": true,
    "timeoutMs": 15000,
    "maxEndpoints": 0,
    "requestDelayMs": 0,
    "failOnUnexpected500": true
  }
} El usuario creara su config.local.json real copiando el example. Credenciales deben poder venir desde variables: E2E_USER
E2E_PASSWORD Prohibido: Versionar .env . Versionar JWT. Versionar passwords. Versionar secrets. Versionar connection strings sensibles. Validacion runtime obligatoria Validar: Config null. baseUrl vacio. openApiUrl vacio. loginUrl vacio. tokenPath vacio. timeoutMs invalido. includeMethods vacio. Metodo HTTP invalido. Credenciales faltantes. Swagger invalido. OpenAPI mal formado. Si falla: Detener ejecucion. Mostrar mensaje claro. Usar exit code apropiado. CLI Flujo: Cargar config. Resolver variables de entorno. Validar config. Login. Leer Swagger. Descubrir endpoints. Ejecutar probe. Generar reportes. Terminar con exit code correcto. Dry run obligatorio Modo: --dry-run Debe: Autenticar. Leer Swagger. Descubrir endpoints. Clasificar endpoints. Generar reporte. No debe: Ejecutar requests de negocio. Ejecutar endpoints descubiertos. En dry-run solo se permiten requests a: Login configurado. Swagger/OpenAPI configurado. Autenticacion Implementar login contra auth.loginUrl . Debe: Enviar body configurado. Resolver tokenPath . Guardar JWT solo en memoria. Validar token recibido. Enmascarar token en logs y reportes. Si no existe token: Clasificar como auth_failed . Terminar con exit code 2 si impide continuar. Masking obligatorio Crear: src/masking.js Debe ocultar: Password. Authorization. JWT. Cookie. Set-Cookie. Connection strings. Ejemplo: eyJhbGc...masked No guardar body de login real en reportes. Si se reporta, debe estar sanitizado. OpenAPI / Swagger Leer: {baseUrl}{openApiUrl} Extraer: Path. Method. OperationId. Tags. Security. Query params. Path params. RequestBody. Responses. Deteccion auth Si Swagger indica JWT/Bearer: Endpoint protegido. Si Swagger no indica seguridad: Usar defaultRequiresAuth=true . Excepciones: Auth endpoints. Swagger endpoints. Payload factory Generar payload minimo desde schema: string -> "probe" integer -> 1 number -> 1 boolean -> true array -> un item generado object -> objeto con propiedades requeridas nullable -> null solo si esta permitido y no es required Especiales: NombreOriginal -> "probe.pdf" Extension -> ".pdf" TamanoBytes -> 1024 NumeroChunks -> 1 IdEmpresa -> 1 IdModulo -> 1 UsuarioId -> 1 Path params y query params Path params: id , idAlmacen , *Id -> 1 guid , requestId -> GUID generado string path param -> "probe" si no se puede resolver -> missing_path_param Query params: Required query params se generan desde schema. Optional query params se omiten por defecto. Si required query param no se puede resolver -> missing_required_schema . Content-Type handling Detectar: application/json multipart/form-data application/octet-stream text/plain Clasificar como: unsupported_content_type cuando no pueda ejecutarse de forma segura en el MVP. En este prompt, multipart/form-data y application/octet-stream deben clasificarse como unsupported_content_type salvo que el endpoint sea explicitamente permitido por config futura. Allowlist / denylist Soportar: allowlistEndpoints denylistEndpoints Ejemplo: {
  "probe": {
    "denylistEndpoints": ["/api/admin/*", "/api/jobs/*", "/api/internal/*"]
  }
} Endpoints excluidos: not_executable con razon: denylisted Regla metodos destructivos Con: {
  "probe": {
    "allowDestructiveMethods": false
  }
} Por defecto no ejecutar: DELETE Clasificar: not_executable Razon: destructive_method_disabled Nota: POST , PUT y PATCH pueden mutar datos. En este MVP se permiten para probe tecnico salvo que sean excluidos por denylist o por una configuracion futura allowMutatingMethods=false . Clasificacion resultados Clasificaciones: passed warning business_or_validation auth_failed unexpected_500 not_executable swagger_error missing_path_param unsupported_content_type missing_required_schema Reglas: 500 en prueba con token => falla critica si failOnUnexpected500=true . 401 con token valido en endpoint protegido => auth_failed . 400/404/409 con estructura success=false o errors => business_or_validation . Endpoint con params path imposibles de generar => missing_path_param . Endpoint con content type no soportado => unsupported_content_type . Endpoint excluido o destructivo no permitido => not_executable . Probes obligatorios Caso sin token Si requiere auth: Ejecutar request sin Authorization. Esperar 401 o 403 . Si responde 200 , reportar warning . Caso token valido Ejecutar con: Authorization: Bearer {token} Validar: No debe responder 401 . No debe responder 500 inesperado. Caso body vacio Para metodos con body ( POST , PUT , PATCH ): Enviar {} . No debe responder 500 . Reporte JSON Generar: reports/api-probe-{timestamp}.summary.json Debe incluir: runId environment baseUrl startedAt finishedAt status summary auth endpoints failures warnings Ejemplo endpoint: {
  "method": "POST",
  "path": "/api/test",
  "statusCode": 200,
  "durationMs": 123,
  "classification": "passed",
  "requestId": "REQ-123",
  "errorCode": null
} Reporte HTML Generar: reports/api-probe-{timestamp}.report.html Debe incluir: Resumen. Tabla endpoints. Filtros estado. Errores criticos. Metricas. Exit codes 0 = passed
1 = fallas criticas de ejecucion: unexpected_500 o auth_failed en endpoints protegidos
2 = error de config, auth inicial o swagger Seguridad obligatoria No imprimir password. No guardar JWT completo. No guardar body login real. No guardar secrets. No mutar BD. No ejecutar DELETE por defecto. Pruebas obligatorias Validar: Config invalida. Login fallido. Token faltante. Swagger invalido. allowDestructiveMethods=false . Masking. Clasificacion correcta. Reportes generados. Exit codes. Criterios de aceptacion Tools/e2e-agent existe. install funciona. probe funciona. dry-run funciona. Login funciona. Swagger leido. Endpoints descubiertos. Reportes JSON/HTML generados. Secretos enmascarados. DELETE no ejecutado por defecto. Exit codes correctos. Fuera de alcance Upload binario real. Almacenamiento documental completo. BD directa. Concurrencia. Cleanup automatico complejo. Guia de extension futura: ejemplo real almacenamiento documental Esta guia debe quedar documentada en el README.md de Tools/e2e-agent como orientacion para extender el MVP, pero no es obligatorio implementarla en este primer prompt. El objetivo de la guia es mostrar como el agente pasaria de probe tecnico a prueba E2E real sin que el usuario tenga que escribir prompts por flujo. 1. Deteccion del flujo El agente debe poder deducir que estos endpoints pertenecen a un mismo flujo: POST /api/gestor-documental/almacenamiento/upload-temporal/init
PUT  /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/{chunkIndex}
GET  /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status
POST /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete
POST /api/gestor-documental/almacenamiento La relacion se deduce porque: init devuelve RutaTemporalId y ArchivoTemporalId . chunk , status y complete consumen esos IDs. AlmacenarDocumentoRequest consume RutaTemporalId . Documentos[].ArchivoTemporalId consume el ArchivoTemporalId . 2. Comando esperado de usuario El usuario no debe escribir un prompt. Debe ejecutar: npm run e2e-agent -- --flow almacenamiento-documental --env local O en modo asistido: npm run e2e-agent Y seleccionar: Flujos detectados:
[1] almacenamiento-documental
[2] eliminar-documento
[3] prueba-tecnica-general 3. Preguntas minimas Si la configuracion o la BD no proveen todos los datos, el agente preguntaria: Seleccione gabinete:
[1] GAB_PRUEBAS
[2] GAB_DOCUMENTOS

Seleccione archivo:
[1] PDF pequeno
[2] TXT pequeno
[3] Ruta personalizada

Permiso de ejecucion:
[1] Crear documento de prueba y limpiar al final
[2] Crear documento de prueba y conservar
[3] Solo validar flujo hasta complete upload 4. Fixture de archivo La extension debe agregar: Tools/e2e-agent/fixtures/files/small.pdf
Tools/e2e-agent/fixtures/files/small.txt
Tools/e2e-agent/.tmp/ El agente debe: Leer archivo. Calcular bytes. Calcular SHA256 si aplica. Calcular numero de chunks. Subir contenido binario real. 5. Ejecucion paso a paso El flujo real debe ejecutar: Login. Validar token y claims requeridos. Inicializar upload temporal. Guardar RutaTemporalId , ArchivoTemporalId y ChunkSizeBytes . Dividir fixture en chunks. Subir chunks con Content-Type: application/octet-stream . Enviar header X-Total-Chunks . Consultar status. Completar upload temporal. Construir AlmacenarDocumentoRequest . Ejecutar POST /api/gestor-documental/almacenamiento . Validar success=true . Registrar recursos creados. Limpiar si el usuario autorizo y existe endpoint seguro. 6. Payload esperado para init {
  "NombreOriginal": "small.pdf",
  "TamanoBytes": 18432,
  "Extension": ".pdf",
  "HashSha256Esperado": "sha256-calculado",
  "NumeroChunks": 1
} 7. Payload esperado para almacenamiento {
  "NombreGabinete": "GAB_PRUEBAS",
  "RutaTemporalId": "{{rutaTemporalId}}",
  "NombreDocumento": "Documento E2E Storage",
  "RequestId": "e2e-storage-{{timestamp}}",
  "Documentos": [
    {
      "IdDocumento": "doc-e2e-001",
      "ArchivoTemporalId": "{{archivoTemporalId}}",
      "NombreOriginal": "small.pdf",
      "Extension": ".pdf",
      "NumeroPaginas": 1
    }
  ],
  "CamposIndexacion": [
    {
      "NombreCampo": "Asunto",
      "Valor": "Prueba E2E automatizada",
      "EsObligatorio": true
    }
  ],
  "Inventario": {
    "IdUsuarioGestion": "{{usuarioGestionId}}",
    "IdEmpresa": "{{idEmpresa}}",
    "Radicado": null,
    "FechaElaboracion": "{{fechaActual}}",
    "SegundoNombreDocumento": "Prueba E2E"
  },
  "Trd": null,
  "Expediente": null,
  "Workflow": null,
  "FullText": "Documento creado por prueba E2E automatizada",
  "NumeroPaginasDeclaradas": 1
} 8. Validaciones esperadas El flujo debe validar: Login exitoso. JWT presente. Claims requeridos disponibles. StorageEngineV2 activo o error clasificado como feature flag. init retorna RutaTemporalId y ArchivoTemporalId . Todos los chunks retornan success=true . status indica chunks recibidos. complete retorna estado completado. almacenar retorna success=true o error de negocio controlado. No hay 500 inesperado. 9. Reporte esperado El reporte debe incluir: {
  "flow": "almacenamiento-documental",
  "status": "passed",
  "context": {
    "gabinete": "GAB_PRUEBAS",
    "fixture": {
      "file": "fixtures/files/small.pdf",
      "sizeBytes": 18432,
      "sha256": "sha256-calculado"
    }
  },
  "createdResources": [
    {
      "type": "temporaryUpload",
      "rutaTemporalId": "RT-123",
      "archivoTemporalId": "AT-456",
      "cleanupStatus": "completed"
    },
    {
      "type": "document",
      "requestId": "e2e-storage-20260528-001",
      "cleanupStatus": "pending"
    }
  ]
} 10. Condiciones para automatizar sin preguntas El flujo puede correr en modo --no-interactive si la config contiene: {
  "flows": {
    "almacenamiento-documental": {
      "nombreGabinete": "GAB_PRUEBAS",
      "usuarioGestionId": 141,
      "idEmpresa": 1,
      "fixtureFile": "fixtures/files/small.pdf",
      "cleanup": "safe"
    }
  }
} Si falta algun dato requerido, en modo --no-interactive debe fallar con mensaje claro. En modo asistido debe preguntar. Instruccion final Implementar MVP del agente E2E tecnico garantizando: JWT. Swagger Discovery. Runtime Validation. Dry Run. Reporting. Security Hardening. Endpoint Classification. Compatibilidad con DocuArchi.Api . Sin operaciones destructivas por defecto.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-229-agente-pruebas-e2e.