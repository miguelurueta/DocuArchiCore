# Resumen de implementación — SCRUM-495

El nuevo `POST /api/radicacion/radicados/autocomplete` busca un fragmento literal del consecutivo dentro de la plantilla operativa seleccionada y devuelve identidad documental y contexto. Atiende Radicación entrante/saliente; no utiliza los filtros configurables de Consulta Previa.

La búsqueda autenticada valida contexto, dirección y plantilla antes de leer. Reutiliza el resolver SCRUM-491 y la selección operativa SCRUM-496. Devuelve hasta 20 sugerencias ordenadas con `hasMore`; una identidad ambigua produce 409 sin resultados parciales. No crea documentos, relaciones ni consecutivos.

| Repositorio | Responsabilidad |
|---|---|
| DocuArchi.Api | Controller, filtro local de binding y composición DI. |
| MiApp.Services | Caso de uso, selección, proyección y diagnóstico seguro. |
| MiApp.Repository | Consulta parametrizada, esquema e identidad documental. |
| MiApp.Models | Criterios y resultados internos. |
| MiApp.DTOs | Request y ocho campos de cada sugerencia; respuesta paginada. |
| DocuArchiCore | Pruebas, runner real, OpenSpec y esta documentación. |
| DocuArchiCore.Abstractions | Dependencia reutilizada, sin cambios productivos del ticket. |

El [inventario completo](04-Funciones.md) identifica cada archivo, función, constructor, propiedad, parámetro y retorno. La [tabla técnica](03-Cambios-Tecnicos.md) explica las piezas, su DI y el acceso a datos. El [contrato HTTP](05-Contratos-Api.md) fija camelCase en DTO nuevos y conserva AppMeta/AppError PascalCase; el [traspaso frontend](06-Documento-Tecnico-Frontend.md) permite integrar sin cambiar contratos históricos.

Validación ejecutada: 67 pruebas controladas HTTP Production/repositorio/DI/OpenAPI y 225 regresiones focales aprobadas. La nueva corrida incluye 30 casos reales con MySQL local, login real y oráculo SQL: entrantes y salientes, detalle de ambas identidades, errores y ausencia de escrituras comprobados. La corrida de dos direcciones está aprobada; la aceptación global sigue **parcial** por aislamiento con otro contexto autorizado. Ver [pruebas y comandos](07-Pruebas.md).

Con autorización específica del usuario, se cambió únicamente la marca predeterminada de la plantilla saliente 69 de 0 a 1, en transacción y con una fila afectada. La entrante 67 y todas las demás filas de configuración permanecieron iguales; ver [ajuste ejecutado](Plan-Ajuste-Saliente.md). Tres perfiles disponibles representan un único contexto; no se inventó un segundo usuario. EXPLAIN mostró escaneos, filesort y subconsultas dependientes; las medidas locales no acreditan escala de producción.

Estado del flujo: implementación y entrega development realizadas localmente; revisión global, aceptación real completa, publicación/CI/merge y cierre Jira pendientes. La entrega development se renovó y verificó sobre el checkpoint e4936f6 y siete repositorios; el build terminó con exitCode 0. La nueva E2E y la reubicación conservan evidencias históricas separadas, sin atribuirles las ejecuciones nuevas.

Antecedentes: [SCRUM-55](../../SCRUM-55-Diagramas.md), [prompt original BE-05](../../../../Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-05-autocomplete-radicados.md), [resolver SCRUM-491](../../../../Architecture/Radicacion/Core/SCRUM-491-resolucion-documental-compartida/Traspaso-BE02-BE05.md). Los cambios, contratos y evidencias de SCRUM-495 permanecen en esta carpeta propia; no reemplazan los de implementaciones anteriores.

Exclusiones: React, Docker, migraciones, índices nuevos, reparación automática de datos y cambios en APIs de alta/detalle. Los riesgos y límites están en [09 — Riesgos y compatibilidad](09-Riesgos-Y-Compatibilidad.md).
