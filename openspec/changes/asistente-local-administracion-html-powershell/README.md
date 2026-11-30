# Asistente local de Administración — HTML y PowerShell

Estado: **artefactos propuestos, implementación pendiente**. Un repositorio de
implementación: DocuArchiCore. No se ha ejecutado SQL ni instalado dependencias
como parte de esta propuesta.

## Lectura del cambio

| Artefacto | Contenido |
|---|---|
| [Exploración](exploracion.md) | Acuerdos, fuentes reales, estado del RBAC, proveedor MySQL y límites del prototipo. |
| [Propuesta](proposal.md) | Objetivo, capacidades nuevas, alcance y exclusiones. |
| [Diseño](design.md) | Decisiones D-01..D-09, componentes, lectura, planes, SQL, reporte y pruebas. |
| [Contrato local](contrato-local.md) | Ocho rutas HTTP propuestas, sesión del operador, entradas/salidas y errores. |
| [Runtime local](specs/admin-assistant-local-runtime/spec.md) | Inicio, dependencias, sesión, lectura, límites y evidencia. |
| [Planificación RBAC](specs/admin-assistant-rbac-planning/spec.md) | Conexión, esquema, identidades, menú, permiso, perfil y snapshot. |
| [Paquetes SQL](specs/admin-assistant-sql-packages/spec.md) | SQL completo, reservas, ensayo, reporte y verificación posterior. |
| [Flujo HTML](specs/admin-assistant-html-workflow/spec.md) | Recorridos web, preguntas, árbol, edición, accesibilidad y límites. |
| [Tareas](tasks.md) | 48 tareas pendientes, con área, origen D/RQ y verificación. |
| [Matriz de trazabilidad](trazabilidad.md) | Cobertura de las nueve decisiones y los 25 requisitos. |
| [Revisión arquitectónica preparada](architecture-review.json) | ERR-01..08 pendientes de implementación y evidencia real; no es aprobación runtime. |
| [Validación de planificación](evidence/planning-validation.json) | Comandos, resultados, cobertura y hashes del alcance revisado. |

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
  cambiado Jira. La carpeta documental de implementación se resolverá bajo
  `Docs/Administracion/AsistenteLocal/Core/` según el diseño.

## Validación y siguiente fase

```powershell
openspec.cmd validate asistente-local-administracion-html-powershell --strict
openspec.cmd status --change asistente-local-administracion-html-powershell
```

Completar los cuatro artefactos hace el cambio apto para iniciar implementación.
No completa ninguna de las tareas de producto ni acredita pruebas del servidor
local propuesto. La siguiente fase utiliza este cambio con `opsx:apply`.
