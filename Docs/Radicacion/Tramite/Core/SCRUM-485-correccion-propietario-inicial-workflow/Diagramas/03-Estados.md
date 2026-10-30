# 03-Estados — SCRUM-485

Convención: símbolos del código [code], actores externos [external], estados/casos funcionales [concept]. Alcance: preparación inicial del servicio; frontera HTTP y otras dependencias se documentan como contexto, sin inventar participantes de código.

```mermaid
flowchart TD
  concept_pendiente["Preparación pendiente [concept]"]
  code_servicio["RegistrarRadicacionEntranteService [code]"]
  concept_apto["Contexto inicial validado [concept]"]
  concept_rechazo["Rechazo sin escrituras [concept]"]
  concept_reuso["Tarea existente conservada [concept]"]
  concept_nueva["Tarea nueva con actor validado [concept]"]
  concept_pendiente --> code_servicio
  code_servicio --> concept_apto
  code_servicio --> concept_rechazo
  concept_apto --> concept_reuso
  concept_apto --> concept_nueva
```

Los estados son conceptuales; no se crean valores de tabla. El registro conserva estado y marcador iniciales. No representa cierre 0 a 2 ni envío posterior.

Fuentes: `MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs`. Las firmas/propietarios y relaciones se contrastan con diagram-contract.json y 04-Funciones.md.
