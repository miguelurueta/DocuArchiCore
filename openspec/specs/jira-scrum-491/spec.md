# jira-scrum-491 Specification

## Purpose
Resolver internamente configuración de tabla e identidad documental de Radicación con contexto autenticado, históricos y recursos del llamador, reutilizando la selección operativa de SCRUM-496.
## Requirements
### Requirement: RQ-01 Capacidad interna separada

El sistema SHALL ofrecer resolución de tabla, identidad y selección operativa mediante contratos internos e interfaces independientes del repositorio del alta, sin crear endpoint o DTO público.

#### Scenario: Consumo independiente del alta
- **WHEN** un consumidor obtiene la capacidad por DI
- **THEN** puede resolver sin depender de RegistrarRadicacionEntranteRepository ni ejecutar escrituras

#### Scenario: Tabla sin índice por sugerencia
- **WHEN** un consumidor necesita la tabla de una plantilla para buscar sugerencias
- **THEN** la resolución de tabla no exige una consulta al índice general por cada sugerencia

### Requirement: RQ-02 Tabla explícita autorizada por configuración

El resolvedor SHALL obtener la tabla desde configuración backend de un ID de plantilla válido dentro del contexto autenticado; SHALL verificar sintaxis, pertenencia y esquema, sin fallback fijo.

#### Scenario: Tablas distintas
- **WHEN** dos plantillas válidas configuran tablas diferentes
- **THEN** cada resolución conserva su tabla configurada y no usa rad_gestion por conveniencia

#### Scenario: Tabla compartida
- **WHEN** dos plantillas comparten una tabla permitida
- **THEN** la identidad conserva el ID de plantilla como discriminador y no considera esa condición duplicidad por sí sola

#### Scenario: Metadata insegura o incompatible
- **WHEN** la tabla es malformada, ajena al contexto o carece de columnas compatibles
- **THEN** rechaza con motivo controlado y no consulta una tabla alternativa

### Requirement: RQ-03 Identidad completa verificable

El resolvedor SHALL contrastar consecutivo completo, ID documental, ID de plantilla y tabla configurada frente al registro general y la fila real, diferenciando ausencia, ambigüedad, huérfana e inconsistencia.

#### Scenario: Identidad consistente
- **WHEN** índice, configuración y fila concuerdan
- **THEN** devuelve la identidad persistida sin sustituir IDs ni nombre físico por etiqueta

#### Scenario: Referencias contradictorias
- **WHEN** hay duplicados, IDs cruzados, referencia huérfana o discrepancia de tabla
- **THEN** rechaza con el motivo correspondiente sin seleccionar el primer resultado ni reparar datos

#### Scenario: Ausencia frente a fallo técnico
- **WHEN** no existe referencia o falla la dependencia
- **THEN** distingue ausencia válida de fallo técnico y conserva la causa disponible

### Requirement: RQ-04 Resolución histórica estable

La resolución histórica SHALL conservar plantilla e identidad persistidas aunque la plantilla esté inactiva; resolver SHALL NOT conceder permisos nuevos de transición o escritura.

#### Scenario: Inactiva histórica
- **WHEN** un documento pertenece a una plantilla inactiva válida
- **THEN** puede resolverse según las reglas históricas vigentes y no se reemplaza por la default actual

#### Scenario: Autorización del consumidor
- **WHEN** se resuelve una identidad histórica
- **THEN** siguen aplicando habilitación y reglas de operación existentes del consumidor

### Requirement: RQ-05 Selección operativa reutilizada por dirección

El servicio SHALL reutilizar el selector y revalidación entregados por SCRUM-496, preservando dirección interna, identidad esperada y resultados; SHALL NOT duplicar la política o añadir parámetros HTTP.

#### Scenario: Una activa por dirección
- **WHEN** hay una activa entrante y otra saliente coherentes
- **THEN** cada selección interna obtiene su dirección sin tratarlas como duplicidad del mismo tipo

#### Scenario: Configuración inválida
- **WHEN** hay cero o varias activas del tipo, marca incoherente o identidad incompatible
- **THEN** propaga el rechazo del selector existente sin fallback

#### Scenario: Entrante actual y saliente interna
- **WHEN** se valida el consumidor entrante y el contrato interno saliente con fixtures
- **THEN** Entrante procede del backend acreditado y el caso saliente no se presenta como flujo productivo implementado

### Requirement: RQ-06 Recursos y cancelación preservados

Las operaciones SHALL conservar conexión/transacción del llamador y revalidaciones existentes, liberar únicamente recursos propios y declarar la cancelación efectivamente soportada.

#### Scenario: Transacción del llamador
- **WHEN** se aportan conexión abierta y transacción correspondiente
- **THEN** las lecturas/revalidaciones usan esos recursos sin abrir otro ni confirmar, revertir o cerrarlos

#### Scenario: Recursos inválidos o fallo de limpieza
- **WHEN** la transacción no corresponde o falla la liberación de un recurso propio
- **THEN** rechaza el contexto inválido y conserva primaria/secundaria sin ocultarlas

#### Scenario: Cancelación observable
- **WHEN** se cancela antes o entre etapas de una operación nueva
- **THEN** interrumpe las etapas pendientes; las dependencias sin token se identifican expresamente sin prometer cancelación SQL en curso

### Requirement: RQ-07 Contexto y SQL seguros

Las consultas SHALL usar contexto backend autenticado, valores parametrizados e identificadores únicamente de metadata validada, preservando habilitación actual sin introducir propietario por registro.

#### Scenario: Aislamiento de alias
- **WHEN** el mismo ID existe en dos alias autenticados distintos
- **THEN** cada lectura usa únicamente su contexto y no reutiliza una resolución global ajena

#### Scenario: Entrada no autorizada
- **WHEN** el cliente o metadata inválida intenta aportar tabla o esquema fuera del contrato
- **THEN** no lo interpola como identificador SQL ni expone datos del otro contexto

### Requirement: RQ-08 Causa y diagnóstico compatibles

El cambio SHALL preservar causa interna conocida/desconocida y secundarios; al integrar errores en HTTP SHALL aplicar ERR-01..08 conservando contrato/status/correlación y diagnóstico sanitizado también en Production.

#### Scenario: Fallo sin excepción y secundaria
- **WHEN** la dependencia devuelve fallo sin causa o falla limpieza/logging tras una causa primaria
- **THEN** mantiene el fallo y distingue causa no disponible y secundaria sin fabricarlas

#### Scenario: Respuesta HTTP de integración
- **WHEN** se integra una causa nueva en una frontera existente
- **THEN** preserva Code/UserMessage/message/HTTP y RequestId, separa diagnóstico seguro y no serializa SQL, secretos, rutas o excepciones

#### Scenario: Evidencia ejecutada
- **WHEN** se revisa para publicar
- **THEN** apiErrorReview justifica alcance y aporta evidencia real aplicable; un host controlado no acredita endpoints aún no adoptados

### Requirement: RQ-09 Composición modular y adopción explícita

La capacidad SHALL registrarse con interfaces en la composición modular existente y entregar contratos/garantías a SCRUM-492..495, sin registrar servicios individuales en Program.cs ni declarar adoptados consumidores pendientes.

#### Scenario: Resolución DI
- **WHEN** se crea el contenedor con la composición real de Consulta Previa
- **THEN** resuelve la capacidad y reutiliza el motor registrado sin dependencia del controller o del alta

#### Scenario: Traspaso posterior
- **WHEN** BE-02..05 reciben la capacidad
- **THEN** disponen de entradas, resultados, motivos, ownership, cancelación y límites de adopción documentados

### Requirement: RQ-10 Pruebas por garantía y datos reales

La aceptación SHALL distinguir pruebas focales, integración y lecturas reales; SHALL conservar datos compartidos y registrar comandos, resultados, omisiones y alcance por caso.

#### Scenario: Matriz aislada
- **WHEN** se ejecutan configuraciones inválidas y fallos inducidos
- **THEN** usa fixtures autorizados y no repara referencias reales para pasar

#### Scenario: Lectura real
- **WHEN** se comprueba el entorno MySQL local autorizado
- **THEN** el resultado muestra las garantías observadas sin mutar datos compartidos ni atribuir E2E a mocks o inventario

### Requirement: RQ-11 LEG y DOC vigentes

Los métodos C# afectados SHALL cumplir LEG-01..08 y la documentación propia SHALL cumplir DOC-01..08 al cierre, con símbolos reales, evidencia vigente y enlaces a antecedentes, sin añadir jobs CI.

#### Scenario: Revisión de métodos
- **WHEN** se revisa un miembro nuevo o modificado
- **THEN** nombre/XML describen comportamiento y parámetros reales, y la aceptación semántica corresponde a su hash vigente

#### Scenario: Cierre documental
- **WHEN** se prepara la publicación de implementación
- **THEN** contratos/inventario/diagramas/casos coinciden con fuentes reales y existe validación local vigente sin confundirla con fidelidad funcional

### Requirement: RQ-12 Trazabilidad y secuencia del cambio

El cambio SHALL mantener su carpeta por SCRUM, el impacto real por repositorio y la secuencia de entrega compatible; SHALL preservar contratos existentes y responsabilidades de BE-02..05.

#### Scenario: Alcance verificable
- **WHEN** se revisa el plan o sus PRs
- **THEN** Models/Repository/Services/API tienen responsabilidad concreta, DTOs no recibe PR vacío y PDF grande/flujo saliente quedan fuera

#### Scenario: Publicación medida
- **WHEN** se autoriza publicar implementación con gates vigentes
- **THEN** fija unidad propia por SHA y usa MeasurePublish en publish, sin presentar planning o validación textual como implementación aprobada

