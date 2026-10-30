# 01-Casos-De-Uso — SCRUM-485

Convención: símbolos del código [code], actores externos [external], estados/casos funcionales [concept]. Alcance: preparación inicial del servicio; frontera HTTP y otras dependencias se documentan como contexto, sin inventar participantes de código.

```mermaid
flowchart TD
  external_actor["Radicador autenticado [external]"]
  code_servicio["RegistrarRadicacionEntranteService [code]"]
  concept_preparar["Preparar propietario inicial [concept]"]
  concept_rechazar["Rechazar configuración incompatible [concept]"]
  concept_omitir["Continuar modalidad sin Workflow [concept]"]
  external_actor --> code_servicio
  code_servicio --> concept_preparar
  code_servicio --> concept_rechazar
  code_servicio --> concept_omitir
```

UC-01 prepara el alta Workflow; UC-02 conserva modalidad sin Workflow; UC-03 diagnostica el rechazo.

Fuentes: `MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs`. Las firmas/propietarios y relaciones se contrastan con diagram-contract.json y 04-Funciones.md.
