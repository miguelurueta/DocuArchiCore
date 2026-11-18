# jira-scrum-494 Specification

## Purpose
Garantizar que el preview de copiar datos mantiene coherencia de nombre, rol e identidad documental y prepara referencias compatibles sin escrituras ni asociaciones cruzadas.
## Requirements
### Requirement: RQ-01 Preview público compatible

El sistema MUST conservar ruta, DTOs/casing, modos, whitelist, autorización y confirmación de sobrescritura de copiar-datos; las referencias continúan opcionales y los campos ordinarios mantienen su comportamiento.

#### Scenario: Cliente existente
- **WHEN** se solicita un preview válido
- **THEN** conserva el envelope y campos públicos anteriores, sin requerir tablas, alias o identificadores nuevos del cliente

#### Scenario: Campo ordinario
- **WHEN** se copia un campo sin identidad especial
- **THEN** su valor y estrategia previa se conservan y no se agrega Referencia

### Requirement: RQ-02 Identidad completa y tipo compatible

El sistema MUST acreditar el documento por índice/configuración/fila y conservar la restricción de tipos compatibles, sin tabla fija ni modalidad usada como dirección.

#### Scenario: Otra tabla documental
- **WHEN** el origen válido reside en otra tabla configurada
- **THEN** lee exclusivamente su identidad acreditada

#### Scenario: Referencia ambigua o contradictoria
- **WHEN** hay múltiples referencias o una fila inconsistente
- **THEN** no elige una arbitraria ni devuelve éxito parcial

#### Scenario: Tipo incompatible
- **WHEN** el origen no corresponde al tipo compatible solicitado
- **THEN** conserva el rechazo existente sin habilitar copia cruzada

### Requirement: RQ-03 Procedencia semántica por rol

El sistema MUST obtener el ID según el mapeo acreditado del escritor y configuración del documento, sin deducirlo del nombre aparente de una columna ni de la existencia numérica en otro dominio.

#### Scenario: Escritor entrante acreditado
- **WHEN** el documento usa el mapeo histórico confirmado del alta entrante
- **THEN** remitente y destinatario reciben sus IDs semánticos correctos

#### Scenario: Colisión recíproca
- **WHEN** el ID de una persona existe también como otra persona en el dominio opuesto
- **THEN** no adjunta ese ID cruzado a ninguno de los dos nombres

#### Scenario: Mapeo no acreditado
- **WHEN** una variante de plantilla o dirección no tiene procedencia acreditada
- **THEN** no aplica una inversión universal ni fabrica referencia

### Requirement: RQ-04 Claves lógicas de referencia conservadas

El sistema MUST conservar los pares públicos de rol, tipo y NombreCampoIdDestino aceptados por el consumidor; corregir una columna de origen no cambia la clave lógica del formulario destino.

#### Scenario: Remitente externo
- **WHEN** se acredita la referencia de remitente externo
- **THEN** conserva remitente/tercero_externo/Destinatario_Externo_id_Dest_Ext con el ID correcto

#### Scenario: Destinatario interno
- **WHEN** se acredita la referencia de destinatario interno
- **THEN** conserva destinatario/remitente_interno/Remit_Dest_Interno_id_Remit_Dest_Int con el ID correcto

### Requirement: RQ-05 Referencia disponible y válida

El sistema MUST validar dominio, pertenencia al alias y estado de la referencia correcta, con ID positivo representable por el contrato, distinguiendo ausencia de fallos técnicos.

#### Scenario: Ausente o inactivo
- **WHEN** el catálogo consultado correctamente no acredita la referencia
- **THEN** omite Referencia sin inventar ID

#### Scenario: ID corrupto
- **WHEN** el ID no es positivo o no cabe en el contrato público
- **THEN** no lo trunca ni lo sustituye por un número de otro dominio

#### Scenario: Fallo de proveedor
- **WHEN** la consulta devuelve fallo con causa disponible o no disponible
- **THEN** devuelve error técnico seguro y conserva el diagnóstico interno, no ausencia compatible

### Requirement: RQ-06 Aplicación segura sin referencia

El sistema MUST impedir que un campo especial sin referencia acreditada aplique automáticamente un nombre nuevo junto con un ID anterior.

#### Scenario: Sugerencia segura
- **WHEN** falta referencia válida para un nombre especial
- **THEN** omite Referencia y devuelve Estrategia=sugerir, sin aplicar automáticamente el par

#### Scenario: Estado anterior del formulario
- **WHEN** el consumidor procesa esa sugerencia con un par anterior
- **THEN** no combina texto nuevo con ID viejo y los campos ordinarios siguen siendo aplicables

### Requirement: RQ-07 Coherencia del origen preparado

El sistema MUST contrastar identidad y valores documentales del contexto preparado antes de adjuntar referencias, sin usar coincidencia de nombre como única prueba de identidad.

#### Scenario: Origen cambiado
- **WHEN** las lecturas observan distinto contexto documental para texto y referencias
- **THEN** rechaza la preparación incoherente sin adjuntar un ID a texto de otro estado

#### Scenario: Catálogo renombrado
- **WHEN** el documento conserva un texto histórico y la identidad acreditada sigue vigente
- **THEN** no busca ni cambia la identidad sólo por igualdad textual con el catálogo

### Requirement: RQ-08 Lectura, seguridad y cancelación

El sistema MUST mantener el preview sin DML/DDL, alta, terceros nuevos o políticas de propietario nuevas, con contexto autenticado y cancelación propagada.

#### Scenario: Sin autenticación o claims
- **WHEN** falta autenticación o un claim requerido
- **THEN** conserva los rechazos existentes sin consultar otro contexto

#### Scenario: Repetición o cancelación
- **WHEN** se repite o cancela el preview
- **THEN** no persiste cambios y observa la cancelación antes/después de lecturas nuevas

### Requirement: RQ-09 Diagnóstico de copia compatible

El sistema MUST conservar catálogo, HTTP y significado de message, preservar causa/cadena/secondary y publicar diagnóstico controlado correlacionado en Production conforme ERR-01..08.

#### Scenario: Fallo sin excepción
- **WHEN** el proveedor devuelve Success=false con Cause conocida, desconocida o nula
- **THEN** conserva lo disponible y distingue causa no clasificada/no disponible

#### Scenario: Secundario de logging
- **WHEN** el registro del resultado falla
- **THEN** no reemplaza la causa principal ni transforma éxito en fallo

#### Scenario: Texto sensible largo
- **WHEN** la causa contiene SQL, ruta o secreto después de texto extenso
- **THEN** no se expone en HTTP/logs y la limpieza precede al límite

#### Scenario: Frontera Production
- **WHEN** el controller falla antes o después de resolver actor
- **THEN** responde con diagnóstico seguro, correlación válida y actor sólo si fue acreditado

### Requirement: RQ-10 Regresión del componente compartido

El sistema MUST preservar las lecturas de SCRUM-492, las acciones de SCRUM-493 y los contratos de detalle/alta fuera del delta de copia.

#### Scenario: Otros endpoints
- **WHEN** se consultan lecturas o se usan anexo/relación
- **THEN** conservan sus contratos, DI y comportamiento ya implementado

#### Scenario: Alta ajena
- **WHEN** sólo se pide un preview
- **THEN** no crea radicados ni altera el request o escritor productivo del alta

### Requirement: RQ-11 Aceptación real y consumidor trazable

La aceptación MUST observar API completa con login real y MySQL existente, usando oráculo independiente del lector, y distinguir el puente del consumidor de una E2E visual.

#### Scenario: Respuesta real
- **WHEN** se ejecuta el preview con datos o fixtures autorizados
- **THEN** ID/rol/valor se contrastan con SQL y escritor, sin cambios persistidos

#### Scenario: Puente de contrato
- **WHEN** se procesa una respuesta HTTP real por los consumidores originales de lectura
- **THEN** la normalización/adaptador/request conserva la referencia correcta y se declara si no hubo interacción visual

#### Scenario: Entorno o datos faltantes
- **WHEN** no se dispone de un caso requerido, permiso o fixture autorizado
- **THEN** se informa pendiente concreto sin JWT sustituto, reparación histórica ni PASS ficticio

### Requirement: RQ-12 Documentación y normas vigentes

El cierre MUST conservar documentación propia por SCRUM y evidencia ejecutada DOC/LEG/ERR vinculada a fuentes actuales, con prompt FE-04 separado y sin editar React.

#### Scenario: Revisión antes de publicar
- **WHEN** se propone publicar implementación
- **THEN** inventario, cuatro diagramas, casos, XML/nombres y ocho requisitos de errores tienen evidencia vigente

#### Scenario: Traspaso entre repositorios
- **WHEN** se coordina un cambio satélite o frontend
- **THEN** se transportan explícitamente normas, rutas de evidencia y compatibilidad, sin atribuir ejecución de otro ticket

### Requirement: RQ-13 Integración verificable

El cierre MUST verificar CI por dependencia, unidad inmutable de siete repositorios, entrega local, archivo/Jira y privacidad posterior a cualquier ventana autorizada.

#### Scenario: Unidad final
- **WHEN** se integra el cambio
- **THEN** los commits probados o árboles equivalentes quedan fijados y reconstruidos antes de cerrar

#### Scenario: Ventana temporal
- **WHEN** se usa visibilidad pública para CI por el límite operativo
- **THEN** se conserva evidencia y se restauran los repositorios a privados al finalizar

