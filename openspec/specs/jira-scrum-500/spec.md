# jira-scrum-500 Specification

## Purpose
TBD - created by archiving change scrum-500-prompt-04-api-workflow-radicaci-n-y-comp. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 — Selección explícita y contexto de escritura
La API nueva MUST distinguir WORKFLOW y RADICACION, acreditar el contexto en servidor y exigir IdTipologiaDocumental presente. Un entero positivo solicita asignación y null explícito solicita quitarla. MUST rechazar campo omitido, cero, negativos y tipos JSON incorrectos antes de mutar. Origen: D-04, D-10.

El contrato de diseño MUST seguir 06-Contrato-HTTP.md de la carpeta documental propia: PATCH con idDocumento positivo; Contexto/NombreGabinete/IdTipologiaDocumental presentes; WORKFLOW requiere IdTareaWf y admite IdRutaWf/Radicado como hints comprobados; RADICACION requiere Radicado y admite Tipo entrante/saliente para desambiguar, sin aceptar valores de tarea/ruta que cambien el contexto. MUST rechazar campos desconocidos, duplicados (incluidas variantes de mayúsculas), números como strings/fraccionarios y referencias fuera de rango. La normalización MUST limitarse al endpoint nuevo, conservando configuración/contratos de almacenamiento y GET.

#### Scenario: Omisión frente a null
- **WHEN** se omite IdTipologiaDocumental o su tipo no es válido
- **THEN** la API devuelve un error funcional controlado y no cambia gabinete, inventario, índice, XML ni auditoría de éxito

#### Scenario: Contexto explícito de Radicación
- **WHEN** una solicitud de RADICACION también contiene referencias Workflow
- **THEN** el servidor conserva la operación solicitada y exige su permiso y acceso; no cambia automáticamente a WORKFLOW

#### Scenario: Cuerpo con propiedades repetidas o ajenas
- **WHEN** el cuerpo duplica IdTipologiaDocumental mediante otra variante de mayúsculas o incluye campos de clasificación/usuario no admitidos
- **THEN** la API devuelve 400/TIPDOC-UPD-REQUEST-INVALID sin aplicar el último valor silenciosamente ni modificar datos

#### Scenario: Hint de ruta contradictorio
- **WHEN** el IdRutaWf positivo enviado difiere de la ruta canónica de una tarea acreditada para el actor
- **THEN** se devuelve 409/TIPDOC-UPD-CONTEXT-MISMATCH y no se elige la ruta del cliente ni otra operación

### Requirement: RQ-02 — Asignación según la regla del trámite
Para selección positiva, la API MUST resolver una regla inequívoca del trámite y dirección acreditados y aplicar su área, serie, subserie y tipología desde fuentes del servidor. MUST conservar el nombre y los índices ajenos al cambio. MUST comprobar UNICO excluyendo el documento actual y controlando concurrencia. Origen: D-03.

Conforme a la aclaración D-13, la clasificación actual del archivo MUST NOT excluir por sí sola tipologías de otras series/subseries. El origen de selección MUST respetar las reglas configuradas para el trámite y dirección acreditados, según D-03 y las secciones 4.1/8 de la exploración. La posibilidad de otras series/subseries no amplía el origen al catálogo completo fuera de esas reglas.

#### Scenario: Asignación válida
- **WHEN** el usuario autorizado selecciona una tipología con regla inequívoca aplicable
- **THEN** se persiste la clasificación de esa regla y se responde con los valores realmente guardados

#### Scenario: Tipología de otra serie o subserie
- **WHEN** una selección autorizada y aplicable al contexto identifica una tipología cuya regla pertenece a otra serie/subserie respecto del archivo actual
- **THEN** se evalúan las demás restricciones y se aplica la clasificación de destino según D-03, sin rechazar únicamente por la diferencia respecto de la clasificación actual

#### Scenario: Opciones con igual nombre e identidad distinta
- **WHEN** el catálogo ofrece dos tipologías con la misma descripción y distintos IDs públicos
- **THEN** la escritura conserva la identidad de la opción elegida y no considera ambigüedad la coincidencia del nombre por sí sola

#### Scenario: Subserie del catálogo distinta de la configurada en la regla
- **WHEN** existe una regla única y válida del trámite/dirección para la selección, pero su subserie configurada difiere de sub_serie_id_serie del catálogo
- **THEN** la clasificación de destino se obtiene de la regla conforme a D-03, sin sustituirla por la del catálogo ni rechazar solo por esa diferencia

#### Scenario: Resolución interna sin cambiar el ID público
- **WHEN** se recibe el ID de catálogo para un trámite/dirección acreditados
- **THEN** se exige una sola regla aplicable, se conserva su PK interna y se valida la identidad del catálogo por ID y serie de la regla, sin suponer que el recuento observado hoy garantiza unicidad futura

#### Scenario: Regla ambigua
- **WHEN** el ID público de catálogo no permite resolver una única regla
- **THEN** el recorrido no elige First() ni cambia el significado del ID; el cierre técnico exige desambiguación explícita antes de habilitar esa alternativa

### Requirement: RQ-03 — Retirada condicionada sin reclasificación
Al recibir null, la API MUST comprobar la política actual del trámite/dirección, quitar solo ID/descripción de tipología y conservar exactamente clasificación y nombres. MUST distinguir configuración ausente, ambigua y consulta fallida de una política permisiva. Origen: D-04, D-05, D-06.

#### Scenario: Retirada permitida
- **WHEN** la política verificada no exige tipología y se recibe null explícito
- **THEN** se retira tipología en las representaciones aplicables conservando área, serie, subserie y sus nombres

#### Scenario: Configuración no acreditada
- **WHEN** la política exige tipología o no puede determinarse de forma fiable
- **THEN** no se ejecuta una retirada basándose en el false por defecto del GET

### Requirement: RQ-04 — Permisos y acceso al recurso independientes
La implementación MUST conectar los permisos nuevos de Workflow, Radicación y Producción a perfiles persistidos, su consulta existente y asignación de capacidades durante el inicio de sesión, constructor de claims, catálogo y metadatos; MUST preservar el permiso de Migración existente. La escritura MUST acreditar además acceso al documento y a su tarea/radicado. Origen: D-10, D-11 y alcance de permisos del prompt 04. Aclaración expresa del usuario sobre la asignación en este repositorio y sus hermanos: configurar los flags mediante SQL manual autorizado, releerlos por identidad/alias del módulo y asignar sus claims JWT; no exigir un nuevo CRUD administrativo, una aplicación externa o propiedades ISesion* sin consumidor. Evidencia del criterio previo y su reconciliación: documento 33 y evidencia 285 de la carpeta propia.

#### Scenario: Perfil persistido y relectura al iniciar sesión
- **WHEN** se configura y confirma el flag de un módulo y después se inicia el módulo o se reemite el JWT
- **THEN** los lectores existentes recuperan el valor del perfil correspondiente a su identidad y alias; solo el valor 1 concede la capacidad de ese módulo, sin conceder otra ni alterar Migración. Un JWT emitido previamente conserva sus claims hasta su expiración.

#### Scenario: Permiso de otro módulo
- **WHEN** un usuario tiene capacidad Workflow pero intenta escribir en Radicación, o a la inversa
- **THEN** la operación se rechaza sin mutaciones y sin tomar el resultado del catálogo como autorización

#### Scenario: Perfil ausente
- **WHEN** no se encuentra el perfil o el usuario no tiene acceso al recurso
- **THEN** no se concede permiso por defecto ni por pertenecer a otro módulo

### Requirement: RQ-05 — Firmas y estado de expediente
La operación MUST bloquear documentos firmados electrónica o digitalmente y expedientes asociados cerrados. MUST rechazar la escritura si no puede comprobar firma, estado o consistencia de asociaciones requeridas. Origen: D-07, D-08, D-09.

Conforme a D-15, la API MUST NOT bloquear únicamente por ausencia de expediente relacionado, cuando el documento y su inventario cumplen D-14 y se acredita que no hay vínculos directos ni por índice. MUST conservar las demás restricciones y distinguir ausencia legítima de consulta fallida o referencia rota.

#### Scenario: Firma indeterminada
- **WHEN** falla una consulta de firma o faltan metadatos necesarios
- **THEN** la operación se rechaza; el error no se interpreta como documento sin firma

#### Scenario: Expediente cerrado
- **WHEN** una asociación relevante corresponde a un expediente cerrado
- **THEN** la actualización se bloquea sin efectos de persistencia ni auditoría de éxito

#### Scenario: Documento e inventario válidos sin expediente
- **WHEN** existen el documento y su inventario válido, no tienen expediente directo ni por índice y se cumplen las demás restricciones
- **THEN** se permite el cambio de tipología en gabinete e inventario con su auditoría, sin crear expediente/índice ni intentar escribir XML de expediente

#### Scenario: Referencia de expediente rota
- **WHEN** existe una referencia positiva de expediente pero no su registro, o falla la consulta necesaria para determinar las asociaciones
- **THEN** se rechaza la operación sin tratar la inconsistencia o el fallo como ausencia legítima de expediente

### Requirement: RQ-06 — Coherencia, auditoría y recuperación
La implementación MUST coordinar las representaciones verificadas de gabinete, inventario, índice y XML, y auditar valores anteriores reales, valores nuevos persistidos y usuario/contexto acreditados. MUST definir bloqueo, respaldo y reconciliación de commit incierto antes de implementar. MUST modificar el DocumentoIndizado existente sin agregar un nodo duplicado ni inventar inventario faltante. Origen: D-03, D-06, D-11.

Conforme a D-14, la operación MUST exigir la existencia del registro del documento en el gabinete acreditado y de un inventario único y válido en registro_producion_documental, vinculado a ese mismo documento/gabinete. MUST rechazar cualquier cambio si falta cualquiera de los dos, sin crear registros implícitos ni actualizar solo la representación restante. MUST revalidar existencia y vínculo al persistir para selección positiva, null y misma asignación. Conforme a D-15, la ausencia acreditada de expediente no bloquea; si existe una asociación, MUST validar su estado y coordinar las representaciones afectadas.

#### Scenario: Documento sin inventario
- **WHEN** existe el registro del documento en gabinete pero no su inventario válido asociado
- **THEN** la API rechaza la asignación o retirada de tipología, sin crear inventario ni modificar gabinete, índice, XML o auditoría de éxito

#### Scenario: Inventario sin registro del documento
- **WHEN** el inventario referencia un documento cuyo registro no existe en el gabinete acreditado
- **THEN** la API rechaza la operación sin modificar el inventario ni reconstruir el registro faltante

#### Scenario: Desaparición concurrente de un registro requerido
- **WHEN** el documento o su inventario dejan de existir o de corresponder durante la revalidación de persistencia
- **THEN** no se declara éxito ni se conserva una actualización parcial; se aplica el protocolo de rechazo y recuperación correspondiente

#### Scenario: Asociación a expediente posterior a la lectura inicial
- **WHEN** se detecta al revalidar una asociación a expediente que no existía en la lectura inicial
- **THEN** la operación no omite sus restricciones ni representaciones; se replanifica bajo el protocolo de concurrencia o se rechaza sin actualización parcial

#### Scenario: Fallo SQL o XML
- **WHEN** ocurre un fallo antes del commit, durante su confirmación o al reemplazar el archivo
- **THEN** se aplica el algoritmo de recuperación probado, se distingue fallo principal de compensación y no se declara éxito completo con consistencia sin acreditar

#### Scenario: Documento ausente del XML aplicable
- **WHEN** el XML aplicable no contiene un único DocumentoIndizado correspondiente al ID de inventario acreditado
- **THEN** se rechaza la actualización sin insertar ni duplicar ningún documento; si el nodo existe, el único campo XML que puede cambiar es Tipologia_Documental

#### Scenario: Dos actualizaciones concurrentes
- **WHEN** dos solicitudes afectan el mismo documento o documentos del mismo expediente
- **THEN** el control de concurrencia evita perder cambios SQL/XML y conserva evidencia necesaria de recuperación

### Requirement: RQ-07 — Compatibilidad y diagnóstico seguro
La API MUST reutilizar mecanismos existentes y cumplir ERR-01..ERR-08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md. MUST preservar el GET V1/V2 y sus consumidores, mantener Code/UserMessage/requestId, exponer diagnóstico técnico disponible y sanitizado, sanitizar antes de truncar y correlacionar respuesta/logs en Production. Origen: D-10, D-12 y norma local.

MUST usar AppResponses con success/message/data/meta/errors y catálogo TIPDOC-UPD-* definido en 06-Contrato-HTTP.md. Éxito HTTP 200: message=OK, data con clasificación persistida y CambioAplicado, errors vacíos y meta.RequestId/ResponseVersion=1.0. Error: success=false, message=Code estable, data=null, errors con Code/UserMessage y diagnóstico seguro en meta.Metadata.Stage/Operation/TechnicalCode/TechnicalDetail. MUST distinguir 400 binding, 401 autenticación, 403 acceso, 404 inexistencia autorizada, 406/415 negociación/contenido, 409 restricción/conflicto acreditado y 500 fallo técnico/recuperación pendiente. Un RequestId MUST NOT presentarse como clave de idempotencia.

#### Scenario: Misma asignación completamente acreditada
- **WHEN** después de todos los controles coinciden los efectos completos pretendidos y las representaciones requeridas
- **THEN** se devuelve HTTP 200 con CambioAplicado=false y valores actuales, sin mutación ni auditoría funcional de cambio inexistente; mismo ID con clasificación distinta y cero filas por sí solos no acreditan este caso

#### Scenario: Binding o autenticación previos al caso de uso
- **WHEN** el endpoint nuevo rechaza JSON o JWT antes de ejecutar el caso de uso
- **THEN** su respuesta de aplicación respeta AppResponses/código/RequestId y el status definido sin cambiar el comportamiento global de almacenamiento u otros endpoints

#### Scenario: Confirmación de transacción sin acreditar
- **WHEN** se pierde la confirmación del commit y todavía no puede determinarse la consistencia
- **THEN** no se declara éxito ni rollback confirmado; se devuelve 500/TIPDOC-UPD-RECOVERY-PENDING con diagnóstico seguro y se exige reconciliación antes de reintentos incompatibles conforme al protocolo pendiente de P-06

#### Scenario: Resultado fallido sin excepción
- **WHEN** el repositorio devuelve un resultado fallido con causa disponible
- **THEN** esa causa se conserva internamente y se publica solo su diagnóstico seguro sin inventar causas desconocidas ni exponer información sensible

#### Scenario: Consumidor del catálogo vigente
- **WHEN** los consumidores existentes consultan GET con V1 o V2
- **THEN** se conservan forma de data, significado de message, IDs, códigos y HTTP status existentes, verificados con pruebas de compatibilidad

### Requirement: RQ-08 — Evidencia ejecutada por API
SCRUM-500 MUST incluir sus pruebas unitarias, focales, HTTP/DI, integración y E2E de Workflow/Radicación, con lectura posterior independiente y fixtures autorizados; MUST conservar comandos, resultados y hashes. Componentes comunes MUST quedar documentados para SCRUM-501/SCRUM-502 sin acreditar sus endpoints. Origen: D-11, D-12.

Conforme a D-16, SCRUM-500 MUST NOT modificar el código, contratos, comportamiento, DI/configuración ni esquema de soporte del almacenamiento existente. La revisión de sus fuentes y pruebas MUST NOT convertirse en tareas de reparación de ese flujo. La actualización/recuperación de tipología MUST resolverse en sus componentes propios; reutilizar capacidades existentes sin alterar sus efectos sobre almacenamiento.

#### Scenario: Hallazgo en almacenamiento existente
- **WHEN** la revisión identifica una limitación o incompatibilidad de su escritor XML, compensador o auditoría
- **THEN** se conserva como contexto y se diseña el recorrido propio de actualización, sin modificar almacenamiento ni exigir su reparación para cerrar SCRUM-500

#### Scenario: Bloqueo propio frente a escritor existente
- **WHEN** el escritor existente no participa en el bloqueo propuesto por la nueva API
- **THEN** no se declara coordinación global ni se modifica almacenamiento para incorporarlo; se replantea la estrategia y se verifica la interacción dentro del alcance autorizado

#### Scenario: Entorno no disponible
- **WHEN** falta esquema verificado, Docker, host o autorización de cuentas/fixtures
- **THEN** se registra la limitación y se prepara el trabajo independiente sin declarar PASS de integración/E2E ni cierre completo

### Requirement: Traceability to Jira issue
The system MUST keep traceability between this OpenSpec change and Jira issue SCRUM-500.

#### Scenario: Change references Jira issue
- **WHEN** a reviewer opens the change artifacts
- **THEN** proposal and design identify Jira issue SCRUM-500

### Requirement: Cierre de refinamiento previo a implementación
El flujo de SCRUM-500 MUST cerrar las decisiones pendientes de refinement.md, el diseño contextualizado, las fuentes verificables del esquema y el contrato, y el plan atómico antes de implementar componentes de producción. La existencia de artefactos, PR coordinador o PASS estructural de OpenSpec MUST NOT interpretarse como aprobación del refinamiento.

#### Scenario: Artefactos presentes con decisiones pendientes
- **WHEN** OpenSpec informa los artefactos como done pero quedan rutas, fuentes, contrato, recuperación o composición sin cerrar
- **THEN** el agente continúa el refinamiento y mantiene pendientes las tareas de implementación en lugar de crear Controllers, DTOs o persistencia por suposición

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch, Code/UserMessage/requestId error contract, sanitization and test requirements

### Requirement: Legibilidad de metodos afectados
Los metodos C# nuevos o modificados MUST cumplir LEG-01..08 de Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md: nombres descriptivos en espanol, XML util y revision semantica con evidencia vigente; incluir la norma en traspasos a repos hermanos.

#### Scenario: Validacion previa a publicacion
- **WHEN** se revisa la implementacion para publicar
- **THEN** se valida codigo afectado y codeReadabilityReview por miembro/hash, sin aprobar significado solo por etiquetas XML ni renombrar codigo historico intacto

### Requirement: Validacion documental local al cierre
El cierre MUST aplicar DOC-01..08 de Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md contra codigo, diagramas requeridos, inventario y casos de uso existentes, conservando CI sin tareas nuevas.

#### Scenario: Documentacion incompleta antes de publicar
- **WHEN** falta un diagrama, simbolo, firma, inventario o evidencia local vigente
- **THEN** corregir la documentacion y ejecutar el control local antes de publicar; no declarar fidelidad completa solo por correspondencia estructural

