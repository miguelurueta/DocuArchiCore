## Purpose

Definir el incremento diagnóstico compatible y seguro del GET existente de política de terminación de Radicación, preservando sus reglas, correlación, preparación exitosa y ausencia de escrituras.

## ADDED Requirements

### Requirement: RQ-01 Contrato público estable

El sistema MUST conservar endpoint, autenticación, códigos/HTTP, message, errors[].Code/Type/Message/UserMessage/Field, data nula, meta.Status/ResponseVersion, casing y remapeos del baseline.

#### Scenario: Lectura fallida o rechazo remapeado
- **WHEN** una lectura falla o el servicio remapea un rechazo dependiente
- **THEN** conserva código/status/mensajes públicos y diferencia la condición en metadata sin introducir un nuevo error público

#### Scenario: Código catalogado sin entrada
- **WHEN** se revisa el código de preview inválido
- **THEN** permanece catalogado sin agregar validación de un token que el GET no recibe

### Requirement: RQ-02 Diagnóstico seguro separado

Cada error construido por la política MUST publicar Stage, Operation, TechnicalCode y TechnicalDetail disponibles en meta.Metadata, separados del mensaje funcional. El detalle MUST describir el fallo con motivo comprobado entre paréntesis; no inventar información desconocida ni usarlo como protocolo frontend.

#### Scenario: Vínculo ausente
- **WHEN** el registro tiene un identificador de tarea inválido
- **THEN** conserva 409/WORKFLOW_TASK_NOT_ACTIVE y agrega RADICATION_TASK_LINK_MISSING con motivo legible sin identidades de terceros

#### Scenario: Causa desconocida
- **WHEN** falla una dependencia sin causa concreta disponible
- **THEN** describe el fallo conocido sin afirmar timeout ni inexistencia de tarea

### Requirement: RQ-03 Causa preservada entre límites

El sistema MUST conservar causa disponible, operación original y condición hasta HTTP/logs, incluso resultados fallidos sin excepción y remapeos públicos. Fallos secundarios MUST NOT reemplazar el principal; el GET MUST NOT introducir compensaciones/transacciones.

#### Scenario: Success=false sin excepción
- **WHEN** una consulta devuelve un resultado fallido con causa o con causa nula
- **THEN** se distingue de una lectura satisfactoria vacía y se conserva el diagnóstico sin éxito parcial

#### Scenario: Wrapper y causa específica
- **WHEN** un error envuelve una causa técnica tipada conocida
- **THEN** la proyección conserva su causa/operación pese al remapeo del código público

### Requirement: RQ-04 Registro, identidad y configuración diferenciados

La política MUST distinguir registro ausente/no activo/ambiguo/lectura fallida, identidad o relación de usuario inválida/fallo de lectura y configuración incompleta/contradictoria, manteniendo permisos y conclusiones limitadas a la evidencia disponible.

#### Scenario: Ausencia frente a fallo
- **WHEN** una lectura satisfactoria no encuentra registro y otra falla
- **THEN** conserva su contrato público y publica motivos distintos

#### Scenario: Consulta de usuario limitada
- **WHEN** la consulta devuelve una fila debido a su límite vigente
- **THEN** no certifica unicidad no comprobada ni divulga datos ajenos

### Requirement: RQ-05 Vínculo, búsqueda y propiedad Workflow

La política MUST diferenciar vínculo de tarea ausente, cero/múltiples estados elegibles, propietario ajeno/inconsistente, estructura inválida y vínculo DA/WF incompatible. MUST mantener la búsqueda y autorización propias de cada modo.

#### Scenario: Tarea no enlazada
- **WHEN** IdTareaWorkflow es inválido
- **THEN** diagnostica vínculo ausente y no llama al gateway para simular una búsqueda

#### Scenario: Lookup filtrado vacío
- **WHEN** no hay estados elegibles para la consulta autorizada
- **THEN** informa WORKFLOW_TASK_LOOKUP_EMPTY sin deducir tarea inexistente, cerrada o no seleccionada

#### Scenario: Propietario o asignación incompatible
- **WHEN** se observa propietario ajeno o asignación inconsistente
- **THEN** conserva el rechazo con motivos diferentes sin exponer asignaciones

### Requirement: RQ-06 Preparación gestionada y guardas

La política MUST conservar motivos de respuesta requerida/ambigua/incompatible/incompleta, aprobación pendiente y destino inválido sin cambiar reglas. Un resultado exitoso incompleto MUST fallar con el contrato público vigente y el campo requerido conocido.

#### Scenario: Resolvedor no preparado
- **WHEN** el resolvedor informa aprobación pendiente o respuesta incompleta
- **THEN** la condición llega a HTTP aunque se remapee a destino no disponible

#### Scenario: Éxito dependiente incompleto
- **WHEN** la dependencia declara éxito sin un campo obligatorio del modo
- **THEN** rechaza la política parcial con WORKFLOW_POLICY_RESULT_INCOMPLETE y nombre de campo permitido

#### Scenario: URI por modo
- **WHEN** gestionado tiene todos sus campos vigentes y TransitionsPreviewUri es nula
- **THEN** la nulidad no se trata como incompletitud de selección manual

### Requirement: RQ-07 Correlación y cancelación

El sistema MUST conservar un único RequestId seguro del host en respuesta, message y logs, incluido formato con dos puntos; cualquier fallback MUST resolverse una sola vez. MUST propagar cancelación sin convertirla en error técnico ordinario.

#### Scenario: ID con dos puntos
- **WHEN** el host entrega un RequestId seguro con dos puntos
- **THEN** el mismo valor aparece en meta.RequestId, message y logs

#### Scenario: Cancelación
- **WHEN** se cancela la solicitud
- **THEN** se propaga la cancelación sin reclasificarla como 500/503

### Requirement: RQ-08 Sanitización y observabilidad Production

El diagnóstico MUST estar disponible en HTTP Production sin stdout ni páginas de excepción. Logs MUST incluir correlación, stage, operation, errorCode, metaStatus, durationMs y usuarioId pertinente. MUST sanitizar antes de truncar y excluir secretos, SQL, rutas, stack traces y datos personales/documentales de respuesta/logs.

#### Scenario: Texto sensible extenso
- **WHEN** una dependencia falla con contenido sensible incluso más allá del límite de longitud
- **THEN** respuesta y logs exponen solo descriptores permitidos sin filtrar ese contenido

#### Scenario: Rechazo de frontera
- **WHEN** la bandera está apagada, claims son inválidos o hay fallo inesperado en Production
- **THEN** el rechazo conserva diagnóstico seguro HTTP y log correlacionado

### Requirement: RQ-09 Éxitos, consumidor y solo lectura

La política MUST conservar tres modos, etiquetas vigentes, URI manual, preparación gestionada con destino/token/versiones/confirmación/URI y nulabilidad vigente de cierre directo. MUST preservar consumidor y no escribir datos de negocio.

#### Scenario: Políticas exitosas
- **WHEN** se consulta un modo manual, gestionado o CloseRadication válido
- **THEN** el consumidor interpreta su contrato vigente y no se modifican estados, fechas, asignaciones, auditoría transaccional, outbox ni notificaciones

#### Scenario: Metadata aditiva
- **WHEN** el consumidor recibe diagnóstico junto a campos públicos existentes
- **THEN** conserva mensaje funcional, código, status y correlación sin usar el detalle como protocolo

### Requirement: RQ-10 HTTP ejecutado y regresión

La implementación MUST aportar pruebas ejecutadas sobre HTTP serializado Production que observen contrato, causa conocida/desconocida, fallo sin excepción, remapeos, sanitización y correlación/logs. MUST demostrar compatibilidad del consumidor y regresión preview/POST cuando cambien piezas compartidas.

#### Scenario: Revisión de evidencia
- **WHEN** se evalúa el cambio
- **THEN** se identifican aserciones, comandos, resultados y fuentes revisadas, sin aprobar comportamiento por build o PASS textual

### Requirement: RQ-11 E2E live con datos existentes reales

Por instrucción posterior del usuario, la validación live MUST usar datos existentes reales, JWT emitido por login real, API completa Production sobre Kestrel y proveedor real, sin Docker ni fabricación/clonado de filas. MUST recorrer los grupos de la fuente que permitan las condiciones existentes, conservar evidencia redactada HTTP/ID/logs, commits/binario y huellas SQL antes/después, y registrar explícitamente brechas. MUST limitar la exploración a SELECT y el recorrido documental a GET, excluir 271/1070/1071 y marcas técnicas conocidas, y mantener intactos documentos/estados. Una muestra parcial MUST NOT presentarse como cobertura completa de los siete grupos.

#### Scenario: Falta de prerrequisitos live
- **WHEN** faltan login, permisos o registros existentes aptos para un escenario
- **THEN** la validación sigue pendiente y no se aprueba ni cierra por justificación, skip o dobles

#### Scenario: Rama imposible en esquema real
- **WHEN** una restricción impide duplicidad o un éxito incompleto artificial
- **THEN** se documenta cobertura focal/HTTP con dobles identificados sin llamarla E2E ni sustituir recorridos live alcanzables

### Requirement: RQ-12 Documentación, revisión y alcance

El cambio MUST conservar documentación propia SCRUM-488 y antecedentes separados, aplicar openspec/context/OPSXJ_BACKEND_RULES.md y aportar ERR-01..08/LEG-01..08 vigentes y DOC-01..08 local antes de publicar. MUST excluir reparación histórica, envío inicial manual, etiquetas y cambios globales API/UI.

#### Scenario: Traspaso y cierre
- **WHEN** se coordina implementación o publicación
- **THEN** el traspaso incluye normas, archivos, commits y evidencias; pendientes impiden declarar cumplimiento y no se agrega CI de validación documental
