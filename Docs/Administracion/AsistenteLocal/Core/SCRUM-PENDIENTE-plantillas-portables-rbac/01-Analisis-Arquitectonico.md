# Análisis arquitectónico: configuración administrativa portable

La solución recomendada consiste en transportar una definición de configuración y preparar un SQL nuevo al leer el destino. **El responsable se conserva para la auditoría; el destinatario se vuelve opcional.** El responsable se elige en el destino, sin limitar la reutilización de la definición.

Esta carpeta corresponde a una extensión independiente, todavía sin SCRUM real. Base funcional y documentación previa: [asistente HTML/PowerShell](../SCRUM-PENDIENTE-asistente-html-powershell/00-Indice.md). Los artefactos nuevos están en [el cambio OpenSpec](../../../../../openspec/changes/asistente-local-plantillas-portables-rbac/README.md). No se cambia la implementación en esta entrega de análisis.

## Hallazgos contrastados con el código

| Punto | Evidencia del componente actual | Implicación |
|---|---|---|
| Solicitud y modelo | PlanRbac.ps1, Crear-ModeloPlanRbac, exige actor.usuarioGestionId y, salvo verificar, operadorGestionId/motivo; siempre crea assignment | Quitar la pregunta HTML no vuelve opcional la asignación |
| Captura y relectura | Crear-PlanRbac/Releer-SnapshotPlan leen destinatario y responsable | Un despliegue de configuración debe leer solo actores pertinentes, sin ID 0/null inventado |
| Auditoría | PaquetesSql.ps1, Obtener-RegistrosPlan, escribe creado_por/asignado_por del modelo | El responsable debe resolverse en el destino; no debe eliminarse ni copiarse del origen |
| Protecciones SQL | Crear-CondicionesSnapshotSql comprueba DATABASE, VERSION, esquema y filas del snapshot | Reemplazar el nombre de la base y un ID no hace portable el paquete existente |
| Referencias SQL | Crear-ReferenciaRbac usa códigos para resolver algunas FK | Ya existe una base reutilizable; aun así el paquete completo sigue ligado al snapshot |
| Perfil compartido | sharedImpact cuenta miembros del perfil cuando agrega permisos | No asignar un usuario nuevo no elimina el impacto sobre los existentes |
| Verificación e informe | Crear-SqlVerificacionRbac/Comparar-PlanAplicadoRbac e InformesHtml.ps1 asumen destinatario | Deben distinguir configuración de asignación no solicitada |
| Árbol de revisión | Obtener-PlanPublico incorpora snapshot y nodos, pero no proyecta orderChanges en nodos existentes | Ajustar la proyección para que revisión y SQL muestren el mismo orden |
| Transporte | ServidorLocal.ps1, rutas cerradas y diagnóstico común | Añadir dos operaciones reutilizando sesión, CSRF, sanitización y correlación |
| Aislamiento | Todo el componente vive bajo Tools/administracion-local y está excluido del proyecto principal | La extensión conserva independencia respecto de compilación/publish de la API |

Los nombres y ubicaciones se contrastaron con archivos del checkout. Sus hashes están en `evidencias/analisis-fuentes.json`; existen cambios locales no representados por HEAD. Este análisis no certifica ejecución del comportamiento propuesto ni vuelve a certificar los PASS históricos.

## Decisión y alternativas

| Alternativa | Evaluación |
|---|---|
| Permitir responsable vacío o NULL | Pierde auditoría y no resuelve los demás acoplamientos. Descartada |
| Cambiar manualmente base e IDs del SQL exportado | Mantiene snapshot, equivalencias y datos de origen que pueden no corresponder. Descartada |
| SQL universal parametrizado | Traslada validaciones al momento de ejecución y complica errores/charset/impacto. Fuera de v1 |
| Plantilla declarativa + plan de destino | Conserva validaciones y auditoría, reutiliza el motor y permite transportar la configuración. Recomendada |

## Funcionamiento esperado para el operador

1. Define el menú, permisos y perfil, o elige el preset OCR. No necesita elegir personas para descargar la plantilla.
2. Lleva el JSON a la otra instalación e importa la definición.
3. Selecciona una conexión aprobada y el responsable de esa instalación. El motivo queda en el paquete; la cuenta MySQL sigue siendo otra identidad.
4. Deja desactivada «Asignar a un usuario ahora», o selecciona allí el destinatario. El responsable y destinatario pueden ser personas distintas.
5. Revisa equivalencias, reservas e impacto sobre los miembros actuales del perfil. Un perfil existente más amplio nunca se oculta como si fuera equivalente.
6. Genera el SQL de ese destino. El DBA ensaya/aplica por el procedimiento actual y el asistente verifica los registros posteriormente.

No se solicita una nueva etiqueta de ambiente después de seleccionar la conexión. El JSON no contiene IDs de origen ni operadores; el SQL final sí contiene los IDs reales del destino y las protecciones correspondientes. Las reservas son del destino. El proceso no crea automáticamente las tablas, los usuarios ni los permisos internos de las APIs OCR.

## Alcance y criterios de cierre

Dos rutas nuevas: POST /local/plantillas/validaciones y POST /local/despliegues/planes. Los contratos cerrados, reglas de equivalencia y límites están en [design.md](../../../../../openspec/changes/asistente-local-plantillas-portables-rbac/design.md). El asistente conserva HTML/PowerShell, sus ayudas y estilo visual, sin React ni compilación con la API.

La aceptación decisiva debe ejecutarse en dos bases Docker aisladas con los mismos códigos y distintos IDs: preparación sin asignación, preparación con destinatario, responsable diferente, perfil compartido, ensayo ROLLBACK, aplicación externa DBA, replay y verificación. Añadir conflictos y HTTP real Production con ERR-01..08. Mantener regresión de los cuatro recorridos anteriores.

La [lista de tareas](../../../../../openspec/changes/asistente-local-plantillas-portables-rbac/tasks.md) conserva todos los pasos pendientes. El cierre posterior debe aportar contratos/diagramas por endpoint, inventario de funciones y firmas reales, pruebas y hashes de esta implementación en esta carpeta. Las evidencias anteriores quedan enlazadas, sin mezclarlas con las nuevas.

## Normas y estado de revisión

- ERR-01..08 aplica a las nuevas rutas y al comportamiento extendido de paquetes/verificación; revisión de ejecución **pendiente**, no certificada por OpenSpec.
- LEG-01..08 para métodos C# no aplica al alcance previsto; nombres/ayuda y semántica PowerShell/JavaScript requieren revisión manual al implementar.
- DOC-01..08 orienta el contraste documental; el validador C#/Roslyn no certifica PowerShell/JavaScript. No se adopta un marcador de cumplimiento que no corresponda al componente.
- No se publica, mergea, modifica CI ni se aplican cambios a bases en este análisis.
