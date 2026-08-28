## Context

- Jira issue key: SCRUM-391
- Jira summary: CORRECION-CONSULTA-PREVIA
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-391

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT ARQUITECTONICO - Backend Consulta Previa Radicado BE-08 - Referencias especiales de remitente y destinatario en copiar datos Rol y objetivo Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Actualiza de forma incremental la API ya publicada: POST /api/radicacion/consulta-previa/copiar-datos para que, cuando el campo copiable represente un remitente o un destinatario , entregue su identificador de negocio tipado, además del texto visible. La API continua siendo un preview de solo lectura : no crea ni actualiza radicados, terceros, destinatarios ni plantillas. No reabras ni alteres el OpenSpec archivado de SCRUM-353. Crea un cambio OpenSpec nuevo para esta ampliacion y, antes de implementar, confirma con la configuracion real de la plantilla cuales pares de campo representan una referencia especial en entrante y en saliente . Contexto obligatorio Lee primero, en este orden: Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-00-GUIA-IMPLEMENTACION-CONSULTA-PREVIA-RADICADO.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-03-DETALLE-RADICADO-CONSULTA-PREVIA.md
Docs/Architecture/Radicacion/ConsultaPrevia/PROMPT-BE-05-COPIAR-DATOS-RADICADO-CONSULTA-PREVIA.md
Docs/Radicacion/ConsultaPrevia/Core/SCRUM-353-copiar-datos-radicado-consulta-previa/
openspec/changes/archive/2026-07-29-scrum-353-api-copiar-datos-consulta-previa/ El comportamiento existente usa ConsultaPreviaRadicadoActionService.BuildCampoMapping y retorna por cada campo valor , pero no una referencia tipada. Existen identificadores de negocio ya usados por la radicacion entrante: Remitente.id_Dest_Ext                 -> tercero externo
Destinatario.id_Remit_Dest_Int        -> remitente/destinatario interno
Destinatario_Externo_id_Dest_Ext      -> campo tecnico de tercero externo
Remit_Dest_Interno_id_Remit_Dest_Int  -> campo tecnico interno No asumas que el mismo rol tiene la misma semantica en entrante y saliente . Deriva la pareja permitida de la configuracion de plantilla y de los mecanismos de radicacion existentes; documenta el resultado. Resultado funcional esperado La respuesta conserva el contrato existente y agrega de forma aditiva y opcional una referencia solo para campos especiales compatibles. {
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
} Contrato propuesto: type ConsultaPreviaRadicadoReferenciaEspecialDto = {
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
}; referencia se omite cuando no aplica; no retorna null . No reemplaces valor , no cambies los nombres existentes, el envelope AppResponses<T> , los codigos HTTP ni los codigos de error ya publicados. Reglas de dominio y seguridad Solo habilita referencias para una lista blanca centralizada de pares aprobados rol + tipo + campo identificador . No aceptes esa lista, nombre de campo, tabla, columna, alias, SQL u ordenamiento desde el cliente. El ID es una referencia de negocio del selector de tercero/usuario, no un identificador operativo del radicado. Nunca expongas idRadicado , idPlantilla , idExpediente , idEstadoRadicado , idTarea , consecutivos ni cualquier identificador no aprobado. Solo adjunta la referencia si el campo origen, el campo destino y su campo identificador son compatibles, pertenecen al mismo defaulalias y el ID es positivo y vigente segun el mecanismo reutilizable existente. No infieras IDs a partir de valor , etiquetas ni texto mostrado. No permitas que camposDestinoActuales suministre o reemplace una referencia. Si falta el ID, es invalido, no existe, no esta activo o no hay campo destino compatible, no fabriques una referencia. Conserva el comportamiento seguro actual: reporta el campo como no mapeado con un motivo funcional sanitizado o retorna el error catalogado que corresponda. Conserva [Authorize] , los claims defaulalias y usuarioid , el permiso existente de copiar datos, CancellationToken , requestId , sanitizacion y trazabilidad. No registres el valor visible del tercero ni el ID de la referencia en logs. Loguea solo conteos, tipo de referencia, resultado de validacion y requestId . No ejecutes INSERT , UPDATE , DELETE , transacciones de escritura ni llamadas que creen/editen terceros. Esta API solo prepara el preview. No migres controles o estado legacy: Button_* , Hidden_* , FindControl , UpdatePanel , __doPostBack , HTML, scripts, IDs DOM o SQL concatenado. Arquitectura de implementacion Antes de agregar clases, rastrea los mecanismos existentes en DocuArchi.Api , MiApp.DTOs , MiApp.Models , MiApp.Services y MiApp.Repository . Reutiliza los servicios de detalle, estructura de plantilla y validacion de terceros ya registrados en DI. No dupliques consultas ni crees un endpoint adicional. Flujo esperado: POST copiar-datos
  -> Controller (auth, claims, requestId)
  -> ConsultaPreviaRadicadoService
  -> ConsultaPreviaRadicadoActionService
  -> detalle origen + estructura destino + resolucion interna de referencia especial
  -> mapping por lista blanca
  -> AppResponses<ConsultaPreviaRadicadoCopiarDatosResponseDto> La resolucion del identificador puede usar un campo tecnico no visible al usuario, pero debe permanecer interna hasta que se determine que el par permitido puede recibirlo. El endpoint de detalle de SCRUM-352 no debe empezar a exponer campos ocultos por esta necesidad. Implementa, o adapta en la capa correcta, como minimo: ConsultaPreviaRadicadoReferenciaEspecialDto
ConsultaPreviaRadicadoReferenciaEspecialModel
ResolveReferenciaEspecial / TryResolveReferenciaEspecial
lista blanca de pares especiales Si una capacidad existente ya valida la vigencia y pertenencia de tercero/remitente, reutilizala. Si no existe, agrega la consulta parametrizada minima en el repositorio correcto usando DapperCrudEngine + QueryOptions ; no hagas SQL libre ni resuelvas la referencia en el controller. Documentacion existente que se debe actualizar Actualiza, no dupliques, la documentacion de: Docs/Radicacion/ConsultaPrevia/Core/SCRUM-353-copiar-datos-radicado-consulta-previa/ Archivos obligatorios: 00-Contexto-Del-Ticket/02-Alcance.md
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
Diagramas/04-Clases.md La actualizacion debe dejar claro: los pares especiales realmente soportados por tipo de radicacion; que referencia es opcional, aditiva y nunca un ID operativo; el contrato JSON de exito, ausencia de referencia y error; como React debe aplicar de forma atomica el texto y el ID al borrador, sin persistir; las reglas de autorizacion, alias, vigencia, sanitizacion y observabilidad; la decision tomada si un par especial no puede soportarse todavia. Actualiza tambien este prompt, PROMPT-BE-08-REFERENCIAS-ESPECIALES-COPIAR-DATOS.md , solo si durante la implementacion se descubre una ruta, par de campos o regla diferente. No reescribas retroactivamente BE-05; este prompt es una ampliacion versionada. Matriz obligatoria de no regresion Ejecuta y deja evidencia en 07-Pruebas.md : Escenario Resultado obligatorio Solicitud SCRUM-353 sin campos especiales Misma respuesta y semantica previas; referencia omitida. Campo dinamico normal compatible Sin referencia ; valor y mapeo sin cambios. Remitente externo compatible con ID valido Texto, ID tipado, rol, tipo y campo destino correctos. Destinatario interno compatible con ID valido Texto, ID tipado, rol, tipo y campo destino correctos. Tipo de referencia origen/destino incompatible No copia el ID; motivo controlado. ID cero, nulo, inexistente o inactivo No fabrica referencia ni degrada la seguridad. Plantilla destino sin campo identificador No copia referencia; respuesta controlada. Alias, permiso o claim invalido Conserva los HTTP y errores sanitizados existentes. entrante y saliente Cada par queda validado o documentado explícitamente como no soportado. Doble invocacion/cancelacion Sin persistencia y con propagacion de CancellationToken . Error de dependencia No filtra SQL, tablas, rutas, datos personales ni IDs de terceros. Endpoint detalle SCRUM-352 Su payload publico no cambia ni revela campos ocultos. Ejecuta como minimo: dotnet build DocuArchiCore.sln
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "ConsultaPreviaRadicado"
node --test Tools/e2e-agent/test/consultaPreviaRadicadoCopiarDatos.live.e2e.test.js Agrega pruebas unitarias, controller, contrato y E2E real para los dos casos especiales soportados. Conserva y ejecuta los casos E2E ya existentes de copiar datos. Si no hay ambiente E2E, no declares el cambio cerrado: documenta el bloqueo, evidencia, riesgo residual y plan de reejecucion. Entregable final Entrega: Repositorios y archivos modificados, separados por repositorio. Pares especiales habilitados y pares rechazados, con su justificacion. Contrato final y un ejemplo de respuesta compatible. Evidencia de que no hubo persistencia, fuga de IDs operativos ni regresion del contrato actual. Resultado de build, pruebas focales, contrato y E2E. Lista exacta de documentacion actualizada y riesgos residuales.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-391-correcion-consulta-previa.

## PR Composition Strategy

Strategy: pending

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |