# jira-scrum-391 Specification

## Purpose
TBD - created by archiving change scrum-391-correcion-consulta-previa. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 — Referencia aditiva de copiar datos

La API MUST conservar el contrato de SCRUM-353 y agregar opcionalmente
`referencia` a `ConsultaPreviaRadicadoCampoCopiableDto`. La propiedad se omite
cuando no aplica y no reemplaza `valor` ni los códigos HTTP o de error actuales.

#### Scenario: Campo normal o solicitud previa

- **WHEN** un campo no corresponde a una referencia especial
- **THEN** su valor y mapeo mantienen la semántica previa
- **AND** `referencia` no aparece en el JSON.

### Requirement: RQ-02 — Pares especiales permitidos por lista blanca

El sistema MUST resolver solamente los pares de D-02 para el mismo tipo de
radicación y con la plantilla destino compatible. No acepta campos, tipos,
tablas, alias, SQL ni ordenamientos desde el cliente.

#### Scenario: Remitente externo compatible

- **GIVEN** un campo visible `remitente` compatible y un ID externo válido
- **WHEN** se prepara la copia
- **THEN** devuelve `rol=remitente`, `tipo=tercero_externo`, el ID tipado y
  `nombreCampoIdDestino=Destinatario_Externo_id_Dest_Ext`.

#### Scenario: Destinatario interno compatible

- **GIVEN** un campo visible `destinatario` compatible y un usuario interno activo
- **WHEN** se prepara la copia
- **THEN** devuelve `rol=destinatario`, `tipo=remitente_interno`, el ID tipado y
  `nombreCampoIdDestino=Remit_Dest_Interno_id_Remit_Dest_Int`.

El ID MUST proceder del mapeo acreditado del escritor/configuración del origen. NombreCampoIdDestino conserva su significado lógico de destino; una colisión numérica entre dominios no acredita el rol del documento.

#### Scenario: Columna histórica y dominio opuesto
- **WHEN** el nombre físico de la columna no expresa el rol semántico almacenado
- **THEN** la referencia usa el ID acreditado por el escritor y conserva el par público permitido, sin invertir todas las direcciones.

### Requirement: RQ-03 — Validación segura de la referencia

El sistema MUST resolver los IDs técnicos internamente con el `defaulalias`
autenticado. Un tercero externo debe existir; un usuario interno debe existir y
estar activo. ID nulo, cero, inexistente o inactivo omite la referencia sin
fabricar un ID.

#### Scenario: Referencia inválida o no disponible

- **WHEN** no se cumple una precondición de validación
- **THEN** el campo especial conserva texto/valor como sugerencia con `Estrategia=sugerir`, sin aplicación automática de nombre nuevo con un ID anterior
- **AND** no contiene `referencia`
- **AND** la respuesta no expone SQL, tablas, rutas, datos personales ni IDs no
  permitidos.

Una consulta fallida MUST conservar el diagnóstico y no tratarse como referencia ausente/inactiva.

#### Scenario: Proveedor fallido
- **WHEN** la consulta de referencia devuelve fallo técnico con causa disponible o no disponible
- **THEN** no devuelve éxito parcial y preserva el error seguro correlacionado.

### Requirement: RQ-04 — Sin regresión de seguridad ni persistencia

La ampliación MUST conservar `[Authorize]`, claims, `CancellationToken`,
`requestId`, sanitización y el preview de solo lectura. No debe modificar el
endpoint de detalle ni ejecutar `INSERT`, `UPDATE`, `DELETE` o transacciones de
escritura.

#### Scenario: Reintento o cancelación

- **WHEN** la operación se invoca dos veces o se cancela
- **THEN** no persiste cambios
- **AND** el `CancellationToken` se propaga a las nuevas lecturas.

### Requirement: RQ-05 — Evidencia y documentación

El cambio MUST actualizar la documentación existente de SCRUM-353, las pruebas
unitarias, de contrato y el E2E de copiar datos. Debe registrar qué pares se
soportan por tipo y los riesgos residuales.

#### Scenario: Revisión del cambio

- **WHEN** se revisa SCRUM-391
- **THEN** las decisiones D-01 a D-04 tienen trazabilidad en código, pruebas y
  documentación
- **AND** `openspec/context/OPSXJ_BACKEND_RULES.md` está aplicado.

