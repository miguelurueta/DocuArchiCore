# jira-scrum-495 Specification

## Purpose
Proporcionar sugerencias documentales por consecutivo dentro de la plantilla seleccionada, con contexto reconocible, aislamiento, diagnóstico seguro y aceptación verificable para el consumidor de radicación.
## Requirements
### Requirement: RQ-01 — Acceso autenticado de lectura independiente

El sistema MUST exponer POST /api/radicacion/radicados/autocomplete para usuarios autenticados con contexto existente, sin políticas de propietario nuevas ni dependencia de filtros de Consulta Previa.

#### Scenario: Seguridad existente
- **WHEN** falta o expira la autenticación o aplica una restricción existente
- **THEN** conserva 401/403 sin exigir que su cuerpo sea AppResponses.

#### Scenario: Filtro de consecutivo deshabilitado
- **WHEN** un usuario habilitado consulta con el filtro CONSECUTIVO_RADICADO de Consulta Previa deshabilitado
- **THEN** el endpoint nuevo ejecuta su búsqueda propia sin llamar query ni autocomplete de campos.

### Requirement: RQ-02 — Request válido y rechazo de binding

El sistema MUST recibir idPlantilla entero positivo seguro, texto string con trim y longitud 2..60, tipo string trim/minúsculas entrante|saliente y limite entero opcional omitido=10, rango 1..20, null explícito inválido. JSON/tipos inválidos MUST producir 400 con la envoltura y código v1 correspondiente, sin consulta documental.

#### Scenario: Límites y normalización
- **WHEN** texto contiene espacios exteriores y limite se omite o vale 1 o 20
- **THEN** aplica trim, normaliza dirección y usa el límite efectivo sin convertir ceros iniciales.

#### Scenario: Entradas inválidas
- **WHEN** el cuerpo falta, JSON es ilegible o hay strings numéricos, fracciones, null, campos requeridos ausentes, texto de 1/61 o límite 0/21
- **THEN** rechaza con 400 y código SOLICITUD/PLANTILLA/TEXTO/TIPO/LIMITE_INVALIDO correspondiente, sin ProblemDetails genérico.

### Requirement: RQ-03 — Selección y configuración operativa coherentes

El sistema MUST validar contexto autenticado, existencia de plantilla y dirección de la selección; MUST exigir una sola activa por dirección antes de filtrar default, y que esa misma fila sea default y coincida con idPlantilla. Nunca sustituye selección por otra plantilla.

#### Scenario: Selección incompatible
- **WHEN** plantilla no existe o no corresponde a la dirección/selección operativa acreditada
- **THEN** devuelve 404 PLANTILLA_NO_ENCONTRADA o 400 TIPO_INVALIDO según corresponda, sin buscar en otra plantilla.

#### Scenario: Configuración inválida
- **WHEN** no hay activa, sólo hay default inactiva, la activa carece de marca o hay dos activas aunque sólo una sea default
- **THEN** devuelve 500 CONFIGURACION_INVALIDA con diagnóstico seguro; no items vacíos.

#### Scenario: Contexto inválido
- **WHEN** la autenticación existe pero alias/actor requerido es ausente o incoherente
- **THEN** devuelve 400 CONTEXTO_INVALIDO sin consultar un contexto alterno.

### Requirement: RQ-04 — Aislamiento por tabla y plantilla

El sistema MUST iniciar búsqueda en la tabla acreditada de la selección y filtrar su idPlantilla antes de ordenar/limitar, incluso si la tabla es compartida. No admite nombres SQL, alias ni columnas enviados por cliente; fallos de tabla/esquema no habilitan fuentes por defecto.

#### Scenario: Tablas distintas o compartidas
- **WHEN** hay coincidencias de otras plantillas en tabla propia o compartida
- **THEN** retorna exclusivamente documentos de la selección y no interpreta tabla del cliente.

#### Scenario: Esquema incompatible
- **WHEN** una columna acreditada/configurada o la tabla requerida no existe
- **THEN** devuelve CONFIGURACION_INVALIDA y no confunde fallo con contexto null o vacío.

### Requirement: RQ-05 — Contiene literal por consecutivo

El sistema MUST buscar sólo sobre el consecutivo con coincidencia contiene literal parametrizada, preservando el valor completo y ceros iniciales. Los caracteres %, _ y el escape del proveedor son literales.

#### Scenario: Posición y literales
- **WHEN** texto coincide al inicio, medio o final o contiene comodines/escape
- **THEN** devuelve coincidencias literales según comparación del proveedor, sin ampliar búsqueda por wildcard.

#### Scenario: Otros campos
- **WHEN** texto sólo aparece en asunto o remitente
- **THEN** no devuelve ese documento por dichos campos.

### Requirement: RQ-06 — Identidad, orden y hasMore

El sistema MUST devolver identidad documental positiva segura y única, nunca ID del índice, ordenada por consecutivo ascendente del proveedor y desempate idPlantilla/idRadicado. Obtiene limite+1 identidades válidas y devuelve hasta limite con hasMore correcto. Ambigüedad/contradicción MUST producir 409 sin parciales silenciosos.

#### Scenario: Cantidades y orden
- **WHEN** hay 0, exactamente limite o al menos limite+1 identidades válidas
- **THEN** devuelve máximo limite, orden estable y hasMore falso, falso o verdadero respectivamente.

#### Scenario: Identidad inconsistente
- **WHEN** un candidato es ambiguo, contradictorio, nulo o fuera del rango seguro
- **THEN** devuelve 409 IDENTIDAD_INCONSISTENTE sin sustituir identidad ni ocultar el candidato.

### Requirement: RQ-07 — Contexto documental completo y civil

Cada item MUST contener idRadicado, idPlantilla, radicado, label idéntico a radicado, tipo igual a la dirección validada, asunto completo, remitente descriptivo y fechaRadicacion civil YYYY-MM-DD. Los tres campos de contexto MUST estar presentes y ser null sólo ante ausencia legítima; blancos se normalizan a null. No cambia el día por UTC ni usa fecha documental/modificación/vencimiento.

#### Scenario: Contexto presente
- **WHEN** el documento contiene asunto largo, remitente y fecha de radicación
- **THEN** retorna texto completo, nombre acreditado y día civil persistido sin truncar.

#### Scenario: Contexto ausente
- **WHEN** la fuente acredita ausencia legítima de un campo opcional
- **THEN** el campo sigue presente con null; un error de esquema/proveedor no se convierte en null.

### Requirement: RQ-08 — Envoltura de éxito y vacío

El sistema MUST usar AppResponses sin cambiar JSON global: data {items,hasMore} e items camelCase explícitos, meta/AppError PascalCase. Éxito 200 con message="Consulta de radicados realizada.", Total devuelto, Page=1, PageSize efectivo, Status=ok, RequestId no vacío, ResponseVersion=1.0, RetryAfterMs/Metadata=null y errors=[]. Vacío sigue siendo éxito.

#### Scenario: Respuesta serializada
- **WHEN** se completa una búsqueda con o sin resultados
- **THEN** la respuesta HTTP contiene todos los campos/casing/tipos/null del contrato y el vacío no se convierte en 404.

### Requirement: RQ-09 — Catálogo de errores v1

El sistema MUST aplicar exactamente los once códigos RADICADOS_AUTOCOMPLETE_ del catálogo v1: seis 400 de SOLICITUD/PLANTILLA/TEXTO/TIPO/LIMITE/CONTEXTO_INVALIDO, 404 PLANTILLA_NO_ENCONTRADA, 409 IDENTIDAD_INCONSISTENTE, 500 CONFIGURACION_INVALIDA, 503 DEPENDENCIA_NO_DISPONIBLE y 500 CONSULTA_FALLIDA. En fallos usa data=null, mensaje funcional, errors no vacío con Type/Code/Message/UserMessage/Field y Message=UserMessage, contadores meta=0.

#### Scenario: Fallo técnico clasificado
- **WHEN** una dependencia presenta indisponibilidad transitoria acreditada o falla una consulta sin esa clasificación
- **THEN** devuelve 503 sólo en el primer caso y 500 CONSULTA_FALLIDA en el segundo, con Type/Field/correlación v1.

### Requirement: RQ-10 — Causa segura observable en Production

El sistema MUST preservar causa disponible y distinguir fallos secundarios, sanitizar antes de truncar y publicar Stage/Operation/TechnicalCode/TechnicalDetail seguros y correlacionados con logs en Production. No expone SQL, secretos, rutas, stack ni datos personales/documentales. Causa desconocida implica TechnicalCode=null y detalle explícito sin inventar proveedor; RetryAfterMs sólo si es conocido.

#### Scenario: Causas y sanitización
- **WHEN** hay causa conocida, desconocida, fallo sin excepción o liberación secundaria y contenido sensible después del límite de truncado
- **THEN** la causa principal se conserva internamente, HTTP/logs son seguros, correlacionados y no se fabrica diagnóstico.

#### Scenario: Producción
- **WHEN** el host ejecuta Production
- **THEN** Network conserva diagnóstico seguro sin depender de consola ni de páginas de Development.

### Requirement: RQ-11 — Lectura repetible sin mutaciones

El sistema MUST mantener búsqueda sin escrituras, relaciones, consumo de consecutivos ni reparación de configuración. La cancelación se observa antes/después de dependencias heredadas y se propaga donde hay soporte, sin éxito vacío ficticio.

#### Scenario: Repetición y cancelación
- **WHEN** el usuario repite o cancela búsquedas
- **THEN** documentos/relaciones/contadores no cambian por la búsqueda y no hay fallback a otra plantilla/base.

### Requirement: RQ-12 — Compatibilidad de documentos y consumidores existentes

El sistema MUST conservar detalle, alta y acciones existentes en ruta, JSON, códigos y estados. Los consecutivos sugeridos se entregan completos y deben ser consultables por el detalle existente; una incompatibilidad requiere resolución explícita antes de aceptación, sin truncado ni ampliación incidental.

#### Scenario: Seleccionar y consultar
- **WHEN** una sugerencia válida se consulta en el detalle actual con sus identificadores
- **THEN** el detalle recupera el mismo documento y contexto; se conservan documentos históricos de plantillas inactivas.

#### Scenario: Contrato antiguo
- **WHEN** se ejecutan regresiones de consultas/acciones/copia
- **THEN** las respuestas mantienen contratos y no aplican la envoltura nueva a endpoints históricos.

### Requirement: RQ-13 — Aceptación con evidencia real y coste

La entrega MUST distinguir pruebas controladas de E2E real login/API/MySQL local y de E2E visual. MUST cubrir Pruebas BE-01..10, BE-14..17 y FE-03/FE-13 según frontera y medir plan/coste con búsqueda de dos caracteres. No acredita un caso faltante por un inventario, fixture sintético o LIMIT; no muta datos sin autorización específica.

#### Scenario: Prueba real de lectura
- **WHEN** se dispone de candidatos reales de entrada y salida
- **THEN** HTTP y oráculo SQL independiente coinciden y snapshot antes/después conserva datos/contadores.

#### Scenario: Datos insuficientes o coste sin medir
- **WHEN** falta candidato, integración o evidencia representativa
- **THEN** el caso queda pendiente con motivo y no recibe PASS; no se crean datos ni índices automáticamente.

### Requirement: RQ-14 — Claridad y trazabilidad del cambio

La entrega MUST revisar semánticamente métodos nuevos/modificados bajo LEG y nombres de clases/interfaces/servicios/repositorios/modelos/DTO/propiedades bajo revisión manual explícita, con dominio y responsabilidad reconocibles. MUST aportar documentación propia por SCRUM y evidencia vigente LEG/ERR/DOC antes de publicación, sin renombrado histórico general ni atribuir al validador LEG cobertura de tipos que no posee.

#### Scenario: Nombres y evidencia
- **WHEN** se revisa el código nuevo o modificado
- **THEN** cada miembro/tipo tiene nombre adecuado y evidencia asociada a su fuente vigente; nombres genéricos no pasan por regex como aprobación semántica.

#### Scenario: Cierre
- **WHEN** se solicita publicar o cerrar
- **THEN** los checks aplicables, contratos/documentación y evidencias reales están completos; el plan por sí solo no certifica implementación.

