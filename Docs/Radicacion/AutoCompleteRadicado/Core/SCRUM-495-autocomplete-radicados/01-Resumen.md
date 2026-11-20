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

Validación ejecutada: 67 pruebas controladas HTTP Production/repositorio/DI/OpenAPI y 225 regresiones focales aprobadas, más 18 pruebas del runner y 6 de perfiles. La corrida de entrada/salida incluye 30 casos reales con MySQL local, login y oráculo SQL. La tarea 8.5 añadió cinco casos reales de cambio de usuario, con actores 141/140, oráculos, logs correlacionados y snapshots iguales. Ambas corridas están aprobadas; ver [pruebas y comandos](07-Pruebas.md) y [aceptación por frontera](Evidencias/aceptacion-e2e.json). La revisión global y el cierre del flujo siguen pendientes.

Con autorización específica del usuario, se cambió únicamente la marca predeterminada de la plantilla saliente 69 de 0 a 1, en transacción y con una fila afectada. La entrante 67 y todas las demás filas de configuración permanecieron iguales; ver [ajuste ejecutado](Plan-Ajuste-Saliente.md). Para 8.5 se localizó y validó una cuenta ya existente: Gestión 140, radicador 25, misma empresa/módulo/alias, sin crear cuentas ni modificar permisos. Su configuración permanece privada y sin valores de contraseña; ver [perfil B](Evidencias/perfil-b-e2e-8.5.json). EXPLAIN mostró escaneos, filesort y subconsultas dependientes; las medidas locales no acreditan escala de producción.

Estado del flujo: tareas 8.5 y 8.8 completadas, 63/67. La entrega development se renovó sobre el checkpoint `04ec57462d255620a10d219238fb4ad1d6e12af9` y siete repositorios, con build exitCode 0, antes de ejecutar la nueva E2E. Revisión global, validación del conjunto final, publicación/CI/merge y cierre Jira siguen pendientes. Las evidencias anteriores se conservan separadas con sus fechas y fuentes.

Antecedentes: [SCRUM-55](../../SCRUM-55-Diagramas.md), [prompt original BE-05](../../../../Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-05-autocomplete-radicados.md), [resolver SCRUM-491](../../../../Architecture/Radicacion/Core/SCRUM-491-resolucion-documental-compartida/Traspaso-BE02-BE05.md). Los cambios, contratos y evidencias de SCRUM-495 permanecen en esta carpeta propia; no reemplazan los de implementaciones anteriores.

Exclusiones: React, Docker, migraciones, índices nuevos, reparación automática de datos y cambios en APIs de alta/detalle. Los riesgos y límites están en [09 — Riesgos y compatibilidad](09-Riesgos-Y-Compatibilidad.md).
