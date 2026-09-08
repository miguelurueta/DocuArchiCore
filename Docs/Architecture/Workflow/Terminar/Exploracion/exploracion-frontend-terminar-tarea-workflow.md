# Exploración frontend: terminar una tarea de Workflow

**Estado:** exploración; no autoriza implementación.  
**Fecha:** 2026-08-14  
**Alcance:** consumidor React de la nueva capacidad `Workflow / Terminar`.

## Conclusión

El consumidor correcto es `D:\imagenesda\GestorDocumental\DocuArchiCore.react`, y el primer punto de integración es **Radicación / Documentos**.

La cadena existente lleva una tarea de Workflow al flujo documental de Radicación: al tomar un radicado pendiente se navega a `RADICACION_ROUTES.documentos(idEstadoRadicado)`; `RadicacionPostRegistroPage` instala el contexto documental y `CapDocument` recibe `idTareaWorkflow`. Ese identificador ya se entrega a `RadicacionDocumentosPanel`, que compone las capacidades de `documentalWorkbench`.

No existe todavía una UI React que consulte o ejecute la terminación Workflow en este punto. La nueva capacidad debe ser un módulo reutilizable `src/modules/Workflow/Terminar/`, compuesto visualmente como una región de Documentos, sin reemplazar el panel ni la lista documental existente.

```text
Tomar radicado pendiente
  -> /dashboard/radicacion/registro/:idEstadoRadicado/documentos
    -> RadicacionPostRegistroPage + RadicacionDocumentosProvider
      -> CapDocument (recibe idTareaWorkflow)
        -> RadicacionDocumentosPanel / documentalWorkbench (documentos existentes)
        -> Workflow / Terminar (nueva región reutilizable)
             -> preview API -> selección de conector -> comando idempotente
```

## Evidencia observada

| Área | Evidencia | Consecuencia para el nuevo flujo |
|---|---|---|
| Entrada | `useTomarRadicadoPendiente` navega, después de tomar el pendiente, a `RADICACION_ROUTES.documentos(idEstadoRadicado)`. | La capacidad se inicia en Documentos de Radicación, con la tarea ya asociada al estado documental. |
| Contexto | `RadicacionDocumentosContext` expone `idTareaWorkflow` e `idRutaWorkflow` obtenidos del contexto documental de Radicación. | Sólo `idTareaWorkflow` identifica la tarea candidata para el preview; el módulo reutilizable no deriva conectores desde la ruta. |
| Composición | `CapDocument` entrega `idTareaWorkflow` e `idRutaWorkflow` a `RadicacionDocumentosPanel`. | `CapDocument` o su región de Documentos es el adaptador consumidor apropiado; conserva la ruta y condiciones actuales. |
| Núcleo documental | `src/modules/documentalWorkbench` es el núcleo reutilizable de documentos y su lista usa `AppTreeTable`. | La terminación se añade en una región separada; no sustituye `RadicacionDocumentosPanel`, `DocumentalWorkbench` ni `AppTreeTable`. |
| Lista de transiciones | No existe un renderer actual para conectores de terminación en Radicación. | La nueva lista debe usar el `AppTable` compartido, mediante adaptadores de `Workflow / Terminar`. |
| Módulo Workflow | Ya existe `src/modules/Workflow`, pero no una capacidad `Terminar`. | Crear `src/modules/Workflow/Terminar/` con API pública independiente del consumidor. |
| HTTP y errores | El repositorio usa `clienteApi`, React Query y `shared/api/appResponseError.ts` para mensajes sanitizados. | Reutilizar esta frontera para preview y comando; no crear cliente ni parser de errores propios. |
| Datos operativos | No existe un contrato React de terminación en el flujo documental. | No inventar radicado, fecha, adjuntos, destinatario, certificado ni reglas locales; los datos del nuevo flujo provienen de contratos Radicación/Workflow. |

## Límites de responsabilidad

```text
React
  muestra preview autorizado, requisitos y errores seguros
  propone idConector y campos expresamente permitidos
  conserva tokenVersion e Idempotency-Key opacos
  bloquea doble clic y refresca tras resultado confirmado

API Workflow
  resuelve tarea, ruta, actividad, destino, permisos y conectores
  vuelve a validar reglas, token e idempotencia
  decide flags, atomicidad, auditoría, DA, outbox y notificaciones
```

El frontend no recibe ni calcula alias, usuario efectivo, ruta, actividad destino, estado, permisos, flags, modo de consistencia, SQL, configuración de correo ni destinatarios derivados. Un `idConector` es una propuesta; nunca una autorización.

## Brechas que deben cerrarse antes de escritura

1. El preview de Backend 01 debe exponer un `tokenVersion` opaco o un mecanismo equivalente para que el comando de Backend 03 pueda hacer control de concurrencia. React no lo inventa.
2. Debe definirse el contrato de los datos funcionales permitidos por cada regla y qué evidencia documental persistida de Radicación puede validar el backend. Una selección o archivo local no satisface por sí solo una regla.
3. Negocio debe decidir la correspondencia entre las acciones legacy **Finalizar**, **Archivar** y los conectores declarativos `Normal`/`Final` para el flujo de Radicación. No se deben mantener botones fijos por semejanza de nombre.
4. `Automatico` y `Reasignacion` no tienen política de comando aprobada. La UI sólo puede mostrarlos como no disponibles o diferidos hasta contrato posterior.
5. La confirmación, certificado y correo sólo pueden presentarse si el API los confirma. El frontend no informa entrega de correo ni genera un certificado operativo local.

## Serie propuesta

| Prompt | Dependencia backend | Resultado frontend |
|---|---|---|
| FE-01 | BE-01 y BE-02 | Preview tipado y selector dinámico `AppTable` de conectores, sin escritura. |
| FE-02 | BE-02 y contrato de datos funcionales | Presentación segura de requisitos y preparación de confirmación sin mocks. |
| FE-03 | BE-03, G-01 y G-04 | Transición `Normal` idempotente, control de concurrencia y refresco de Radicación/Documentos. |
| FE-04 | BE-05, D-03 y D-05 | Confirmación y resultado específico para conector `Final`. |
| FE-05 | BE-07 | Estados de rollout, errores, pruebas y observabilidad de cliente. |

Los Prompts 04 y 06 de backend no habilitan por sí mismos una acción React: eventos, outbox y notificaciones son responsabilidad del servidor. El cliente sólo podrá presentar estado seguro que un contrato posterior exponga.
