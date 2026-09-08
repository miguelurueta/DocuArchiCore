# Diagrama de casos de uso — Workflow / Terminar

**Contexto:** SCRUM-375 — `CONTRATOS-PREVIEW-TERMINAR-TAREA`
**Propósito:** delimitar los actores, capacidades y relaciones del flujo nuevo a
partir de la exploración consolidada.

> **Alcance vigente.** Sólo `Consultar transiciones disponibles` pertenece a
> SCRUM-375. Las capacidades de escritura están modeladas para conservar la frontera
> arquitectónica, pero son casos de uso posteriores y no se habilitan ahora.

## Diagrama

![Diagrama de casos de uso de Workflow / Terminar](diagrama-casos-de-uso-workflow-terminar.svg)

El SVG anterior es la versión visual autocontenida. El código PlantUML siguiente se
conserva como fuente editable del mismo modelo.

```plantuml
@startuml
left to right direction
skinparam packageStyle rectangle
skinparam shadowing false

actor "Usuario autenticado" as Usuario
actor "Servicio de identidad\ny claims" as Identidad
actor "Radicación\n(política y datos)" as Radicacion

rectangle "Workflow / Terminar" {
  usecase "Consultar transiciones\ndisponibles\n<<SCRUM-375>>" as Preview
  usecase "Validar identificador, tarea activa\ny ruta/actividad efectivas" as TareaActiva
  usecase "Autorizar acceso a la tarea" as Autorizar
  usecase "Resolver conectores técnicos\nRuta / Flujo" as Conectores
  usecase "Resolver política funcional\ny requisitos verificables" as Politica
  usecase "Construir preview seguro\n(capacidades, requisitos, destino\ny tokenVersion opaco)" as ConstruirPreview
  usecase "Bloquear por configuración\no procedencia incompleta\n(409)" as Bloqueo409

  package "Casos de uso futuros — fuera de SCRUM-375" {
    usecase "Ejecutar terminación\nNormal" as Normal
    usecase "Recalcular preview y validar\nconcurrencia, reglas e idempotencia" as Revalidar
    usecase "Cerrar tarea y crear\ntarea sucesora" as Sucesora
    usecase "Ejecutar terminación\nAutomático con confirmación" as Automatico
    usecase "Resolver destino gestionado\nen servidor" as DestinoGestionado
    usecase "Reasignar tarea y respuesta" as Reasignar
    usecase "Validar permiso, candidato,\npropietario y motivo" as ValidarReasignacion
    usecase "Coordinar actualización\nde Workflow y Radicación" as Coordinar
    usecase "Ejecutar finalización\nterminal" as Final
    usecase "Definir estado terminal,\natomicidad y auditoría" as DefinirFinal
  }
}

Usuario --> Preview
Identidad --> Autorizar
Radicacion --> Politica

Preview .> TareaActiva : <<include>>
Preview .> Autorizar : <<include>>
Preview .> Conectores : <<include>>
Preview .> Politica : <<include>>
Preview .> ConstruirPreview : <<include>>
Bloqueo409 .> Preview : <<extend>>\n[regla necesaria sin fuente aprobada]

Usuario --> Normal
Normal .> Revalidar : <<include>>
Normal .> Sucesora : <<include>>

Usuario --> Automatico
Automatico .> Revalidar : <<include>>
Automatico .> DestinoGestionado : <<include>>
Automatico .> Normal : <<include>>\n[destino confirmado]
Radicacion --> DestinoGestionado

Usuario --> Reasignar
Reasignar .> ValidarReasignacion : <<include>>
Reasignar .> Coordinar : <<include>>
Radicacion --> Coordinar

Usuario --> Final
Final .> DefinirFinal : <<include>>
Radicacion --> DefinirFinal

note bottom of Preview
El cliente sólo recibe y envía identificadores opacos.
No decide ruta, actividad, usuario/grupo destino ni reglas.
end note

note bottom of Automatico
No es una ejecución silenciosa: el usuario confirma
el destino calculado por el backend. Usa idTarea real.
end note

note bottom of Final
No habilitado: actividad_final legacy no prueba una
finalización sin sucesora ni una unidad transaccional válida.
end note
@enduml
```

## Lectura arquitectónica

- El usuario autenticado sólo puede consultar opciones permitidas y, en los casos
  futuros, seleccionar una capacidad ya validada. El backend conserva la autoridad
  sobre el contexto de Workflow y las reglas.
- El preview incluye validación de tarea activa, autorización, conectores de `Ruta` o
  `Flujo`, política funcional y requisitos con procedencia comprobada. Una
  configuración incompleta no se oculta ni se asume como normal: se informa con
  `409 WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE`.
- `Normal`, `Automático`, `Reasignación` y `Final` no son variantes intercambiables
  de un único método. Automático reutiliza la terminación normal sólo después de
  resolver y confirmar un destino gestionado; reasignación coordina Radicación y
  Workflow; final requiere un diseño terminal independiente.
- El diagrama no introduce una nueva tabla de clasificación funcional: la decisión
  consolidada es reproducir de forma segura la política funcional existente desde sus
  fuentes reales. `ConnectorSource` sigue siendo exclusivamente origen técnico.
