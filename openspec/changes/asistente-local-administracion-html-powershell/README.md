Vigente D-18: corrección de collations y bloqueo de validaciones incompletas. [Evidencia propia](../../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-collations/README.md). La prueba real anterior de SELECT global no cubría los SET de acumulación; ahora se prueban con el cliente MySQL5.1.

Estado vigente D-17: SQL autónomo compacto, con medición antes/después y evidencia propia en [SCRUM-PENDIENTE-sql-compacto](../../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-compacto/README.md). Conserva templateVersion4 y los controles de D-16; las descripciones de validación por columna siguientes son históricas.

# Estado vigente: SQL autónomo — D-16

Los paquetes nuevos (`templateVersion: 4`) generan los cuatro SQL autónomos. Cada uno configura sus personas;00 cierra el diagnóstico,02 valida y aplica/revierte con transacción propia y03 consulta sin sesión heredada. Las instrucciones anteriores de conexión compartida son históricas para paquetes previos. [Operación y evidencia actuales](../../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-autonomo/README.md).

# Asistente local de Administración — HTML y PowerShell

Estado: **implementación local en DocuArchiCore**. El progreso se registra en
tasks.md y los resultados ejecutados en la documentación propia. El asistente
consulta con SELECT; la aplicación SQL de aceptación ocurre solo en un fixture
Docker mediante un cliente DBA separado.

## Lectura del cambio

| Artefacto | Contenido |
|---|---|
| [Exploración](exploracion.md) | Acuerdos, fuentes reales, estado del RBAC, proveedor MySQL y límites del prototipo. |
| [Propuesta](proposal.md) | Objetivo, capacidades nuevas, alcance y exclusiones. |
| [Diseño](design.md) | Decisiones D-01..D-18, componentes, lectura, planes, SQL, reporte y pruebas. |
| [Contrato local](contrato-local.md) | Ocho rutas HTTP, sesión del operador, entradas/salidas y errores. |
| [Runtime local](specs/admin-assistant-local-runtime/spec.md) | Inicio, dependencias, sesión, lectura, límites y evidencia. |
| [Planificación RBAC](specs/admin-assistant-rbac-planning/spec.md) | Conexión, esquema, identidades, menú, permiso, perfil y snapshot. |
| [Paquetes SQL](specs/admin-assistant-sql-packages/spec.md) | SQL completo, reservas, ensayo, reporte y verificación posterior. |
| [Flujo HTML](specs/admin-assistant-html-workflow/spec.md) | Recorridos web, preguntas, árbol, edición, accesibilidad y límites. |
| [Tareas](tasks.md) | 110 tareas con estado, área, origen D/RQ y verificación. |
| [Matriz de trazabilidad](trazabilidad.md) | Cobertura de decisiones y requisitos, incluidos los incrementos D-16/RQ-46..48. |
| [Revisión arquitectónica](architecture-review.json) | Dictamen ERR-01..08 y referencias a código, pruebas y evidencia real. |
| [Validación de planificación](evidence/planning-validation.json) | Evidencia histórica de la fase de propuesta; no se reutiliza como aceptación runtime. |
| [Documentación de implementación](../../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-asistente-html-powershell/00-Indice.md) | Manual, contratos, inventario, diagramas, pruebas y límites. |

## Límites que permanecen

- El navegador y PowerShell consultan con SELECT y preparan archivos. El DBA
  revisa y ejecuta manualmente; no hay botón/endpoint para aplicar SQL.
- Windows PowerShell 5.1 es el runtime inicial; proveedor aprobado y comprobado,
  sin depender de React/Node para utilizar la herramienta.
- La herramienta se ejecuta y distribuye por separado: no participa en el build
  ni publish de la API y no depende de sus bin/obj ni de la API iniciada.
- Crear un menú no implementa su pantalla ni la autorización de sus APIs.
- Los scripts y evidencias anteriores de SCRUM-453 son antecedentes, no el
  paquete documental ni el dictamen del trabajo nuevo.
- El identificador SCRUM nuevo está pendiente; no se ha inventado uno ni se ha
  cambiado Jira. La carpeta documental propia es
  `Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-asistente-html-powershell/`.

## Validación y siguiente fase

```powershell
openspec.cmd validate asistente-local-administracion-html-powershell --strict
openspec.cmd status --change asistente-local-administracion-html-powershell
```

La validación OpenSpec comprueba forma y consistencia de artefactos. La aceptación
de ejecución se registra por separado en la documentación propia; no certifica
autenticación, pantallas ni autorizaciones del producto. El cambio no se archiva
ni publica automáticamente al terminar la implementación local.

## Personas configurables en SQL — D-15

Tareas17/RQ-43..45 modifican exclusivamente las salidas SQL: variables de responsable/destinatario configuradas en00, selladas para02 y consultadas en03. No alteran formularios ni APIs. [Manual, alcance y evidencia propios](../../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-variables-personas-sql/README.md). Si se editan IDs SQL, el verificador HTTP sigue comparando el plan inicial; usar03 con las variables aplicadas.

## Extensión posterior de menús reutilizables

El catálogo portable y la preparación sin destinatario se documentan en [su cambio propio](../asistente-local-plantillas-portables-rbac/README.md). Las evidencias de esta carpeta son históricas para su fecha/hash; las fuentes actuales compartidas se verifican en la extensión, sin mezclar los resultados nuevos con esta implementación original.
