# SCRUM-427: ampliación de nombre, tema y asunto

## Estado y autorización

**Corrección posterior del usuario: este trabajo es solo backend.** React se utiliza como referencia, sin cambios ni pruebas dentro de este alcance. Se retiraron los seis archivos frontend modificados por el agente y se preservó el package-lock.json previamente modificado por el usuario. Las propuestas frontend de este documento son dependencias externas; la prueba manual del usuario permanece pendiente. Los resultados obtenidos con los cambios React retirados no acreditan el estado actual del frontend.

El usuario autorizó incorporar este diagnóstico y su corrección requerida dentro de SCRUM-427. Esta ampliación es documental y está pendiente de implementación. No sustituye ni invalida la corrección de subserie descrita en [01-Diagnostico-Y-Validacion.md](01-Diagnostico-Y-Validacion.md).

## Regla funcional confirmada

| Entrada del frontend | Destino y comportamiento en creación |
|---|---|
| nombreExpediente informado | CODIGO_UNICO toma ese nombre; máximo 70 caracteres, sin truncamiento |
| nombreExpediente ausente, null, vacío o solo espacios | CODIGO_UNICO se autogenera con el mecanismo existente |
| temaExpediente | TEMA_EXPEDIENTE recibe su propio valor |
| asuntoExpediente | ASUNTO_EXPEDIENTE recibe su propio valor |

Se permiten nombres repetidos. No copiar el nombre o el código generado a tema/asunto. Conservar el consecutivo y CODIGO_LARGO; no modificar el expediente 610 ni realizar una migración de datos históricos.

La respuesta «los valores que envíe el front» confirma independencia de tema y asunto. No define por sí sola cómo tratar su omisión en clientes antiguos o durante edición. Precisar esa compatibilidad antes de implementar; no interpretar automáticamente una omisión como instrucción de borrar información.

## Evidencia aportada por el usuario

La fila ID_EXPEDIENTE 610 contiene:

| Columna | Valor observado |
|---|---|
| CODIGO_UNICO | 2600000628 |
| CODIGO_LARGO | 26-2-141-628 |
| TEMA_EXPEDIENTE | prueba2 |
| ASUNTO_EXPEDIENTE | prueba2 |
| CODIGO_SUB_SERIE_TRD | 2 |

Esto demuestra persistencia con subserie y el nombre copiado a ambas descripciones. No acredita qué tema/asunto se escribió en los controles, ni auditoría, XML o edición.

El DDL aportado declara CODIGO_UNICO varchar(70) NOT NULL, TEMA_EXPEDIENTE longtext nullable, ASUNTO_EXPEDIENTE longtext nullable y PRIMARY KEY (ID_EXPEDIENTE, CODIGO_UNICO). No contiene un índice UNIQUE sobre CODIGO_UNICO solo. Por tanto, la clave compuesta permite códigos iguales con IDs diferentes. La tabla usa latin1; comprobar caracteres admitidos y no afirmar soporte Unicode universal.

## Diagnóstico del frontend real

Raíz revisada: `D:/imagenesda/React/DocuArchiCore.react/src`.

Referencias relativas a `modules/gestionExpedientes` (verificar líneas contra HEAD antes de editar):

- `components/ExpedienteForm/ExpedienteForm.tsx:101`: el estado contiene temaExpediente y asuntoExpediente.
- Líneas 1542/1543: ambos controles existen en modo creación; no hay que crearlos.
- `buildCreateRequest()`, línea 431: omite ambos valores al construir el payload.
- `types/expediente.types.ts:213`: ExpedienteWriteRequest tampoco declara esos campos.
- `components/ExpedienteForm/ExpedienteForm.spec.test.tsx:501`: una prueba exige que temaExpediente NO esté en el request. Debe corregirse junto con el contrato, no simplemente eliminarse.
- `services/gestionExpedientes.service.ts:670`: envía el request construido mediante POST sin recuperar los valores omitidos.
- El formulario, las validaciones y el servicio exigen actualmente nombre, con límite de 120 caracteres. Deben alinearse con nombre opcional y límite físico de 70.
- `components/ExpedientePicker/expedientePicker.model.ts:153`: la etiqueta muestra codigoUnico y alias; no prueba que se haya perdido nombreExpediente.

En edición, `buildEditRequest()` reutiliza el constructor de creación, mientras el formulario no expone los controles de tema/asunto de creación y su inicialización actual los deja vacíos. No reutilizar indiscriminadamente el nuevo mapeo si eso puede borrar descripciones existentes.

## Diagnóstico backend

- `MiApp.DTOs/DTOs/GestorDocumental/Expedientes/ExpedienteCreateDtos.cs`: el DTO de creación exige NombreExpediente mediante Required y longitud 120.
- `MiApp.Services/Service/GestorDocumental/Expedientes/CrearExpedienteUseCase.cs:200`: rechaza nombre ausente y lo transporta como nombre del comando.
- `MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteWriteRepository.cs:257`: calcula uniqueCode siempre a partir del año y consecutivo.
- La inserción usa uniqueCode para CODIGO_UNICO y command.NombreExpediente para TEMA_EXPEDIENTE y ASUNTO_EXPEDIENTE.

La causa abarca contrato, validación y persistencia; no se resuelve cambiando solo la etiqueta del selector ni una asignación SQL.

## Trabajo requerido y compatibilidad

Nota de actualización: esta sección conserva el diagnóstico inicial. La corrección backend y el contrato de edición vigente se describen en [05-Validaciones-Y-E2E-Backend.md](05-Validaciones-Y-E2E-Backend.md). React fue excluido expresamente de esta entrega.

1. Actualizar los artefactos y la composición multi-repo para incluir React, DTOs, Services y Repository; revisar API. El frontend real no debe confundirse con DocuArchiCore.Web.
2. Conectar los controles existentes a los campos independientes del contrato y sus comandos de persistencia.
3. Alinear la opcionalidad del nombre y su máximo de 70 caracteres en ambas capas, sin truncar ni añadir una prohibición de duplicados.
4. Mantener la generación de contador/código largo y generar CODIGO_UNICO solo como fallback del nombre.
5. Revisar consultas que reciben códigos, relaciones, XML, selector, detalle y edición para evitar ambigüedad con nombres repetidos. La identidad persistente debe seguir resolviéndose por ID_EXPEDIENTE.
6. Definir el comportamiento de edición antes de cambiarlo: esta autorización confirma la regla de creación, no un renombrado automático de códigos existentes.
7. Mantener fuera de alcance la mejora de observabilidad de PROMPT-16.

## Criterios de aceptación

- Nombre prueba2, tema Tema A y asunto Asunto B persisten en tres columnas distintas.
- Nombre omitido/null/vacío/espacios permite crear y genera código; tema/asunto informados se conservan.
- Dos creaciones con el mismo nombre pueden guardar IDs distintos.
- Límite 70 aceptado y 71 rechazado antes de escribir; sin truncamiento silencioso.
- El request real contiene temaExpediente y asuntoExpediente; las pruebas frontend dejan de exigir su exclusión.
- Edición no borra tema/asunto por omisión ni regenera códigos como efecto lateral.
- Subserie válida y ausente siguen funcionando; las referencias incompatibles siguen rechazándose.
- Evidencia de prueba manual/API correlacionada con ID, payload, persistencia y verificaciones de auditoría/XML aplicables, sin credenciales ni datos personales innecesarios.

**Las 38 pruebas del fix de subserie no validan esta ampliación.** Implementación, pruebas, publicación y cierre de este alcance siguen pendientes.
