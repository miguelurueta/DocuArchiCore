# jira-scrum-493 Specification

## Purpose
Garantizar que las acciones existentes de anexar expediente y relacionar radicados usan las identidades documentales reales y preservan confirmación, atomicidad, seguridad y compatibilidad observable.
## Requirements
### Requirement: RQ-01 Contratos existentes conservados

El sistema MUST conservar las rutas, requests/responses y estados funcionales existentes de anexar-expediente y relacionar, su autorización y valores agrega/remplaza. No exige tablas/columnas ni nuevos identificadores públicos.

#### Scenario: Cliente existente
- **WHEN** el consumidor envía el request ya publicado
- **THEN** recibe el mismo envelope y nombres de propiedades; el modo remplaza no se renombra a reemplaza

#### Scenario: Destino temporal no soportado
- **WHEN** sólo se aporta IdRadicacionTemporal sin RadicadoDestino real
- **THEN** se conserva el rechazo catalogado y no se escribe ni se habilita persistencia del borrador

### Requirement: RQ-02 Identidad documental acreditada en ambos extremos

El sistema MUST identificar origen y destino por su referencia persistida, plantilla, tabla e ID reales. No sustituye identidades por la plantilla activa ni elige la primera coincidencia de una referencia ambigua.

#### Scenario: Tablas documentales distintas
- **WHEN** origen y destino pertenecen a configuraciones con sus propias tablas
- **THEN** la operación valida ambas identidades reales y usa cada tabla acreditada

#### Scenario: Referencia ambigua o inconsistente
- **WHEN** índice, configuración y fila discrepan o hay varias referencias posibles
- **THEN** rechaza la operación sin escribir y conserva un diagnóstico controlado

#### Scenario: Plantilla histórica
- **WHEN** una referencia válida pertenece a configuración que ya no está activa
- **THEN** la lectura usa su identidad persistida sin redirigirla a la activa

### Requirement: RQ-03 Confirmación sin persistencia anticipada

El sistema MUST mantener el paso de validación/previsualización sin escrituras cuando Confirmar es falso o está ausente.

#### Scenario: Preview de anexo
- **WHEN** el request válido pide anexar sin confirmar
- **THEN** devuelve Aplicado=false y RequiereConfirmacion=true con los datos/contadores compatibles, y no altera documento ni vínculos

#### Scenario: Preview de relación
- **WHEN** se consulta una relación existente sin confirmar
- **THEN** informa duplicado y total compatibles sin agregar, reemplazar o eliminar filas

### Requirement: RQ-04 Anexo limitado al documento resuelto

El sistema MUST anexar el expediente acreditado del origen únicamente al destino identificado y mantener coherencia entre documento y vínculo.

#### Scenario: Anexo confirmado
- **WHEN** el origen tiene expediente válido y se confirma sobre un destino real
- **THEN** sólo ese documento y su vínculo reflejan el expediente en una operación atómica

#### Scenario: Expediente cambiado
- **WHEN** el expediente del origen cambia antes de la escritura
- **THEN** se revalida y rechaza la preparación obsoleta; no copia silenciosamente otro expediente

#### Scenario: Repetición válida
- **WHEN** el destino ya contiene el expediente esperado
- **THEN** se conserva un resultado idempotente compatible sin confundir cero cambios con documento inexistente

### Requirement: RQ-05 Relaciones y modos con alcance completo

El sistema MUST conservar tipos y modos existentes, referencias completas de padre/hijo, conteos y vínculos fuera del destino solicitado.

#### Scenario: Agrega relación nueva
- **WHEN** se confirma agrega y no existe la pareja/tipo
- **THEN** crea un vínculo con plantilla, ID y consecutivo reales de ambos extremos

#### Scenario: Agrega duplicada
- **WHEN** ya existe la misma relación acreditada
- **THEN** no crea otra fila y conserva DuplicadoEvitado y conteo coherentes

#### Scenario: Remplaza destino
- **WHEN** se confirma remplaza sobre un destino con relaciones existentes
- **THEN** aplica la sustitución compatible sólo a su ámbito y conserva vínculos ajenos y constraints

#### Scenario: Tipo respuesta
- **WHEN** la relación declarada es respuesta
- **THEN** usa la familia de vínculos autorizada para ese tipo, sin admitir nombres SQL del cliente

### Requirement: RQ-06 Revalidación concurrente y atomicidad

El sistema MUST revalidar las identidades y condiciones relevantes bajo la misma transacción que escribe y confirmar únicamente un resultado consistente.

#### Scenario: Documento eliminado o retargeting
- **WHEN** el documento/índice cambia después de preparar la acción y antes de confirmar
- **THEN** rechaza la identidad obsoleta y no modifica otro documento con un consecutivo coincidente

#### Scenario: Dos agregados concurrentes
- **WHEN** dos peticiones confirman la misma pareja/tipo
- **THEN** no terminan con vínculos duplicados y preservan la semántica de duplicado

#### Scenario: Fallo intermedio
- **WHEN** falla cualquier escritura o commit
- **THEN** no deja documento o vínculos parcialmente modificados

### Requirement: RQ-07 Fallos y diagnóstico compatibles

El sistema MUST preservar Code, UserMessage, significado de message y HTTP existentes, mantener causa interna principal/secundarios y publicar diagnóstico controlado por etapa/operación también en Production.

#### Scenario: Causa sin excepción
- **WHEN** una consulta devuelve fallo sin lanzar excepción
- **THEN** la respuesta no declara éxito y el diagnóstico conserva la causa disponible sin inventarla

#### Scenario: Rollback o logging fallido
- **WHEN** falla rollback, limpieza o logging tras un error principal
- **THEN** la causa principal no se sustituye ni se silencia el secundario en la captura interna

#### Scenario: Datos sensibles y truncado
- **WHEN** un proveedor devuelve SQL, rutas, secretos o datos documentales extensos
- **THEN** la respuesta y logs los excluyen mediante sanitización anterior al truncado; mantienen la correlación

### Requirement: RQ-08 Contexto autenticado y permisos

El sistema MUST conservar la autenticación, claims y permisos vigentes y operar sólo en el alias autenticado, sin nueva política de propiedad documental.

#### Scenario: Token o permiso ausente
- **WHEN** falta JWT o permiso de la acción
- **THEN** conserva 401/403 aplicables y no ejecuta escrituras

#### Scenario: Recurso de otro contexto
- **WHEN** una conexión o identidad aportada internamente no pertenece al alias autenticado
- **THEN** rechaza la operación y no consulta/escribe el contexto ajeno

### Requirement: RQ-09 Recursos y cancelación

El sistema MUST conservar la propiedad de recursos transaccionales y no confirmar cambios parciales cuando hay cancelación.

#### Scenario: Recursos prestados
- **WHEN** la revalidación recibe conexión y transacción del caso de uso
- **THEN** no realiza commit, rollback ni dispose de recursos que no posee

#### Scenario: Cancelación durante escritura
- **WHEN** se cancela una acción confirmada antes del commit
- **THEN** propaga la cancelación tras intentar rollback/limpieza y registra secundarios sin ocultar la causa

### Requirement: RQ-10 Persistencia separada del formulario

El sistema MUST mantener diferenciadas las acciones persistentes de estas APIs y las relaciones preparadas en el formulario, conservando consumidores ajenos a este cambio.

#### Scenario: Seleccionar sugerencia
- **WHEN** el usuario sólo selecciona un radicado o prepara una relación en el formulario
- **THEN** esta corrección backend no introduce llamadas persistentes automáticas

#### Scenario: Copiar datos y lecturas existentes
- **WHEN** se consume copiar-datos o consultas corregidas en otros tickets
- **THEN** se preserva su contrato y comportamiento fuera del alcance de estas dos acciones

### Requirement: RQ-11 Aceptación real y fixtures propios

La aceptación MUST observar API completa con login/JWT real, persistencia en MySQL local y contraste SQL independiente, distinguiendo pruebas controladas, ejecución real y omisiones.

#### Scenario: Prueba real de anexo y relación
- **WHEN** se ejecutan fixtures autorizados y delimitados
- **THEN** se observan respuestas serializadas y cambios exactos; fuera de los fixtures la integridad comprobada permanece igual

#### Scenario: Autenticación real falla
- **WHEN** el login real no está disponible
- **THEN** el arnés informa impedimento y no lo reemplaza por JWT firmado para declarar E2E aprobada

#### Scenario: Cobertura no disponible
- **WHEN** un caso requerido no dispone de datos, permisos o fixtures autorizados
- **THEN** se registra pendiente/no aplicable con fundamento; no se reutiliza automáticamente la exclusión de otro SCRUM

### Requirement: RQ-12 Documentación y revisión vigentes

El cierre MUST conservar documentación propia, diagramas e inventario contrastados con código y evidencia ejecutada de DOC, LEG y ERR antes de publicar.

#### Scenario: Cambio de fuentes
- **WHEN** cambian miembros o fuentes después de una revisión
- **THEN** se renueva la evidencia afectada y no se atribuye validez por un PASS textual previo

#### Scenario: Traspaso entre repositorios
- **WHEN** se implementa en un repositorio hermano
- **THEN** recibe explícitamente AGENTS y normas DOC/LEG/ERR, alcance, pruebas y commits revisados

### Requirement: RQ-13 Integración verificable del conjunto

El cierre MUST integrar los cambios compatibles con CI aprobado y verificar los siete repositorios del backend sin publicar PRs vacíos en repositorios de sólo contexto.

#### Scenario: Unidad final
- **WHEN** se pretende cerrar SCRUM-493
- **THEN** los PRs productivos están mergeados y el manifiesto inmutable, E2E aplicables y entrega local están verificados

#### Scenario: Ventana pública autorizada
- **WHEN** se cambia temporalmente la visibilidad para CI
- **THEN** la visibilidad privada queda restaurada y comprobada después de la operación

