## MODIFIED Requirements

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
