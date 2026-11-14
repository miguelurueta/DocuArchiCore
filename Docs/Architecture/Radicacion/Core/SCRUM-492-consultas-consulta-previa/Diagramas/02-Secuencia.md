# SCRUM-492 — Secuencia

[Inventario](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md). Diagrama del código local, sin declarar aceptación completa.

```mermaid
sequenceDiagram
participant external_fachada as Fachada autenticada existente [external]
participant code_estructura as ConsultaPreviaRadicadoEstructuraService [code]
participant code_seleccion as SeleccionConsultaPreviaService [code]
participant code_catalogo as ICatalogoSeleccionConsultaPreviaRepository [code]
external_fachada->>code_estructura: GetEstructuraAsync(idPlantilla: long, tipo: string, defaultDbAlias: string, usuarioId: long, requestId: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.ConsultaPrevia.ConsultaPreviaRadicadoEstructuraDto>>
code_estructura->>code_seleccion: ConsultarOpcionesSeleccionConsultaPreviaAsync(idPlantilla: long, nombreCampo: string, alias: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Radicacion.ConsultaPrevia.OpcionSeleccionConsultaPrevia>>
code_seleccion->>code_catalogo: ConsultarOpcionesCampoSeleccionAsync(idPlantilla: long, nombreCampo: string, alias: string, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.Radicacion.ConsultaPrevia.RegistroSeleccionConsultaPrevia>>
code_catalogo-->>code_seleccion: [concept] Registros actuales del campo y plantilla
Note over code_seleccion: [concept] Agrupación Trim y OrdinalIgnoreCase, menor ID y equivalencias
alt catálogo correcto
code_seleccion-->>code_estructura: [concept] Opciones Value y Label sin duplicados
code_estructura-->>external_fachada: [concept] Control select, equals y Opciones
else fallo o ambigüedad
code_seleccion-->>code_estructura: [concept] Diagnóstico tipado y causa interna
code_estructura-->>external_fachada: [concept] Envelope seguro del catálogo HTTP existente
end
```
