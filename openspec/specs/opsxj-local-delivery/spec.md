# opsxj-local-delivery Specification

## Purpose
Garantizar que los cambios orquestados se entreguen y verifiquen en los repositorios habituales de compilación sin perder trabajo local ni declarar cierres incompletos como exitosos.
## Requirements
### Requirement: RQ-01 Entrega obligatoria desde el inicio
El comando orchestrate:new SHALL registrar automáticamente la entrega local obligatoria sin materializar satélites ni requerir parámetros adicionales. NonInteractive MUST conservar la política y las validaciones.

#### Scenario: Nuevo cambio
- **WHEN** se crea un cambio con orchestrate:new -NonInteractive
- **THEN** el estado registra checkpoints development y final pendientes y ninguna entrega local se declara verificada

#### Scenario: Estado histórico
- **WHEN** se consulta un estado anterior sin política
- **THEN** la lectura no lo modifica ni concede una entrega verificada y el cierre exige evidencia local

### Requirement: RQ-02 Destinos y snapshots verificables
El sistema MUST resolver los destinos habituales y todos los repositorios requeridos desde el catálogo, comprobar remotos y utilizar commits explícitos del cambio o del manifiesto final. MUST rechazar rutas no confiables y sustituciones por copias aisladas.

#### Scenario: Fuente aislada y destino habitual
- **WHEN** existe una implementación en un worktree gestionado
- **THEN** la entrega incorpora su snapshot comprometido al destino habitual y la compilación usa las referencias de ese destino

#### Scenario: Destino o remoto inválido
- **WHEN** una ruta sale del workspace, dos destinos se solapan o un remoto no coincide
- **THEN** se devuelve error antes de modificar cualquier checkout

### Requirement: RQ-03 Conservar trabajo existente
El sistema MUST respaldar el estado anterior y acreditar cada cambio como ya integrado o restaurado. MUST conservar archivos nuevos, modificaciones parciales preparadas y configuración local; MUST bloquear conflictos sin descartarlos.

#### Scenario: Cambios compatibles
- **WHEN** hay modificaciones preparadas y no preparadas compatibles con el destino
- **THEN** se conserva su contenido y su distinción en el índice tras actualizar

#### Scenario: Conflicto o archivo nuevo incompatible
- **WHEN** la conciliación detecta un conflicto
- **THEN** no sobrescribe el trabajo, mantiene evidencia recuperable y devuelve estado pendiente

#### Scenario: Cambio absorbido por integración previa
- **WHEN** el contenido local coincide con el destino o una versión histórica integrada acreditada
- **THEN** la entrega conserva las correcciones posteriores y registra la prueba de absorción

#### Scenario: Gitlink histórico intacto
- **WHEN** un gitlink coincide en HEAD, índice y destino y no tiene trabajo pendiente
- **THEN** la entrega conserva su contenido como entrada opaca e incluye su identidad y estado en el digest del recibo

#### Scenario: Gitlink incompatible o con trabajo pendiente
- **WHEN** un gitlink es nuevo, eliminado, modificado en índice o destino, o Git informa cambios anidados
- **THEN** la entrega bloquea antes de modificar los checkouts y conserva el trabajo anidado

### Requirement: RQ-04 Reanudar sin sobrescribir actividad concurrente
El sistema MUST registrar fases recuperables, bloquear entregas concurrentes sobre el mismo workspace y revalidar precondiciones antes de escribir. Un reintento MUST reutilizar respaldos y omitir operaciones ya verificadas.

#### Scenario: Interrupción entre repositorios
- **WHEN** una entrega se interrumpe después de actualizar uno de varios repositorios
- **THEN** el reintento continúa desde el último checkpoint sin crear respaldos duplicados ni repetir actualizaciones verificadas

#### Scenario: Edición durante la entrega
- **WHEN** cambia un archivo o ref respecto a la precondición capturada
- **THEN** el sistema bloquea la continuación sin sobrescribir esa modificación

### Requirement: RQ-05 Compilar el contenido efectivo habitual
La entrega MUST compilar desde las rutas habituales, comprobar ProjectReference y conservar un recibo asociado a commits, contenido efectivo y herramientas. La comprobación MUST invalidar recibos ante cambios posteriores relevantes.

#### Scenario: Compilación falla
- **WHEN** la compilación devuelve error
- **THEN** la entrega permanece pendiente y conserva logs privados y respaldos

#### Scenario: Recibo queda obsoleto
- **WHEN** se modifica código, referencia, commit o herramienta después de un PASS
- **THEN** la verificación rechaza el recibo hasta volver a compilar el conjunto efectivo

#### Scenario: Conversión de formato del checkout
- **WHEN** Git convierte exclusivamente los saltos de línea LF/CRLF de las herramientas al materializar el checkout
- **THEN** la verificación desde un proceso nuevo acepta el mismo contenido efectivo y sigue rechazando una edición real

### Requirement: RQ-06 Proteger el arranque gestionado de API
El arranque gestionado de API MUST exigir entrega development o final vigente para cambios activos que adoptan la política y MUST rechazar selección ambigua. No SHALL afirmar control sobre procesos iniciados fuera del flujo gestionado.

#### Scenario: API con entrega pendiente
- **WHEN** api-run intenta arrancar un cambio con entrega requerida sin recibo vigente
- **THEN** falla antes de crear el proceso y muestra la acción de entrega local

#### Scenario: Proyecto de arranque distinto del entregado
- **WHEN** api-run intenta iniciar un proyecto de otra copia aunque el recibo habitual sea válido
- **THEN** contrasta la ruta física del proyecto efectivo con el destino API entregado y rechaza el arranque antes de crear el proceso

### Requirement: RQ-07 Cierre remoto y local diferenciados
Las rutas de cierre orquestado MUST verificar entrega final y conciliación local antes de finalizar Jira o declarar completed. Status y reanudaciones de solo lectura MUST exponer el pendiente sin modificar checkouts.

#### Scenario: Merge remoto con entrega local pendiente
- **WHEN** el archivo remoto está integrado pero falta la entrega local
- **THEN** no se finaliza Jira, el comando devuelve error y muestra local_delivery_pending con acción de reanudación

#### Scenario: Cierre directo
- **WHEN** se solicita jira-done para un cambio orquestado con entrega pendiente
- **THEN** se aplica el mismo bloqueo de entrega final

#### Scenario: Entrega completa
- **WHEN** todos los destinos, la compilación y la conciliación están verificados
- **THEN** el flujo puede finalizar Jira y declarar completed conservando evidencia sin secretos
