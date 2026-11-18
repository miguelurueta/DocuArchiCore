# Prueba automática de arquitectura y documentación Email

## Alcance y resultado local

Se revisaron 81 archivos del alcance explícito de [43-Revision-Arquitectura-Email.md](43-Revision-Arquitectura-Email.md), con 1.033 entradas de declaración por archivo: 100 entradas de clase (93 clases distintas, por las partes de clases parciales), 19 interfaces, tres enumeraciones, 264 métodos, diez funciones locales, 34 constructores, 547 propiedades y 56 campos. Es un inventario estructural, no 1.033 capacidades funcionales. El catálogo manual contiene 17 casos de uso y el directorio de controladores Email contiene un endpoint público.

Resultado de la revisión inicial: **22 pruebas .NET aprobadas, cero fallidas, cero omitidas**; **37 pruebas Node aprobadas, cero fallidas**. La batería Node incluye 14 pruebas nuevas (un caso válido y 13 defectos introducidos) y los contratos anteriores. La batería .NET inicial incluye nueve pruebas nuevas y 13 existentes. Las ejecuciones de exportación del inventario no se cuentan como pruebas de aceptación adicionales. La ampliación de esquema textual y su ejecución posterior se detallan al final.

Entorno comprobado: .NET SDK 10.0.401 y Node v24.12.0. El workflow existente usa setup-node 22; no se afirma que la ejecución local haya usado esa versión ni que esta revisión se haya ejecutado remotamente en GitHub. Las dependencias Mermaid, jsdom, yaml y Roslyn ya existían; no se añadió un paquete de aplicación ni se cambió la lógica del backend.

## Comandos reproducibles

Desde DocuArchiCore, con los repositorios hermanos presentes y sus referencias de proyecto disponibles:

```powershell
npm.cmd --prefix Tools/documentation-tests ci --ignore-scripts --no-audit --no-fund
npm.cmd --prefix Tools/documentation-tests test
dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --filter "FullyQualifiedName~DocumentationDiagramsContractTests" --logger "trx;LogFileName=documentation.trx"
```

Esta revisión reutilizó node_modules y paquetes restaurados existentes. El comando .NET final ejecutado tras compilar fue:

```powershell
dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --no-build --no-restore --filter "FullyQualifiedName~DocumentationDiagramsContractTests" --verbosity quiet --logger "trx;LogFileName=documentation-final.trx" --results-directory .local/email-tests/documentation-review
```

No usar `--no-build` en un checkout nuevo o con binarios pendientes de recompilar. Durante el desarrollo de la prueba también se compiló el proyecto de pruebas; las últimas recompilaciones usaron `-p:BuildProjectReferences=false` porque las bibliotecas ya se habían compilado y no se modificó código de aplicación. El análisis semántico vuelve a resolver la fuente del alcance, no acepta silenciosamente una firma obsoleta del snapshot.

Resultado público resumido: `Evidencias/architecture-documentation/validation.json`. El TRX y log completos locales se conservan en `.local/email-tests/documentation-review/`; no se publican perfiles ni credenciales.

## Qué comprueba

`tests/EmailRepository.Tests/EmailArchitectureDocumentationContractTests.cs` usa la infraestructura xUnit existente y las referencias Roslyn del SDK fijado por global.json. Crea una compilación semántica de los archivos del alcance, resuelve símbolos/atributos/tipos y falla si no puede compilar/resolver esa fuente. Los ensamblados de dependencias sirven para resolver las fronteras compartidas.

Compara el inventario explícito con las declaraciones actuales, no solo con cadenas encontradas en .cs. Comprueba clase/interfaz propietaria, archivo, repositorio, nombres cualificados, aridad genérica, sobrecargas, parámetros y modificadores, opcionalidad, retornos, nulabilidad, propiedades required y anotaciones. Incluye clases parciales y funciones locales con identidad del método contenedor. Los campos y propiedades posicionales declarados también se inventarían; no convierte miembros sintetizados del compilador en APIs públicas adicionales.

Las huellas de los archivos se normalizan como UTF-8/LF para evitar diferencias puramente CRLF/LF. Un cambio de fuente obliga a revisar el snapshot. Las identidades de funciones locales no dependen de offsets físicos de líneas, por lo que no cambian solo por terminadores de línea.

Las filas legibles de `07-Inventario-Email-Completo.md` se comprueban contra parámetros, retorno, propietario y archivo. Se verifican también filas de validación de propiedades y verbo/ruta/autorización de los endpoints a partir de atributos resueltos. Los tests anteriores continúan comprobando contratos compilados de SCRUM-242/244/245/246.

`Tools/documentation-tests/validate-email-architecture.mjs` tiene una lista independiente de nueve diagramas requeridos, carga `email-diagrams.json`, analiza Mermaid y examina su AST. Detecta nodos no inventariados, etiquetas CODE inconsistentes, actores que intentan eludir resolución, llamadas sin binding, métodos de clase sin referencia, archivos ausentes y relaciones de interfaz/base inconsistentes. Verifica los archivos de trazabilidad, identidades, parámetros y retornos contra el inventario que la prueba .NET acaba de contrastar con fuente.

El validador Node aislado es una comprobación documental contra snapshot; **por sí solo no demuestra que el snapshot corresponda al código actual**. La aceptación estructural requiere además la prueba .NET. La prueba falla con archivo, símbolo y motivo. Los tests negativos alteran ausencia, sintaxis, tipos, propietario, parámetros, retornos, sobrecarga, nodos, llamadas, miembros de clase, categoría externa y relaciones; también se prueban required/anotaciones y nombres iguales en espacios de nombres distintos.

## Integración en CI existente

No se creó un workflow paralelo ni se omiten gates. `Tools/documentation-tests/package.json` añade los nuevos casos a `npm test`. `test-reconstructed-workspace.ps1` sigue copiando la documentación y las pruebas al workspace reconstruido y ejecuta npm y el filtro `FullyQualifiedName~DocumentationDiagramsContractTests`, que incluye la nueva clase. El script elimina EMAIL_DOCS_EXPORT antes de validar: exportar no es aprobar.

Se actualizaron los nombres descriptivos de los pasos/jobs existentes en `.github/workflows/multirepo-backend-build.yml` y `reusable-multirepo-backend-build.yml`. Tanto el camino documental como el camino backend reutilizan el mismo script y la composición multirepo definida por manifest. No se certifica una composición distinta de la que se pruebe realmente.

**CI remoto pendiente:** no se publicó ni ejecutó un run de GitHub para esta revisión. El último reintento registrado en el documento 41 no inició pasos por facturación/límite de gasto. Debe publicarse la composición definitiva y ejecutar estos contratos allí; la aprobación local no equivale a aprobación remota ni autoriza merge/Jira Done.

## Actualización controlada del inventario

Solo después de revisar cambios reales de implementación:

```powershell
$env:EMAIL_DOCS_EXPORT='1'
dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --filter "FullyQualifiedName~EmailSourceInventoryAndAllRequiredDiagramsMatchSemanticCode"
Remove-Item Env:EMAIL_DOCS_EXPORT
python Tools/documentation-tests/render-email-inventory.py
```

Se exporta a `.tmp/email-source-inventory.json` y el renderer actualiza JSON y tablas. Revisar el diff, actualizar manualmente los diagramas/casos afectados y repetir la aceptación con EMAIL_DOCS_EXPORT ausente. No aceptar automáticamente un snapshot nuevo para esconder una regresión o sustituir revisión arquitectónica.

## Inconsistencias corregidas y pendientes

- Resumen anterior indicaba activación de adjuntos pendiente sin distinguir evidencia manual posterior y despliegue en otro servidor: ahora se separan.
- Las secuencias anteriores resumían persistencia, preparación y settlement con etiquetas conceptuales: ahora separan HTTP, consumo, adjuntos y recuperación con métodos reales y firmas exactas.
- Se separan estado HTTP ENVIANDO, estado persistido PUBLICADO y aceptación inicial ACS ENVIADO; no se representan entrega, apertura o certificación inexistentes.
- Se distinguen MessageBus en memoria, transporte Azure real y clases alojadas en el host API. Se elimina la lectura implícita de que hay otro microservicio Worker o una cola física fija por el nombre lógico/telemetría.
- Certimail se representa como adaptador bloqueado. La fuente de adjuntos denegada por defecto, la ausencia de upload/webhook/reproceso público y la diferencia entre DLQ broker y tabla quedan explícitas.
- Inventario anterior cubría un subconjunto Worker. Se conserva para compatibilidad y se enlaza al inventario integral del alcance; DTOs no conectados no se presentan como funcionalidades completas.

Pendientes: ejecución remota sobre SHAs definitivos; revisión de disponibilidad/configuración de cualquier otro entorno; módulos de frontend, autenticación completa, DBconexion y autorización por gabinete/trámite fuera del alcance. Las rutas generales de Dapper se inventarían, pero no se afirma revisión funcional de todos sus consumidores. Los comentarios XML heredados se conservan como fuente descriptiva; no se usan por sí solos para inferir comportamiento.

**Límite esencial:** estas pruebas validan existencia y correspondencia estructural. No prueban por sí solas la fidelidad completa de cada comportamiento ni la cobertura de todos los casos de uso. La revisión manual de fuente, las pruebas funcionales y la validación operativa permanecen como evidencias distintas. Las tareas de publicación/cierre del SCRUM siguen abiertas.

## Ampliación: esquema de cajas en texto

Se agregó `Esquemas-Texto/01-Flujo-Tecnico-Email-Completo.txt`, con decisiones HTTP, transacción, idempotencia, adjuntos y continuación asíncrona, sin modificar los nueve archivos anteriores de Diagramas. El nuevo espacio conserva su propio README y contrato. Se añadieron 52 referencias de firmas y 36 mapeos de códigos.

`AdditionalTextSchemeHasCurrentSignaturesAndActualHttpMappings` exige el archivo, contrasta las firmas con el inventario semántico, comprueba el auxiliar de claims y ejecuta el `MapStatus` compilado con resultados simulados. No usa Azure ni DB. El filtro de CI existente incluye automáticamente esta nueva prueba, manteniendo separada la lista de nueve diagramas.

Resultado posterior: **23 pruebas .NET aprobadas, cero fallidas y cero omitidas**. TRX: `.local/email-tests/documentation-review/text-scheme-final.trx`. El comando es el mismo filtro documental, con `--logger "trx;LogFileName=text-scheme-final.trx"`. Los 37 casos Node de la revisión anterior no se suman ni se declaran reejecutados por esta ampliación; la validación de los nueve diagramas sí vuelve a ejecutarse dentro de la batería .NET.

La comprobación byte a byte mediante SHA-256 y el resultado están en `Evidencias/architecture-documentation/text-scheme-validation.json`. El nuevo esquema debe revisarse al finalizar futuros cambios de implementación; actualizar un contrato no sustituye comprobar sus decisiones contra el código.


## Alcance de esta copia de entrega

Esta copia se contrasta con las bibliotecas locales preparadas, no con los archivos sucios del proyecto de trabajo. Conserva EMAIL_COMPANY_REQUIRED, CancellationToken opcional y la sobrecarga histórica de IServiceDespachoCorreo. El motor sin adjuntos delega al método transaccional con lista vacía; no existe InsertRelatedCoreAsync en esta composición. Los 23/37 resultados previos corresponden al proyecto principal: la evidencia propia de esta composición se registra por separado. Los diagramas del proyecto principal permanecen intactos.
