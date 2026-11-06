## Context

### D-06 — Integración local autorizada 2026-11-05

El usuario autorizó continuar con el traspaso revisado al checkout principal. Integra exclusivamente el delta487 de14archivos conservando los cambios485, nueve archivos de tests y documentación propia487. La segregación inicial de worktrees se conserva como antecedente; esta fase construye la combinación principal y registra resultados nuevos. El contexto vigente se actualiza en openspec/context/multi-repo-context.md. La prueba autorizada es el envío del radicado2600496700128/tarea1114/conector258, previa reconciliación del503anterior y reconsulta de versión/estado. Conservar la intención y no repetir automáticamente mutaciones. Las otras variantes, proveedor SQL Server físico y revisión integral siguen pendientes; no publicar ni mergear.

Ver proposal.md. Se contrastaron el Prompt 18 y la descripción Jira SCRUM-487 (lectura 2026-11-04), el resolvedor manual y el store DA. Este último filtra por tarea/estado y no acredita el contexto inicial. El motor existente reconcilia idempotencia antes de preparar, bloquea el origen, crea exactamente un estado Normal/Final y exige una fila DA afectada.

## Context Reference

`openspec/context/multi-repo-context.md` registra siete worktrees y sus bases. Servicios prepara el plan; repositorio consulta y persiste; API compone DI y conserva contrato; el coordinador contiene especificación, pruebas y documentación. SCRUM-485 permanece intacto y aporta el productor separado.

## Goals / Non-Goals

**Goals:** acreditar y coordinar exclusivamente el envío inicial manual; demostrar compatibilidad ordinaria, final y gestionada con evidencia actual.

**Non-Goals:** cambiar alta, fechas históricas, selección previa, React, bandejas, módulos de documentos/respuesta ni el cierre simple. No introducir otra API o bandera de cliente.

## Decisions

### D-01 Lectura explícita de contexto manual

Agregar una capacidad interna específica en Workflow/Terminar, conservando el repositorio gestionado existente. La primera lectura DA no filtra por estado y consulta solamente ID, tarea y estado, sin tablas de identidad/configuración: permite distinguir ausente, pendiente, activo y enviado sin exigir esas tablas a Workflow puro/posterior. Únicamente para un origen inicial activo se consulta autorización ampliada: vínculo único, IDs de plantilla/tipo, configuración manual mediante las reglas canónicas, relación del actor Gestión con radicador y permiso de plantilla. LEFT JOIN conserva evidencia de configuración faltante; cardinalidad >1 rechaza. Se compara también el vínculo entre ambas lecturas para no preparar un envío si la fila o su estado cambiaron durante esa clasificación.

La procedencia inicial exige que el estado seleccionado sea el único estado persistido de la tarea. Una actividad posterior solo excluye DA cuando su vínculo único ya está en 2, existe un estado anterior y el marcador actual es 0. Una fila histórica no autoriza un envío inicial. Workflow sin vínculo DA y marcador 0 conserva ausencia de actualización; un fallo de consulta nunca equivale a ausencia. Sin alias DA, se preserva el consumidor Workflow puro con marcador 0; marcador 1 exige contexto y falla si falta. La dependencia se registra siempre en DI de producción; su parámetro opcional mantiene la construcción compatible de consumidores internos existentes, sin permitir aprobar marcador 1 cuando falta.

Alternativas descartadas: quitar solo el if (deja DA activo), usar marcador como autorización (insuficiente), reutilizar consulta gestionada filtrada en 0 (oculta pendientes/enviados), aceptar parámetros DA del cliente (rompe frontera de confianza).

### D-02 Snapshot interno y revalidación transaccional

El plan manual adjunta un contexto tipado de los hechos autorizados a TrustedRadicacionStateTransition. El store revalida ese contexto con lecturas de bloqueo parametrizadas usando la conexión/transacción existente, antes del UPDATE DA. La lectura compara propietario, permiso, plantilla/tipo/configuración y procedencia. Se exige que el origen siga siendo el primero y que únicamente se haya creado el estado previsto por el motor; los cambios producen conflicto y rollback. El UPDATE mantiene estado esperado 0 y destino 2 y exactamente una fila afectada. ManagedDestination no lleva ese snapshot y conserva su recorrido.

Reutilizar dialectos y topología existentes; encapsular SQL especial de bloqueo en Repository. MySQL usa FOR UPDATE y una capacidad de sesión serializable exclusivamente cuando el plan lleva contexto inicial manual: ReadCommitted no protege la aparición de vínculos fantasma. El recorrido ordinario/gestionado conserva ReadCommitted. SQL Server conserva su sesión y usa UPDLOCK/HOLDLOCK, que protege el rango de las consultas involucradas. No emular atomicidad entre conexiones ni habilitar proveedores no soportados. El gate exige tablas adicionales de contexto transaccionales solo para el nuevo plan manual.

### D-03 Integración Normal/Final

Resolver una vez el contexto después de validar tarea y conector; ambas ramas consumen el mismo resultado. Conservar evaluación documental, resolución de destino, forma del estado Final, selección nula del sucesor y marcador 0 persistidos por el motor. No cambiar el resolvedor canónico de conectores ni FindSelectedActiveAsync.

### D-04 Errores y compatibilidad

Contrato existente POST /api/workflow/tareas/{idTarea}/terminaciones, consumido por React. Mantener codes/messages/status existentes para categorías vigentes; añadir causas técnicas tipadas para ausencia/ambigüedad, propietario, pendiente, configuración y origen. Reutilizar WorkflowTerminationDiagnostics, catálogo/factory y logs correlacionados; no transportar textos de proveedor. Fallos de revalidación se conservan como causa principal y mantienen los indicadores secundarios de rollback/cleanup. Comprobar HTTP serializado Production y consumidores antes de aprobar.

### D-05 Reglas y traspaso a repos hermanos

Aplicar `openspec/context/OPSXJ_BACKEND_RULES.md`: controller sin SQL, services compone y Repository usa QueryOptions/DapperCrudEngine; SQL de bloqueo encapsulado y parametrizado. Rutas canónicas aprobadas por Prompt 18. Inyección modular existente; sin Program.cs adicional. Excepción de entorno autorizada: MySQL actual local, sin Docker. No nuevas tareas CI.

Transportar explícitamente [AGENTS](../../../AGENTS.md), [ERR-01..08](../../../Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [DOC-01..08](../../../Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) en el traspaso de la carpeta propia. Métodos nuevos en español descriptivo, Async y XML de parámetros/retorno; miembros conservados por contrato requieren excepción individual y hashes semánticos vigentes. Sin renombrado general histórico.

Documentación propia `Docs/Workflow/Terminar/Core/SCRUM-487-envio-inicial-radicacion-manual/`: alcance, inventario, endpoints/DTO, casos, decisiones, matriz de pruebas, cuatro diagramas requeridos, evidencias y pendientes. Declarar documentation-local-policy: v1 y code-readability-policy: v1. apiErrorReview existing_api_errors con evidencia por ERR; no passed anticipado.

## Risks / Trade-offs

### D-07 Actividad efectiva y nodo virtual del flujo (corrección autorizada 2026-11-05)

El caso 0128 confirmó persistencia pero falló la aceptación de bandeja: estado2797 con usuario179/actividad130; su grupo85 corresponde a actividad128. SUPERVISOR130 tiene tipo USUARIORESPONSABLE. El legado sustituye la actividad operativa por la del grupo del responsable sin reemplazar el nodo del flujo. La aprobación del usuario amplía D-03 únicamente para corregir esta separación; no cambia filtros del legado ni requisitos de selección, ni repara datos existentes automáticamente.

Preparar el sucesor con una variable explícita de actividad efectiva para las políticas USUARIORESPONSABLE/USUARIORESPONSABLERADICADOR en Ruta y Flujo. Mantener el conector original en flujos para evaluar sus reglas; preservar el comportamiento anterior de requisitos en Ruta. Mantener flujo/nodo/propietario y la transacción existente. El resolvedor canónico debe distinguir actividad operativa y actividad configurada de origen: una discrepancia solo se admite si el nodo único pertenece al mismo flujo y una lectura backend del destino virtual acredita usuario, grupo, actividad y ruta de la identidad autenticada. Reutilizar los repositorios/políticas virtuales, sin SQL en Services ni exclusión global de validaciones. Conectores siguientes se contrastan contra la actividad configurada del nodo, mientras el bloqueo/versionado sigue comparando la actividad operativa persistida.

Aplicar ERR-01..08 a los caminos GET transiciones y POST existentes: códigos/status/JSON compatibles, fallos de lectura por el mecanismo tipado vigente y pruebas HTTP Production. LEG-01..08 en métodos nuevos/modificados, excepciones individuales para interfaces compatibles. Composición en el módulo DI existente. Alcance productivo esperado: Services/Workflow/Terminar y DocuArchi.Api/Infrastructure/DependencyInjection; modelos/contratos públicos sin cambios.

La E2E autorizada debe usar un radicado nuevo propio, base actual de pruebas, alta y envío reales, comprobación SQL equivalente a la bandeja y continuación por el nodo conservado. Una selección controlada de un estado propio, si no hay endpoint moderno de selección, debe declararse como preparación de fixture, nunca como UI probada. No repetir el POST de0128 ni alterar2797; conservar ese incidente como evidencia de regresión. No publicar/mergear ni cerrar la matriz global pendiente.

- Consulta DA adicional en manual con alias → acotar por tarea, máximo dos resultados y fallar ante error; medir en pruebas.
- Datos históricos inconsistentes → rechazo diagnóstico, sin reparación automática ni propietario inventado.
- Cambios concurrentes de configuración → bloqueo/relectura y comparación de snapshot; comprobar proveedor y aislamiento.
- Aislamiento serializable en el envío inicial → puede ampliar los bloqueos cuando no existe índice por tarea DA. Medir y documentar índices/topología en preflight; no crear índices de negocio ni cambiar aislamientos ordinarios de forma implícita.
- Evidencia de un proveedor no disponible → registrar pendiente sin declararlo probado.
- E2E con efectos de negocio → preflight de conexiones/fixture y aprobación individual, una prueba por vez.

## Migration Plan

Sin DDL ni reparación de datos prevista. Desplegar repositorios/servicios/DI como conjunto tras pruebas y revisión. Revertir commits de SCRUM-487 restaura el comportamiento anterior; no revierte envíos ya confirmados. Publicación y merge siguen pendientes de autorización y gates; no se modificará Jira como efecto de la implementación local.

### D-07 ? Comprobaci?n del guard transaccional

La E2E0129 encontr? una segunda igualdad destino/conector dentro de ExecuteInTransactionAsync. Se sustituy? por MatchesTrustedSuccessorPlan, ya usado antes de abrir la transacci?n, sin quitar bloqueo, propietario o versi?n. El m?todo privado se renombr? a EjecutarTerminacionEnTransaccionAsync y se document? con XML. El primer409no confirm? efectos; se reley? el snapshot y se retom? la misma intenci?n. Se confirm? recepci?n2799 y continuaci?n2800. Ver documento14.
