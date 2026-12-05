# Diagramas incrementales

Cuatro vistas manuales requeridas para la interacción. Símbolos code corresponden al inventario. Operador/servidor son externos al alcance frontend; los conceptos no son clases inventadas. No certificación automática DOC/Roslyn.

## Flujo

```mermaid
flowchart TD
  external_operador["Operador: Preparar propuesta [external]"] --> code_ejecutar["ejecutar [code]"]
  code_ejecutar --> code_planificar["planificar [code]"]
  code_planificar --> code_campos["textoCampo y numero [code]"]
  code_campos --> concept_valido{"¿Campos válidos? [concept]"}
  concept_valido -->|No| code_rechazar["rechazarCampo [code]"]
  code_rechazar --> code_error["error: mensaje asociado [code]"]
  code_error --> concept_foco["Habilitar y enfocar campo [concept]"]
  concept_valido -->|Sí| code_solicitar["solicitar: payload existente [code]"]
  code_solicitar --> external_servidor["Servidor valida nuevamente [external]"]
```

## Secuencia

```mermaid
sequenceDiagram
  actor external_operador as Operador [external]
  participant code_ejecutar as ejecutar [code]
  participant code_planificar as planificar [code]
  participant code_texto as textoCampo [code]
  participant code_error as error [code]
  external_operador->>code_ejecutar: ejecutar(planificar)
  code_ejecutar->>code_planificar: planificar()
  code_planificar->>code_texto: textoCampo('portableMotivo', 250)
  code_texto-->>code_ejecutar: Error con campoId si vacío
  code_ejecutar->>code_error: error(e)
  Note over code_error: Mensaje y aria-invalid/aria-describedby
  code_ejecutar-->>external_operador: Habilita controles y enfoca motivo
```

## Componentes

```mermaid
flowchart LR
  code_controles["plantillas.js: handlers por acción [code]"] --> code_helpers["textoCampo, numero, rechazarCampo [code]"]
  code_helpers --> code_ejecutar["ejecutar y error [code]"]
  code_ejecutar --> code_estilos["asistente.html: rbac-error-campo, aria-invalid [code]"]
  code_controles --> code_solicitar["solicitar existente [code]"]
  code_solicitar --> external_http["HTTP local sin cambio [external]"]
```

## Estado del campo

```mermaid
flowchart LR
  concept_editando["Campo editado [concept]"] --> code_validar["textoCampo / numero [code]"]
  code_validar -->|Error| code_error["error: aria-invalid true [code]"]
  code_error -->|input o change| code_limpiar["limpiarErrorCampo [code]"]
  code_limpiar --> concept_editando
  code_validar -->|Correcto| concept_envio["Continuar comprobaciones y envío [concept]"]
```
