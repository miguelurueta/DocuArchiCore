# Agrupación visual de Swagger — 2026-12-12

Identificador local: `SIN-TICKET-2026-12-12-agrupacion-swagger`. El usuario autorizó expresamente realizar este ajuste sin crear un ticket. Antecedentes: [guía de APIs](../API_GUIDELINES.md), [inventario histórico](../API_INVENTORY_LEGACY.md) y [reglas de Swagger](../../Core/Skills/backend-architecture-review-skill-draft.md).

## Cambio

`DocuArchi.Api/Program.cs`, dentro de `TagActionsBy`, subdivide las operaciones antes etiquetadas como `CrossCutting`. Se conserva el mecanismo de etiquetas existente y su clasificación por ruta HTTP normalizada a minúsculas. Las etiquetas con puntos son secciones independientes; no introducen navegación jerárquica.

| Etiqueta | Operaciones | Rutas existentes |
|---|---:|---|
| Administracion.Seguridad.Rbac | 18 | `/api/administracion/seguridad/rbac/...` |
| ProcesamientoDocumental.Almacenamiento | 11 | `/api/document-processing/storage/...` |
| ProcesamientoDocumental.Trabajos | 2 | `/api/document-processing/jobs` y descendientes |
| Cuenta.Acceso | 7 | `/api/accout/...` |
| Cuenta.Menu | 1 | `/api/Menu/...` |
| Seguridad | 1 | `/api/seguridad/...` |
| TablasDinamicas | 4 | `/api/ui/dynamic-table/...` y `/api/{modulo}/ui/table/...` |
| Correo | 1 | `/api/correo/...` |
| Workflow.Exportacion | 1 | `/api/AppTable/export` |
| Utilidades | 1 | `/WeatherForecast` |

La rama de reserva conserva `CrossCutting` para rutas transversales sin clasificación específica. Las 47 operaciones siguen incluidas en los documentos `v1` y `cross-cutting`, con los mismos nombres y direcciones de los seis documentos Swagger. Los otros cuatro documentos y sus etiquetas se conservan. El alcance productivo es una sola modificación de `Program.cs`; controladores, carpetas, rutas HTTP, contratos, autorización y manejo de errores mantienen su configuración.

Implementación publicada: [DocuArchi.Api PR 275](https://github.com/miguelurueta/DocuArchi.Api/pull/275), commit revisado `23479ba0b1965055fb5714ef44a8cbce1cb75132`. La evidencia local siguiente conserva los hashes de las fuentes y ensamblados comparados; la validación remota de GitHub tiene su propio resultado en el PR.

El PR 275 se fusionó como `d91993e76f9ce940cf92753b3bf0744cfeff6248`, con CI aprobada y árbol Git idéntico al commit revisado. La validación de la documentación fija sus siete SHA en `openspec/changes/sin-ticket-2026-12-12-agrupacion-swagger/build-manifest.json`. Este manifiesto propio evita la selección automática de un snapshot histórico de SCRUM-241 observada en el primer intento de CI. Conserva los perfiles backend/documentación y los workflows existentes; no crea un ticket ni modifica el manifiesto histórico.

## Validación

La herramienta local genera antes/después a partir de los dos bloques reales de `AddSwaggerGen`, extraídos literalmente del archivo original y del archivo aplicado. La captura anterior se obtuvo antes de aplicar y se conserva; la captura final usa el ensamblado recompilado. Usa ApiExplorer, todos los controladores compilados de la API y los filtros Swagger existentes, incluidos los de preparación de respuesta registrados por `AddGestionCorrespondenciaRespuesta`. Se configura el entorno como `Production` y se genera la documentación sin arrancar el host ni invocar operaciones de negocio.

La comparación profunda permite diferencias exclusivamente en las etiquetas de cada operación y en el catálogo raíz de etiquetas. Este último se valida aparte: contiene únicamente nombres y coincide exactamente con las agrupaciones de operaciones. Todos los demás campos JSON deben ser iguales, incluidos esquemas, cuerpos, parámetros, códigos de respuesta, seguridad y metadatos de documento.

| Documento | Rutas | Operaciones |
|---|---:|---:|
| v1 | 179 | 185 |
| radicacion | 44 | 46 |
| workflow | 10 | 10 |
| gestor-documental | 64 | 65 |
| gestion-correspondencia | 17 | 17 |
| cross-cutting | 44 | 47 |

Los documentos por dominio son subconjuntos de `v1`; sus conteos no se suman como operaciones únicas. Evidencia propia: [comparación OpenAPI y compilación](evidencias/regresion-openapi.json). Las capturas JSON completas, el comparador y el generador ejecutable quedan disponibles localmente en `.tmp/swagger-grupos-sin-ticket/` del coordinador.

Comandos desde el coordinador:

```powershell
dotnet build ../DocuArchi.Api/DocuArchi.Api.csproj --configuration Debug --no-restore --nologo --verbosity quiet
dotnet build .tmp/swagger-grupos-sin-ticket/harness/ComparacionSwagger.csproj --no-restore --nologo --verbosity quiet
dotnet .tmp/swagger-grupos-sin-ticket/harness/bin/Debug/net10.0/ComparacionSwagger.dll ../DocuArchi.Api/bin/Debug/net10.0 .tmp/swagger-grupos-sin-ticket/documentos despues
node .tmp/swagger-grupos-sin-ticket/comparar.cjs
```

## Revisión y límites

- [LEG-01 a LEG-08](../../Core/REGLA-LEGIBILIDAD-METODOS.md): el ajuste está dentro de una lambda existente, sin introducir ni modificar firmas de métodos, interfaces o constructores. La revisión semántica comprueba el alcance por prefijos, el orden de las reglas y la reserva existente; el identificador local `ruta` describe el dato evaluado.
- [ERR-01 a ERR-08](../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md): `not_applicable`, porque se modifica exclusivamente la clasificación documental y se comprueba la igualdad del contrato y de seguridad fuera de etiquetas. No se crean APIs ni se altera el diagnóstico HTTP.
- La comparación acredita la correspondencia de los seis documentos generados, no la ejecución completa del host ni todos los comportamientos de negocio. No se ejecutó navegador ni se verificaron generadores externos de SDK que deriven nombres de clases desde las etiquetas.
- Los archivos locales ajenos de configuración de la API se preservan por hash. La evidencia identifica los archivos y hashes revisados, sin incluir sus contenidos.
