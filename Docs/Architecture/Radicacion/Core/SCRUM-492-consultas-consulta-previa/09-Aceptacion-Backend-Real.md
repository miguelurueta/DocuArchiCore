# Aceptación backend con datos existentes

Esta ejecución continúa la implementación de [SCRUM-492](01-Resumen.md). Usa la API completa en Production, autenticación real y MySQL local existente. El descubrimiento de escenarios y los oráculos SQL parten de configuración, esquema e índice documental, independientemente del resolver productivo. No modifica documentos ni crea configuraciones para fabricar escenarios.

| Plantilla | Dirección | Tabla real | Documentos observados al iniciar | Operaciones |
|---|---|---|---:|---|
| 67 | Entrante | RAD_GESTION | 947 | Query, detalle, autocomplete |
| 69 | Saliente | RAD_GESTIONSALIENTE | 436 | Query, detalle, autocomplete |

Los conteos corresponden al inicio de esta ejecución; la evidencia anterior de selecciones conserva sus propios conteos y fecha. No se reemplaza su oráculo por estos valores.

El runner reproduce las tres pruebas existentes para cada plantilla:

```powershell
node Tools/e2e-agent/run-scrum492-consulta-previa-real.cjs --live --current-test-db --plantillas 67,69
```

Cada prueba Node agrupa varias solicitudes y comprobaciones. Query compara con SQL filas, COUNT, filtros de texto, orden y paginación. Detalle descubre una identidad contrastada con el índice y recupera sus campos directamente. Autocomplete compara valores distintos, orden y HasMore; aplica una sugerencia al query y contrasta su total con SQL. Los seis runners agregados no equivalen a seis solicitudes HTTP.

La [evidencia de lecturas](Evidencias/aceptacion-lecturas-reales.json) conserva resultado, comandos, hashes de runners, unidad de siete repositorios e integridad de los documentos seleccionados, su índice, configuración de plantillas y consecutivos. Los datos se mantienen en memoria para comparar; el reporte público conserva hashes. La [aceptación agregada](Evidencias/aceptacion-e2e.json) distingue los casos aprobados de los pendientes y enlaza los reportes originales.

La [preparación de copia](Evidencias/aceptacion-copiar-lectura.json) usa un host propio nuevo y ejecuta `POST /api/radicacion/consulta-previa/copiar-datos` como primera operación de negocio, sin query previo. El documento 381 pertenece a la plantilla saliente 69. La respuesta 200 conserva identidad y asunto contrastados contra SQL; origen, referencia y consecutivos comprobados no cambian. Origen y destino usan la misma plantilla. No acredita copia entre direcciones ni reparación de identidades especiales de BE-04. La evidencia identifica comando local y hash del script efectivamente ejecutado.

El primer intento de exportación del oráculo excedió el búfer de Node antes de arrancar la API. Se conserva en [el intento inicial](Evidencias/aceptacion-lecturas-intento-01.json) y [su diagnóstico](Evidencias/diagnostico-oraculo-buffer.json). El ajuste amplía únicamente el búfer del runner; no cambia la API ni los datos.

La [regresión ampliada](Evidencias/regresion-backend-ampliada.json) aprobó 213 casos controlados de las clases explícitas afectadas, incluidos once casos nuevos de aislamiento e identidad. Incluye las 161 pruebas focales; no deben sumarse como conjuntos independientes. El primer filtro demasiado amplio incluyó accidentalmente un fixture histórico con contenedor: 387 aprobadas, 12 omitidas y un fallo conservado en [su reporte](Evidencias/regresion-backend-ampliada-intento-01.json). Ese fallo sigue sin resolver; no se repara el fixture para aprobar SCRUM-492. La revisión de siete archivos clave confirmó igualdad con las bases observadas, sin afirmar reproducción runtime del baseline. Las pruebas reales anteriores usan la base local existente.

La [matriz controlada](10-Revision-Cobertura-Controlada.md) quedó contrastada y las tareas 6.3/6.4 completas. Una [lectura actual de configuración y conteos](Evidencias/casos-reales-pendientes-verificacion.json) volvió a comprobar seis plantillas: ninguna inactiva con documentos y ninguna tabla compartida. El usuario confirmó que cada configuración tiene su propia tabla: compartir tabla no aplica al dominio y no se exige como E2E. Query queda aceptado con las dos tablas reales acreditadas. El usuario autorizó excluir del cierre el histórico inactivo, que permanece no ejecutado. La aceptación corresponde al alcance real operativo y a esa exclusión expresa; la revisión arquitectónica y la publicación conservan sus gates. Los cambios de React están revertidos y su corrección se entrega mediante [FE-06](../AutocompleteRadicadosYDetalleDocumental/prompt/Frontend/FE-06-operadores-seleccion-consulta-previa.md), sin ejecución ni aceptación UI vigente en este SCRUM backend.
