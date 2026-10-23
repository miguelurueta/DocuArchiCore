# FE-10 — Administración de política OCR por gabinete

## Rol y objetivo

Actuar como senior React. Implementar una vista reutilizable de política OCR de almacenamiento sobre los servicios compartidos, separada de configuración histórica de solo lectura. No crear backend, motor, worker, almacén paralelo de políticas ni nombres de API supuestos.

Leer y aplicar [contrato común de administración](../Contrato-Administracion-Historica-Nucleo-OCR.md). Este prompt debe viajar con ese contrato. Repo destino: `D:/imagenesda/React/DocuArchiCore.react`.

## Dependencias obligatorias

SCRUM-450 congela rutas/DTOs/permisos; SCRUM-453 entrega API real y ejemplos HTTP/OpenAPI. FE-01/07 aportan integración y seguridad cuando se inserte en Administrador; el componente no importa páginas históricas ni entidades de respuesta. Usar DI/adaptador de servicios y gabinete autorizado conforme al patrón real React. BE-16 integra menú solo si procede por el alcance aprobado; no asignar una ruta definitiva ni claim por analogía. La vista no queda accesible a través de un permiso histórico como sustituto del permiso compartido.

Antes de implementar registrar ruta/método, request/response, casing, ámbito, concurrencia, permiso, estados/errores, versión y commit de 453. Si faltan, dejar integración bloqueada y documentar lo pendiente; mocks solo para desarrollar/probar componentes, nunca para declarar entrega operativa.

## Comportamiento requerido

1. Obtener gabinetes mediante fuente autorizada existente. El servidor determina base/ámbito; no permitir introducir alias, tabla, ruta física ni IDs libres como autorización.
2. Mostrar política base, override de gabinete (heredar/habilitar/deshabilitar), valor efectivo, procedencia, versión de concurrencia y permisos disponibles conforme al DTO publicado. No mezclar con Enabled del worker o IsActive de perfil.
3. Guardar cambios mediante API de 453, con valores permitidos y token de concurrencia real. Requerir motivo cuando lo exija el contrato. Ante conflicto, conservar edición local, recargar versión y solicitar decisión del usuario; no sobreescribir silenciosamente.
4. Mostrar impacto: deshabilitar no borra resultados existentes ni revoca permisos; habilitar no dispara backfill. La pausa operativa es distinta; no inventar botones para pausa/reintento/backfill sin contrato y permiso explícitos. No detener trabajos en curso desde cliente.
5. Separar éxito del guardado de política del progreso OCR. Mostrar exclusión por política, pendiente, procesamiento y fallos únicamente si el contrato expone esos estados. No convertir OCR pendiente en error de almacenamiento.
6. Cancelar solicitudes y limpiar caché/selección al cambiar ámbito/gabinete o perder permisos; claves de caché incluyen identidad autorizada. Guardado exitoso invalida consultas pertinentes y vuelve a leer valor efectivo. No hacer actualizaciones optimistas que aparenten política aplicada sin confirmación.
7. Error ambiguo/timeout: releer política antes de reenviar. No reintentar mutaciones automáticamente salvo garantía explícita de idempotencia. Mostrar errors[].UserMessage y diagnóstico seguro según infraestructura existente; no registrar respuestas completas, texto documental ni secretos.
8. Estados UI: carga, vacío, sin acceso, error de lectura, edición, guardando, conflicto y confirmado. Navegación/recarga no ejecuta mutaciones. FE-05 conserva consulta histórica; el control compartido puede reutilizarse desde otros módulos con las mismas autorizaciones.

## Pruebas y aceptación

Vitest/Testing Library según stack existente: mapping del DTO publicado, herencia/override, ausencia de permiso, conflicto, timeout ambiguo, cambio de gabinete, invalidación de caché, controles independientes de worker/perfil y no backfill implícito. Playwright/E2E contra API real de 453: dos gabinetes, permisos distintos, concurrencia, persistencia del valor efectivo y ausencia de acceso cruzado. Registrar comandos y resultados; no usar mocks como prueba de autorización del backend.

No modificar el normalizador global de errores salvo infraestructura ya acordada y compatible. Aplicabilidad: consumidor frontend, sin API nueva en esta entrega; referenciar evidencia ERR-01..08 de 453 y probar el comportamiento React ante respuestas reales. Cualquier cambio de contrato backend requiere su propio alcance y revisión.

## Documentación y entrega

Carpeta técnica propia identificada por SCRUM en la convención real frontend: alcance, componentes, contrato consumido, permisos, estados, pruebas y límites; enlazar documentación de 450/453 sin sobrescribirla. Actualizar guía y referencias del módulo. Entregar rutas modificadas, commits fuente/destino y evidencia. No inventar ID Jira ni declarar integrado mientras falte el contrato implementado.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Alcance: consumir contratos publicados; no implementar APIs .NET ni modificar contratos backend desde esta entrega. Reutilizar tratamiento de errores existente, mostrar mensaje funcional autorizado y correlación segura; probar compatibilidad con módulos existentes. La evidencia ERR-01..08 del proveedor se enlaza, no se certifica desde React.

## DOCUMENTACION TECNICA Y VERIFICACION

Crear carpeta técnica propia por SCRUM según convención del repo React, con 01-Resumen.md, 02-Cambios-Tecnicos.md, 04-Contratos.md, 05-Pruebas.md y 06-Observabilidad.md. Documentar funciones, parámetros, retorno y errores, rutas/DTOs/permisos consumidos y commits backend. Inventariar pruebas existentes antes de extenderlas. Ejecutar build/typecheck y pruebas unit/focal Vitest y E2E Playwright según impacto; reportar comandos y límites, sin confundir mocks con API real. No registrar passwords, tokens, SQL sensible ni contenido documental. Entregar archivos, contratos consumidos, evidencia y bloqueos.
