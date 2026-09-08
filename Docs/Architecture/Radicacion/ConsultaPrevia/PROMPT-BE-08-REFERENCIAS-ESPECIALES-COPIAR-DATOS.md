# PROMPT ARQUITECTONICO - Backend Consulta Previa Radicado
# BE-08 - Referencias especiales de remitente y destinatario en copiar datos

## Rol y objetivo

Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Actualiza de forma incremental la API ya publicada:

```text
POST /api/radicacion/consulta-previa/copiar-datos
```

para que, cuando el campo copiable represente un **remitente** o un **destinatario**, entregue su identificador de negocio tipado, además del texto visible. La API continua siendo un **preview de solo lectura**: no crea ni actualiza radicados, terceros, destinatarios ni plantillas.

No reabras ni alteres el OpenSpec archivado de SCRUM-353. Crea un cambio OpenSpec nuevo para esta ampliacion y, antes de implementar, confirma con la configuracion real de la plantilla cuales pares de campo representan una referencia especial en `entrante` y en `saliente`.

## Contexto obligatorio

Lee primero, en este orden:

```text
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-00-GUIA-IMPLEMENTACION-CONSULTA-PREVIA-RADICADO.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-03-DETALLE-RADICADO-CONSULTA-PREVIA.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-05-COPIAR-DATOS-RADICADO-CONSULTA-PREVIA.md
Docs/Radicacion/ConsultaPrevia/Core/SCRUM-353-copiar-datos-radicado-consulta-previa/
openspec/changes/archive/2026-07-29-scrum-353-api-copiar-datos-consulta-previa/
```

El comportamiento existente usa `ConsultaPreviaRadicadoActionService.BuildCampoMapping` y retorna por cada campo `valor`, pero no una referencia tipada. Existen identificadores de negocio ya usados por la radicacion entrante:

```text
Remitente.id_Dest_Ext                 -> tercero externo
Destinatario.id_Remit_Dest_Int        -> remitente/destinatario interno
Destinatario_Externo_id_Dest_Ext      -> campo tecnico de tercero externo
Remit_Dest_Interno_id_Remit_Dest_Int  -> campo tecnico interno
```

No asumas que el mismo rol tiene la misma semantica en `entrante` y `saliente`. Deriva la pareja permitida de la configuracion de plantilla y de los mecanismos de radicacion existentes; documenta el resultado.

## Resultado funcional esperado

La respuesta conserva el contrato existente y agrega de forma **aditiva y opcional** una referencia solo para campos especiales compatibles.

```json
{
  "nombreCanonico": "remitente",
  "etiqueta": "REMITENTE",
  "valor": "EMSA",
  "estrategia": "copiar",
  "sobrescribeValorExistente": true,
  "referencia": {
    "rol": "remitente",
    "tipo": "tercero_externo",
    "id": 123,
    "nombreCampoIdDestino": "Destinatario_Externo_id_Dest_Ext"
  }
}
```

Contrato propuesto:

```ts
type ConsultaPreviaRadicadoReferenciaEspecialDto = {
  rol: 'remitente' | 'destinatario';
  tipo: 'tercero_externo' | 'remitente_interno';
  id: number;
  nombreCampoIdDestino: string;
};

type ConsultaPreviaRadicadoCampoCopiableDto = {
  nombreCampoOrigen: string;
  nombreCampoDestino: string;
  nombreCanonico: string;
  etiqueta: string;
  valor: string | number | boolean | null;
  estrategia: 'copiar' | 'sugerir' | 'ignorar';
  sobrescribeValorExistente: boolean;
  referencia?: ConsultaPreviaRadicadoReferenciaEspecialDto;
};
```

`referencia` se omite cuando no aplica; no retorna `null`. No reemplaces `valor`, no cambies los nombres existentes, el envelope `AppResponses<T>`, los codigos HTTP ni los codigos de error ya publicados.

## Reglas de dominio y seguridad

1. Solo habilita referencias para una lista blanca centralizada de pares aprobados `rol + tipo + campo identificador`. No aceptes esa lista, nombre de campo, tabla, columna, alias, SQL u ordenamiento desde el cliente.
2. El ID es una referencia de negocio del selector de tercero/usuario, no un identificador operativo del radicado. Nunca expongas `idRadicado`, `idPlantilla`, `idExpediente`, `idEstadoRadicado`, `idTarea`, consecutivos ni cualquier identificador no aprobado.
3. Solo adjunta la referencia si el campo origen, el campo destino y su campo identificador son compatibles, pertenecen al mismo `defaulalias` y el ID es positivo y vigente segun el mecanismo reutilizable existente.
4. No infieras IDs a partir de `valor`, etiquetas ni texto mostrado. No permitas que `camposDestinoActuales` suministre o reemplace una referencia.
5. Si falta el ID, es invalido, no existe, no esta activo o no hay campo destino compatible, no fabriques una referencia. Conserva el comportamiento seguro actual: reporta el campo como no mapeado con un motivo funcional sanitizado o retorna el error catalogado que corresponda.
6. Conserva `[Authorize]`, los claims `defaulalias` y `usuarioid`, el permiso existente de copiar datos, `CancellationToken`, `requestId`, sanitizacion y trazabilidad.
7. No registres el valor visible del tercero ni el ID de la referencia en logs. Loguea solo conteos, tipo de referencia, resultado de validacion y `requestId`.
8. No ejecutes `INSERT`, `UPDATE`, `DELETE`, transacciones de escritura ni llamadas que creen/editen terceros. Esta API solo prepara el preview.
9. No migres controles o estado legacy: `Button_*`, `Hidden_*`, `FindControl`, `UpdatePanel`, `__doPostBack`, HTML, scripts, IDs DOM o SQL concatenado.

## Arquitectura de implementacion

Antes de agregar clases, rastrea los mecanismos existentes en `DocuArchi.Api`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Services` y `MiApp.Repository`. Reutiliza los servicios de detalle, estructura de plantilla y validacion de terceros ya registrados en DI. No dupliques consultas ni crees un endpoint adicional.

Flujo esperado:

```text
POST copiar-datos
  -> Controller (auth, claims, requestId)
  -> ConsultaPreviaRadicadoService
  -> ConsultaPreviaRadicadoActionService
  -> detalle origen + estructura destino + resolucion interna de referencia especial
  -> mapping por lista blanca
  -> AppResponses<ConsultaPreviaRadicadoCopiarDatosResponseDto>
```

La resolucion del identificador puede usar un campo tecnico no visible al usuario, pero debe permanecer interna hasta que se determine que el par permitido puede recibirlo. El endpoint de detalle de SCRUM-352 no debe empezar a exponer campos ocultos por esta necesidad.

Implementa, o adapta en la capa correcta, como minimo:

```text
ConsultaPreviaRadicadoReferenciaEspecialDto
ConsultaPreviaRadicadoReferenciaEspecialModel
ResolveReferenciaEspecial / TryResolveReferenciaEspecial
lista blanca de pares especiales
```

Si una capacidad existente ya valida la vigencia y pertenencia de tercero/remitente, reutilizala. Si no existe, agrega la consulta parametrizada minima en el repositorio correcto usando `DapperCrudEngine + QueryOptions`; no hagas SQL libre ni resuelvas la referencia en el controller.

## Documentacion existente que se debe actualizar

Actualiza, no dupliques, la documentacion de:

```text
Docs/Radicacion/ConsultaPrevia/Core/SCRUM-353-copiar-datos-radicado-consulta-previa/
```

Archivos obligatorios:

```text
00-Contexto-Del-Ticket/02-Alcance.md
00-Contexto-Del-Ticket/04-Reglas-Criticas.md
00-Contexto-Del-Ticket/05-Criterios-De-Aceptacion.md
00-Contexto-Del-Ticket/06-Decision-De-Implementacion.md
01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
07-Pruebas.md
08-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

La actualizacion debe dejar claro:

- los pares especiales realmente soportados por tipo de radicacion;
- que `referencia` es opcional, aditiva y nunca un ID operativo;
- el contrato JSON de exito, ausencia de referencia y error;
- como React debe aplicar de forma atomica el texto y el ID al borrador, sin persistir;
- las reglas de autorizacion, alias, vigencia, sanitizacion y observabilidad;
- la decision tomada si un par especial no puede soportarse todavia.

Actualiza tambien este prompt, `PROMPT-BE-08-REFERENCIAS-ESPECIALES-COPIAR-DATOS.md`, solo si durante la implementacion se descubre una ruta, par de campos o regla diferente. No reescribas retroactivamente BE-05; este prompt es una ampliacion versionada.

## Matriz obligatoria de no regresion

Ejecuta y deja evidencia en `07-Pruebas.md`:

| Escenario | Resultado obligatorio |
|---|---|
| Solicitud SCRUM-353 sin campos especiales | Misma respuesta y semantica previas; `referencia` omitida. |
| Campo dinamico normal compatible | Sin `referencia`; `valor` y mapeo sin cambios. |
| Remitente externo compatible con ID valido | Texto, ID tipado, rol, tipo y campo destino correctos. |
| Destinatario interno compatible con ID valido | Texto, ID tipado, rol, tipo y campo destino correctos. |
| Tipo de referencia origen/destino incompatible | No copia el ID; motivo controlado. |
| ID cero, nulo, inexistente o inactivo | No fabrica referencia ni degrada la seguridad. |
| Plantilla destino sin campo identificador | No copia referencia; respuesta controlada. |
| Alias, permiso o claim invalido | Conserva los HTTP y errores sanitizados existentes. |
| `entrante` y `saliente` | Cada par queda validado o documentado explícitamente como no soportado. |
| Doble invocacion/cancelacion | Sin persistencia y con propagacion de `CancellationToken`. |
| Error de dependencia | No filtra SQL, tablas, rutas, datos personales ni IDs de terceros. |
| Endpoint detalle SCRUM-352 | Su payload publico no cambia ni revela campos ocultos. |

Ejecuta como minimo:

```text
dotnet build DocuArchiCore.sln
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicado"
node --test Tools/e2e-agent/test/consultaPreviaRadicadoCopiarDatos.live.e2e.test.js
```

Agrega pruebas unitarias, controller, contrato y E2E real para los dos casos especiales soportados. Conserva y ejecuta los casos E2E ya existentes de copiar datos. Si no hay ambiente E2E, no declares el cambio cerrado: documenta el bloqueo, evidencia, riesgo residual y plan de reejecucion.

## Entregable final

Entrega:

1. Repositorios y archivos modificados, separados por repositorio.
2. Pares especiales habilitados y pares rechazados, con su justificacion.
3. Contrato final y un ejemplo de respuesta compatible.
4. Evidencia de que no hubo persistencia, fuga de IDs operativos ni regresion del contrato actual.
5. Resultado de build, pruebas focales, contrato y E2E.
6. Lista exacta de documentacion actualizada y riesgos residuales.
