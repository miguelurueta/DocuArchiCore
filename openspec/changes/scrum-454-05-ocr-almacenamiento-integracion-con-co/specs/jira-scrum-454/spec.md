## Purpose

Conectar productores documentales existentes con la preparación durable y autorizada del contexto de solicitudes, reutilizando resultados OCR y Office comunes y manteniendo la consulta HTTP como lectura de evidencia vigente.

## ADDED Requirements

### Requirement: Admision inicial durable desde un productor real
El sistema MUST conservar la admisión inicial del contexto cuando una operación documental relevante confirma sus datos; una petición de consulta no registra esa admisión ni ejecuta extracción.
#### Scenario: Almacenamiento de un documento de solicitud
- **WHEN** un productor existente almacena un documento con referencia de solicitud y actor actual válidos
- **THEN** queda una admisión durable que puede consumir un worker y la respuesta de almacenamiento no espera OCR
#### Scenario: Rollback de almacenamiento
- **WHEN** la transacción propietaria se revierte
- **THEN** no queda una admisión confirmada del almacenamiento fallido

### Requirement: Recuperacion de confirmacion fisica
El sistema MUST acreditar el conjunto físico completo antes de preparar el contexto y MUST recuperar interrupciones sin depender de memoria del proceso.
#### Scenario: Reinicio antes de la confirmacion
- **WHEN** existe una admisión durable y el proceso se reinicia antes de confirmar la fase física
- **THEN** el consumidor verifica el conjunto actual y continúa solo si está completo y coincide; conserva pending u obsoleto cuando corresponde

### Requirement: Idempotencia y eventos fuera de orden
El sistema MUST tolerar entrega al menos una vez, perder y recuperar leases y recibir eventos antiguos sin duplicar una extracción ni restaurar versiones retiradas.
#### Scenario: Caida tras indexar y antes de confirmar el evento
- **WHEN** se reentrega la misma admisión después del commit del índice
- **THEN** se reutiliza el resultado idempotente y se confirma el evento sin duplicar la preparación común
#### Scenario: Version antigua despues de un reemplazo
- **WHEN** llega una notificación de una versión anterior a la actual
- **THEN** no reemplaza ni vuelve a publicar referencias a la versión retirada

### Requirement: Identidad y permisos vigentes por contexto
El sistema MUST resolver la identidad en servidor y revalidar cuenta, pertenencia, ámbito, gabinete y permisos antes de preparar o entregar evidencia; los identificadores recibidos no otorgan autoridad.
#### Scenario: Usuario de almacenamiento relacionado con Gestion
- **WHEN** el productor usa un módulo cuya identidad numérica difiere de la de Gestión
- **THEN** se consulta una relación actual inequívoca y no se reutiliza el número como otra identidad por suposición
#### Scenario: Revocacion o desvinculacion
- **WHEN** el actor pierde permiso o el documento deja de pertenecer a la solicitud
- **THEN** la siguiente reconciliación/lectura no entrega evidencia retirada y conserva auditoría autorizada

### Requirement: Reutilizacion de extraccion entre consumidores
El sistema MUST permitir que varias solicitudes y la búsqueda autorizada referencien un mismo resultado común y sus fragmentos/versiones sin crear otra extracción para ese resultado.
#### Scenario: Dos solicitudes y busqueda sobre un documento
- **WHEN** dos solicitudes autorizadas y la búsqueda consultan el mismo documento/version
- **THEN** usan el mismo resultado y fragmentos comunes con pertenencias independientes

### Requirement: Cobertura y politicas explicitas
El sistema MUST distinguir documentos listos, pendientes, en procesamiento, pausados, excluidos, parciales, fallidos, no soportados y obsoletos, manteniendo cobertura agregada coherente y límites deterministas.
#### Scenario: Un documento listo y otro excluido o pendiente
- **WHEN** la solicitud contiene ambas disponibilidades
- **THEN** devuelve la cobertura parcial real y no declara contexto completo ni dispara trabajo por una política deshabilitada

### Requirement: Compatibilidad del contrato de lectura
El sistema MUST conservar el contrato y la seguridad de la API preparada, incluyendo IdRespuestaRadicado opcional, límites, procedencia, páginas acreditadas y códigos HTTP existentes.
#### Scenario: Consulta de contexto preparado
- **WHEN** se consulta la API con credenciales y referencias válidas
- **THEN** devuelve evidencia autorizada y limitada del resultado persistido sin nuevas escrituras, jobs, polling ni acceso al original en la petición

### Requirement: Diagnostico seguro de la integracion
El sistema MUST preservar causas disponibles y compatibilidad pública, sanitizar antes de truncar y correlacionar diagnóstico HTTP/logs sin secretos ni texto documental, también en Production.
#### Scenario: Fallo de persistencia o de confirmacion
- **WHEN** falla una etapa afectada y existe o no existe causa técnica acreditada
- **THEN** se mantiene el código/mensaje/HTTP compatible, se publica solo diagnóstico seguro disponible y se conserva la causa primaria frente a compensaciones secundarias

### Requirement: Evidencia ejecutada y documentacion propia
La entrega MUST conservar pruebas de la conexión real, entradas/salidas y tablas antes/después, revisión documental/semántica vigente y CI por repositorio con código, seguida de reconstrucción final inmutable.
#### Scenario: Aceptacion de la nueva admision
- **WHEN** se revisa el cierre de SCRUM-454
- **THEN** un flujo que entre por el productor real y continúe por worker e HTTP demuestra la conexión; un ejemplo, mock o llamada directa al indexador no la acredita
