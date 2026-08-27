# Diagrama de secuencia — Workflow / Terminar

**Contexto:** SCRUM-375 — `CONTRATOS-PREVIEW-TERMINAR-TAREA`
**Estado:** diseño arquitectónico derivado de la exploración consolidada.
**Alcance implementable actual:** sólo *preview* de transiciones. Los comandos de
escritura se representan para delimitar la arquitectura futura; no forman parte de
SCRUM-375.

## Secuencia canónica

```mermaid
sequenceDiagram
    autonumber
    actor U as Usuario autenticado
    participant UI as Cliente / UI
    participant API as Workflow API
    participant P as Servicio de preview
    participant T as Repositorio de tareas WF
    participant C as Repositorios de conectores
    participant R as Resolver especializado
    participant DA as Política y datos de Radicación
    participant X as Servicio de ejecución WF
    participant DB as Unidad transaccional WF + DA

    U->>UI: Selecciona tarea y solicita opciones
    UI->>API: GET /workflow/tareas/{idTarea}/transiciones<br/>Claims de identidad y permisos
    API->>P: Crear preview con contexto confiable

    alt idTarea inválido
        P-->>API: Error WORKFLOW_TASK_ID_INVALID
        API-->>UI: 400 sanitizado + requestId
    else idTarea válido
        P->>T: Consultar tarea activa, usuario WF y ruta efectiva
        alt tarea inexistente, cerrada o no seleccionable
            T-->>P: Sin tarea activa
            P-->>API: Error WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE
            API-->>UI: 404 sanitizado + requestId
        else tarea activa
            P->>P: Autorizar usuario desde claims
            alt usuario no autorizado
                P-->>API: Error WORKFLOW_TASK_ACCESS_DENIED
                API-->>UI: 403 sanitizado + requestId
            else usuario autorizado
                P->>C: Consultar conectores de la ruta y actividad efectivas
                Note over C: Ruta: actividades_disponibles_envio<br/>Flujo: wf_registro_conectores_actividades_envio_flujo_trabajo
                C-->>P: Conectores técnicos y flags con procedencia comprobada
                P->>DA: Consultar política funcional y requisitos de Radicación
                DA-->>P: Capacidades habilitadas y reglas verificables

                loop por cada capacidad/conector elegible
                    P->>R: Resolver opción de forma especializada
                    Note over R: Normal: configuración Ruta o Flujo<br/>Automatico: política + destino gestionado<br/>Reasignacion: caso de uso independiente
                    alt falta procedencia aprobada de una regla necesaria
                        R-->>P: Configuración incompleta
                        P-->>API: WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE
                        API-->>UI: 409 sanitizado + requestId
                    else opción resoluble
                        R-->>P: Opción segura, requisitos y destino permitido
                    end
                end

                P->>P: Emitir tokenVersion opaco del preview
                P-->>API: WorkflowTransitionPreview
                API-->>UI: 200 AppResponses<Preview>
                UI-->>U: Muestra sólo capacidades y destinos permitidos
            end
        end
    end

    rect rgb(240, 247, 255)
        Note over U,DB: Comandos posteriores: fuera del alcance de SCRUM-375
        alt Terminación Normal
            U->>UI: Elige conector Normal
            UI->>API: POST .../terminaciones<br/>idConector opaco + tokenVersion + Idempotency-Key
            API->>P: Recalcular preview y validar concurrencia
            P->>R: Resolver Normal desde Ruta o Flujo
            R-->>P: Reglas y destino válidos
            P->>X: Ejecutar terminación normal
            X->>DB: Validar reglas; cerrar tarea; crear sucesora;<br/>auditoría, idempotencia y outbox
            DB-->>API: Resultado de transición
            API-->>UI: 200 resultado Normal

        else Terminación Automatico con confirmación
            U->>UI: Confirma destino gestionado mostrado en preview
            UI->>API: POST .../terminaciones<br/>idConector + tokenVersion + confirmación + Idempotency-Key
            API->>R: Revalidar política, tarea y permisos
            R->>DA: Resolver destino gestionado en servidor
            DA-->>R: Usuario/grupo/actividad permitidos
            R->>X: Ejecutar como terminación Normal
            X->>DB: Cerrar tarea y crear sucesora con idTarea real
            DB-->>API: Resultado Normal con destino gestionado
            API-->>UI: 200 resultado de terminación

        else Reasignación
            U->>UI: Elige candidato y aporta motivo
            UI->>API: POST .../reasignaciones<br/>candidato opaco + tokenVersion + Idempotency-Key
            API->>R: Validar permiso, candidato, propietario y estado
            R->>DA: Validar/actualizar responsable de respuesta
            R->>X: Resolver actividad y actualizar Workflow
            X->>DB: Persistir WF + DA coordinadamente;<br/>balanceo, logs, auditoría e idempotencia
            DB-->>API: Resultado de reasignación
            API-->>UI: 200 resultado de reasignación

        else Final
            Note over UI,X: No se habilita en SCRUM-375.<br/>Requiere caso de uso, estado terminal y atomicidad aprobados.
            API-->>UI: Opción no ofrecida o 409 si falta configuración aprobada
        end
    end
```

## Decisiones que expresa el diagrama

- La UI nunca determina ruta, actividad, usuario de destino, grupo ni reglas; sólo
  envía identificadores opacos derivados del preview y el `tokenVersion`.
- `ConnectorSource` (`Ruta` o `Flujo`) es un dato técnico. La capacidad funcional se
  resuelve desde la política existente y mediante resolvers especializados; no se
  infiere de botones WebForms, nombres legacy ni de un checkbox del conector.
- Los flags de los conectores se exponen sólo cuando su significado y procedencia han
  sido confirmados. Ante una regla necesaria sin fuente aprobada, se bloquea de forma
  segura con `409 WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE`.
- `Automatico` no es silencioso: el backend calcula el destino, la UI lo muestra y el
  usuario confirma. La ejecución debe usar el identificador real de la tarea, nunca
  el patrón legacy que invocaba `Terminar_Tarea_Workflow` con `id_Tarea = 0`.
- `Reasignacion` es una operación separada porque afecta tanto Radicación como
  Workflow. `Final` queda explícitamente fuera de alcance hasta definir su semántica
  terminal, auditoría y unidad transaccional.

## Contrato de preview representado

`GET /api/workflow/tareas/{idTarea}/transiciones` devuelve
`AppResponses<WorkflowTransitionPreview>` con la tarea y contexto efectivos,
capacidades permitidas, conectores seguros, requisitos declarativos y un
`tokenVersion` opaco. Los errores de contrato son `400`, `403`, `404`, `409` y `500`,
siempre sanitizados e incluyendo `requestId`.
