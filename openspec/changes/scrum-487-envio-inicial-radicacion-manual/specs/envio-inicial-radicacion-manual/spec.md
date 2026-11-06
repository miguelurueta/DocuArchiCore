## Purpose

Permitir que un envío inicial autorizado de Radicación por Ruta o Flujo cierre su estado activo de forma coordinada con la terminación Workflow, conservando las operaciones ordinarias y su contrato.

## ADDED Requirements

### Requirement: RQ-01 Clasificar y autorizar el envío inicial

El servidor MUST acreditar un vínculo DA único, estado activo 0, actor radicador y permiso de plantilla, tipo coherente y modalidad manual; MUST distinguir el primer estado Workflow de una actividad posterior. El marcador 0 o 1 por sí solo SHALL NOT decidir la autorización.

#### Scenario: Inicial válido en las ocho variantes
- **WHEN** se solicita un conector autorizado Ruta/Flujo, Normal/Final, con marcador inicial 0/1 y contexto válido
- **THEN** la preparación incluye el cambio DA 0 → 2, conservando las validaciones de selección, versión, propietario y requisitos

#### Scenario: Contexto inicial inválido
- **WHEN** DA está pendiente, el vínculo es ambiguo, falta autorización, la modalidad corresponde a gestión/cierre simple o el origen es indeterminado
- **THEN** el servidor rechaza sin efectos confirmados y comunica el motivo seguro

### Requirement: RQ-02 Preservar Workflow ordinario y gestionado

Las terminaciones Workflow puras y posteriores válidas SHALL conservar su comportamiento sin actualización DA; el modo gestionado MUST conservar sus requisitos y contrato.

#### Scenario: Actividad posterior de un radicado enviado
- **WHEN** DA está en 2 y existe un estado Workflow anterior al actual, con marcador actual 0
- **THEN** la terminación continúa sin repetir el cierre DA

#### Scenario: Marcador sin vínculo
- **WHEN** el marcador es 1 y no existe contexto DA verificable
- **THEN** la operación se rechaza con causa específica sin tratarla como Workflow puro

### Requirement: RQ-03 Confirmación atómica e idempotente

El servidor MUST revalidar los hechos autorizantes durante la misma transacción que cierra el origen, crea el siguiente estado y actualiza exactamente una fila DA. Cualquier conflicto SHALL revertir todos los efectos. Un replay compatible MUST devolver el resultado original incluso después de consumir el estado inicial.

#### Scenario: Cambio entre preparación y confirmación
- **WHEN** cambia el vínculo, propietario, plantilla, tipo, permiso o estado DA antes de confirmar
- **THEN** la operación se rechaza y no confirma cierre, sucesor, auditoría ni outbox

#### Scenario: Replay después de DA enviado
- **WHEN** se repite una intención confirmada con igual identidad, clave y payload
- **THEN** se devuelve el resultado canónico sin nuevos efectos

### Requirement: RQ-04 Contrato y diagnóstico compatibles

El POST existente SHALL conservar ruta, request, casing, tipos, tokenVersion, Idempotency-Key y semántica pública. El diagnóstico MUST ser sanitizado, correlacionado y disponible en Production conforme ERR-01..08.

#### Scenario: Error HTTP en Production
- **WHEN** falla la lectura del contexto o su validación
- **THEN** la respuesta conserva código/status funcionales y publica causa técnica controlada sin SQL, secretos, datos documentales ni excepción cruda

### Requirement: RQ-05 Evidencia verificable y alcance

La entrega MUST incluir regresión automatizada, inventario y diagramas contrastados localmente; las E2E reales SHALL ejecutarse individualmente con aprobación del usuario. No SHALL declararse completa una validación pendiente.

#### Scenario: Entrega pendiente de E2E
- **WHEN** faltan escenarios reales o proveedores no ejecutados
- **THEN** la evidencia los enumera y la revisión integral permanece pendiente

### Requirement: RQ-06 Conservar actividad efectiva y continuidad de destinos virtuales

El servidor MUST guardar la actividad efectiva del responsable resuelto en destinos USUARIORESPONSABLE y USUARIORESPONSABLERADICADOR, conservando la identidad del nodo y flujo. MUST acreditar cualquier diferencia entre actividad operativa y configurada antes de resolver los conectores de origen. No SHALL admitir diferencias en nodos ordinarios ni por datos no autorizados del cliente.

#### Scenario: Receptor visible y continuación del flujo
- **WHEN** un destino virtual del flujo corresponde a un usuario cuya actividad difiere de la configurada en el nodo
- **THEN** el nuevo estado usa la actividad del grupo de ese usuario, la consulta de bandeja lo incluye y sus conectores siguientes se resuelven desde el nodo conservado después de la selección válida

#### Scenario: Diferencia sin acreditación
- **WHEN** el nodo es ordinario o no coinciden responsable, grupo, actividad o ruta acreditados con la identidad y estado actuales
- **THEN** se rechaza sin consultar conectores ni confirmar una transición

#### Scenario: Reglas originales del conector y compatibilidad
- **WHEN** se resuelve un destino virtual de flujo
- **THEN** los requisitos se evalúan con el conector configurado, la actividad efectiva solo determina el estado sucesor y las operaciones Ruta, Final y ManagedDestination conservan su comportamiento previo
