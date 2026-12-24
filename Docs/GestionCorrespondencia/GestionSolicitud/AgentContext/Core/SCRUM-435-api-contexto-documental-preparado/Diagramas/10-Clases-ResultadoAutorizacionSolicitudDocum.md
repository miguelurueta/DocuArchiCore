# 10-Clases-ResultadoAutorizacionSolicitudDocum

Alcance explícito SCRUM-435; detalle de decisiones y delegaciones en [Flujo-Tecnico-Operacion.txt](Flujo-Tecnico-Operacion.txt). La API consume el orquestador preparado. El indexador conserva su recorrido separado; no se ejecuta desde la lectura HTTP.

```mermaid
classDiagram
direction TB
class code_ResultadoAutorizacionSolicitudDocumental["ResultadoAutorizacionSolicitudDocumental [code]"]
code_ResultadoAutorizacionSolicitudDocumental : +ResultadoAutorizacionSolicitudDocumental(anterior)
code_ResultadoAutorizacionSolicitudDocumental : +HandleAsync(next, context, policy, authorizeResult) Task
```

Firmas completas, tipos de parámetros, atributos JSON y obligatoriedad declarada: [inventario](../04-Funciones.md). El constructor no devuelve valor. Los miembros implícitos del compilador no se inventan como campos declarados.
