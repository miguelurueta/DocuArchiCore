# Casos de uso implementados

Un único GET implementa UC-01 y sus alternativas UC-02 a UC-08. No hay confirmación, envío ni formulario React implementado por esta entrega. Los casos se detallan en [02-Modelo-De-Requerimientos.md](../02-Modelo-De-Requerimientos.md).

Convención: [code] es un tipo real resuelto con Roslyn; [external] es actor externo; [concept] es estado, dato o decisión conceptual. Los conceptos no son clases ni enums. Véase [convención y alcance](../08-Validacion-Documentacion.md).

```mermaid
flowchart TD
    external_Cliente["Cliente HTTP autenticado [external]"]
    code_PreparacionRespuestaController["PreparacionRespuestaController [code]"]
    concept_UC1["UC-01 Consultar preparación y políticas [concept]"]
    concept_UC2["UC-02 Rechazar entrada inválida [concept]"]
    concept_UC3["UC-03 Denegar acceso al contexto [concept]"]
    concept_UC4["UC-04 Detectar conflicto de tarea o ruta [concept]"]
    concept_UC5["UC-05 Mostrar bloqueos funcionales [concept]"]
    concept_UC6["UC-06 Releer y recalcular referencia [concept]"]
    concept_UC7["UC-07 Propagar lectura fallida de forma segura [concept]"]
    concept_UC8["UC-08 Cancelar lectura cooperativa [concept]"]
    external_Cliente --> code_PreparacionRespuestaController
    code_PreparacionRespuestaController --> concept_UC1
    code_PreparacionRespuestaController --> concept_UC2
    code_PreparacionRespuestaController --> concept_UC3
    code_PreparacionRespuestaController --> concept_UC4
    code_PreparacionRespuestaController --> concept_UC5
    code_PreparacionRespuestaController --> concept_UC6
    code_PreparacionRespuestaController --> concept_UC7
    code_PreparacionRespuestaController --> concept_UC8
```

## Trazabilidad de fuentes

- `DocuArchi.Api` / `Controllers/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaController.cs`.
