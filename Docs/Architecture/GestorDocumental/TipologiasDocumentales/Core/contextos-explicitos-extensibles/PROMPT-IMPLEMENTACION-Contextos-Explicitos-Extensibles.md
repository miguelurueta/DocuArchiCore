# Prompt de implementacion - Contextos explicitos y extensibles de tipologias documentales

## ROL

Actua como arquitecto senior .NET y agente implementador backend de DocuArchi. Realiza una correccion quirurgica, compatible y demostrable sobre la capacidad existente de Tipologias Documentales.

No empieces modificando codigo. Primero inspecciona la implementacion real, contrasta contratos, SQL, consumidores y pruebas, y registra las decisiones con evidencia.

## LECTURA OBLIGATORIA

Lee completamente antes de implementar:

1. `EXPLORACION-Contextos-Explicitos-Extensibles.md` de esta carpeta.
2. `Docs/Architecture/GestorDocumental/TipologiasDocumentales/Core/obligatoriedad-tipologias-documentales/`.
3. `Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-303-tipologias-documentales-carga-archivos/`.
4. `Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-304-resolver-contexto-tipologias-externas/`.
5. `Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-309-idrutawf-opcional-contexto/`.
6. `Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-393-obligatoriedad-tipologias-documentales/`.
7. Codigo y pruebas reales en `DocuArchi.Api`, `MiApp.DTOs`, `MiApp.Services` y `MiApp.Repository`.
8. Contratos reales de registro, estado activo y toma/restauracion de pendientes de Radicacion.
9. Implementacion legacy en `D:/imagenesda/DocuachiNet/DocuArchiNet/` cuando sea necesaria para demostrar la semantica de Workflow y Gestion Respuesta.

No inventes nombres de funciones, DTOs, tablas, columnas o contratos. Si la exploracion difiere del codigo actual, prevalece la evidencia del codigo y se documenta la diferencia.

## OBJETIVO

Corregir y hacer extensible:

```http
GET /api/gestor-documental/tipologias-documentales
Authorization: Bearer <token>
```

para que:

1. `contexto` sea explicito y autoritativo;
2. nunca se infiera `WORKFLOW` solamente por la presencia de `idTareaWf` o `idRutaWf`;
3. cada contexto valide sus propios parametros;
4. `RADICACION` V2 exija una direccion real y no asuma silenciosamente entrada;
5. `GESTION_RESPUESTA` exista como contexto funcional explicito;
6. agregar un contexto futuro requiera una estrategia aislada y su registro, sin modificar reglas distribuidas;
7. todos los contextos conserven el contrato comun V2;
8. V1 y los contextos ya implementados mantengan compatibilidad demostrada.

## INCIDENTE QUE DEBE REPRODUCIRSE

Estado recibido por una pantalla de Radicacion:

```text
idTipoTramite = 1
tipoPlantillaTramite = null
idTareaWorkflow = valido
idRutaWorkflow = valido
```

Comportamiento defectuoso:

```text
faltan direccion/contexto documental completo
  -> se observan IDs Workflow
  -> se selecciona WORKFLOW
  -> se consulta un catalogo correspondiente a otro contexto
```

Comportamiento correcto:

```text
contexto=RADICACION + direccion ausente
  -> HTTP 400 con codigo funcional sanitizado
  -> no inferir WORKFLOW
  -> no asumir RADICACION ENTRANTE
```

Una tarea y una ruta Workflow pueden coexistir en Radicacion como datos relacionados. No determinan el contexto consumidor.

## ALCANCE PERMITIDO

- Controller y OpenAPI exclusivos de Tipologias Documentales.
- Request/response DTOs exclusivos de Tipologias Documentales.
- Servicio coordinador y resolutores/estrategias de contexto.
- Repositories/providers de Tipologias Documentales solo si la nueva resolucion lo requiere.
- Registro modular en DI.
- Pruebas unitarias, contrato, integracion, repository y E2E live.
- Documentacion tecnica del ticket y actualizacion de la documentacion vigente afectada.
- Contratos de salida de Radicacion solo si la evidencia demuestra que pierden contexto/direccion y el ticket autoriza expresamente ese cambio multi-repo. Si no existe esa autorizacion, documentar la dependencia como bloqueo separado sin simular que quedo resuelta.

## FUERA DE ALCANCE ESTRICTO

No modificar:

```text
POST /api/gestor-documental/almacenamiento
AlmacenamientoDocumentalController
AlmacenarDocumentoRequest
AlmacenarDocumentoUseCase
StorageValidationPipeline
repositories transaccionales de almacenamiento
validacion al terminar/continuar Workflow
```

No agregar validacion de obligatoriedad al guardar en esta iniciativa. No eliminar ni relajar validaciones existentes.

## CONTRATO Y COMPATIBILIDAD

### Version 1

Sin `versionContrato=2`, conservar exactamente la forma y semantica publica actual. No aprovechar esta correccion para rediseñar V1.

### Version 2

Conservar la forma establecida por SCRUM-393:

```json
{
  "success": true,
  "message": "YES",
  "data": {
    "requiereTipologia": true,
    "contextoSolicitado": "RADICACION",
    "contextoResuelto": "RADICACION",
    "fuenteConfiguracion": "RA_DIG_CONFIG_DIGITALIZACION",
    "tipologias": [
      {
        "id": 85,
        "descripcion": "Documento principal",
        "obligatorio": true,
        "unico": true
      }
    ]
  },
  "meta": {
    "status": "success",
    "requestId": "...",
    "total": 1
  },
  "errors": []
}
```

No cambiar nombres, casing o significado de propiedades sin una estrategia de versionamiento adicional aprobada.

## MATRIZ MINIMA DE CONTEXTOS

| Contexto | Entrada minima esperada | Regla |
|---|---|---|
| `RADICACION` | `idTipoTramite` y `tipoPlantillaTramite` | Direccion explicita entrante/saliente; sin default silencioso en V2. |
| `WORKFLOW` | `idTareaWf`; ruta segun SCRUM-309 | Resolver y verificar contexto desde tarea; conservar compatibilidad. |
| `GESTION_RESPUESTA` | Debe determinarse con evidencia | Contexto publico propio; puede reutilizar fuente interna sin convertirse publicamente en WORKFLOW. |
| `PRODUCCION` | Contrato existente | Sin regresion. |
| `TRD_SERIE` | Contrato existente | Sin regresion. |
| `TRD_SUBSERIE` | Contrato existente | Sin regresion. |
| `MIGRACION` | Contrato existente | Sin regresion. |

`RADICACION ENTRANTE` y `RADICACION SALIENTE` son direcciones, no contextos nuevos.

## DECISION OBLIGATORIA PARA GESTION_RESPUESTA

Antes de implementar su estrategia:

1. rastrea el request desde el frontend/consumidor hasta el controller;
2. identifica los DTOs de Gestion Respuesta y los IDs realmente disponibles;
3. inspecciona las relaciones persistidas entre respuesta, radicado, tarea, ruta y tramite;
4. contrasta la asignacion/resolucion con el repositorio legacy;
5. documenta el SQL parametrizado o provider usado para llegar a tipo de tramite y direccion;
6. clasifica cada ID como autoridad, clave de resolucion, pista verificable o mera correlacion;
7. selecciona el conjunto minimo de parametros obligatorio;
8. agrega casos positivos, negativos y de inconsistencia.

No exigir `idRespuestaRadicado` solo por disponibilidad. No confiar en un ID enviado por cliente sin verificar las relaciones necesarias. Si Gestion Respuesta usa la misma configuracion de tramite que Workflow, reutiliza la capacidad interna pero conserva `contextoSolicitado` y `contextoResuelto` con semantica documentada.

## ARQUITECTURA REQUERIDA

Mantener:

```text
Controller -> Service/coordinador -> Estrategia de contexto -> Repository/provider
```

El controller:

- autentica y obtiene claims segun el patron actual;
- enlaza el query DTO;
- selecciona V1/V2 segun compatibilidad existente;
- delega;
- traduce el resultado al HTTP catalogado;
- no contiene SQL, resolucion de contexto ni reglas del modulo.

El coordinador:

- normaliza el literal de contexto de forma segura;
- obtiene exactamente una estrategia registrada;
- rechaza contextos desconocidos;
- no contiene una cadena creciente de reglas especificas.

Cada estrategia:

- declara el contexto que maneja;
- valida sus parametros;
- resuelve la configuracion efectiva;
- verifica pistas o relaciones cuando corresponda;
- reutiliza repositories/providers existentes;
- produce un resultado interno comun.

Usa una abstraccion equivalente a la siguiente solo si encaja con las convenciones reales:

```csharp
public interface ITipologiasDocumentalesContextStrategy
{
    string Contexto { get; }

    Task<TipologiasContextResult> ResolveAsync(
        SolicitaListaTipologiasDocumentalesRequest request,
        TipologiasRequestContext requestContext,
        CancellationToken cancellationToken);
}
```

No copies ciegamente esta firma. Ajustala a interfaces, cancelacion y patrones existentes. Evita un service locator. Registra estrategias mediante DI modular, no directamente en `Program.cs`.

Agregar un nuevo contexto debe limitarse idealmente a:

1. literal/identificador contractual;
2. estrategia de validacion y resolucion;
3. registro DI;
4. pruebas y documentacion.

## REGLAS FUNCIONALES OBLIGATORIAS

### RADICACION V2

- `idTipoTramite > 0`.
- `tipoPlantillaTramite` obligatorio.
- aceptar exclusivamente valores canonicos comprobados para entrada/salida.
- seleccionar la relacion SQL correspondiente a la direccion.
- direccion ausente o invalida: `400`.
- aunque lleguen `idTareaWf` e `idRutaWf`, permanecer en Radicacion.
- eliminar el fallback V2 `null/blanco => RADICACION ENTRANTE`.

Antes de cambiar el fallback, inventaria consumidores V2 actuales y documenta el impacto. Si alguno depende del defecto, actualiza coordinadamente su contrato o entrega un plan de migracion; no preserves una ambiguedad silenciosa.

### WORKFLOW

- preservar el resolver implementado y sus reglas de ruta opcional/verificable;
- no duplicar SQL si SCRUM-304 ya provee la resolucion;
- una ruta enviada que contradiga la tarea debe fallar con el codigo funcional existente;
- no absorber `GESTION_RESPUESTA` como alias implicito.

### GESTION_RESPUESTA

- contexto reconocido de primera clase;
- parametros y consulta basados en evidencia;
- relaciones de respuesta/radicado/tarea/ruta verificadas cuando sean relevantes;
- resolucion de tramite/direccion sin confiar en inferencias del frontend;
- respuesta V2 comun;
- errores funcionales propios solo cuando aporten una distincion accionable; reutilizar el catalogo comun para validaciones equivalentes.

### OTROS CONTEXTOS

Conservar el comportamiento demostrado en SCRUM-393. No inventar obligatoriedad o relaciones de tramite donde no existen.

## ERRORES Y OBSERVABILIDAD

Reutiliza `TipologiasDocumentalesErrorCatalog`, descriptor y factory existentes. Agrega codigos solamente si no existe uno semanticamente correcto.

Como minimo:

| Escenario | HTTP esperado |
|---|---:|
| Contexto ausente o desconocido | 400 |
| Parametro obligatorio faltante | 400 |
| Direccion de Radicacion ausente/invalida | 400 |
| Ruta Workflow inconsistente | 400 |
| Contexto no resoluble | 400 |
| Fallo de infraestructura | 500 sanitizado |

Registrar estructuradamente:

```text
requestId
usuarioId
contextoSolicitado
contextoResuelto
estrategia
fase/stage
fuenteConfiguracion
identificadores tecnicos permitidos
durationMs
errorCode
metaStatus
```

No registrar token, connection string, SQL completo, stack trace publico, contenido documental ni datos personales completos. Nunca devolver `ex.Message` crudo.

## CONSULTAS Y REPOSITORY

- Usar `DapperCrudEngine` y `QueryOptions` conforme a la implementacion actual.
- Parametrizar todos los valores.
- Reutilizar las operaciones existentes para lista, politica global y resolucion de contexto.
- No duplicar consultas para Gestion Respuesta si termina resolviendo la misma configuracion canonica.
- Documentar joins, cardinalidad y tratamiento de ausencia/duplicados.
- Mantener como ID publico `tipo_doc_series.Id_Tipo_Doc_Series`.
- No exponer `ID_TIPO_DOCUMENTAL_CHEQUEO`.

## PRUEBAS AUTOMATIZADAS OBLIGATORIAS

### Unitarias/servicio

- seleccion exacta de estrategia por contexto;
- contexto desconocido;
- estrategias duplicadas detectadas al arrancar o construir el coordinador;
- Radicacion entrante y saliente;
- Radicacion sin direccion;
- Radicacion con IDs Workflow presentes sin cambio de estrategia;
- Workflow con tarea valida;
- ruta Workflow ausente, valida e inconsistente conforme a SCRUM-309;
- Gestion Respuesta positiva y negativa con su clave demostrada;
- contextos existentes sin regresion;
- errores sanitizados.

### Contrato/controller

- V1 conserva `data` como arreglo.
- V2 conserva el objeto comun.
- `contextoSolicitado` y `contextoResuelto` correctos.
- `400` con `AppResponses`, codigo funcional y `requestId`.
- OpenAPI muestra todos los contextos y parametros condicionales.

### Repository/integracion

- seleccion entrante/saliente real;
- consultas parametrizadas;
- resolucion real de Workflow;
- resolucion real de Gestion Respuesta;
- ausencia de configuracion como resultado valido cuando corresponda;
- fallo tecnico propagado al factory sanitizado.

## E2E LIVE OBLIGATORIO

Antes de crear pruebas, ejecutar y conservar el inventario:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope tipologias-documentales --format json
```

Extender preferiblemente el runner live existente de SCRUM-393 si soporta limpiamente los nuevos escenarios. Crear otro archivo solo si existe una razon tecnica documentada.

El E2E debe ser real:

- API real iniciada en una URL configurada;
- autenticacion real y JWT valido;
- MySQL real con fixtures persistidos e identificados mediante consultas de precondicion independientes;
- HTTP real al endpoint;
- evidencia de status y contrato;
- datos sensibles sanitizados en reportes.

No se acepta como sustituto:

```text
mock
stub
fake
base de datos en memoria
respuesta JSON fabricada
TestServer
WebApplicationFactory
reporte historico sin ejecucion actual
descubrir el fixture usando exactamente la misma regla productiva que se pretende probar
```

Matriz E2E minima:

| Escenario | Resultado |
|---|---:|
| Radicacion entrante valida | 200 |
| Radicacion saliente valida | 200 |
| Radicacion sin direccion | 400 |
| Radicacion con tarea/ruta presentes | 200 y contexto Radicacion |
| Workflow valido | 200 |
| Workflow inconsistente | 400 |
| Gestion Respuesta valida | 200 |
| Gestion Respuesta inconsistente/incompleta | 400 |
| Contexto desconocido | 400 |
| Regresion V1 | 200 y arreglo |
| Regresion V2 restantes contextos con fixtures disponibles | 200 |

Los fixtures positivos deben demostrarse mediante una consulta de precondicion independiente de la regla bajo prueba. Si el ambiente no contiene un caso real, la prueba debe fallar como precondicion faltante; no convertirla en skip silencioso ni fabricar datos sin autorizacion.

## DOCUMENTACION

No crear una segunda fuente final paralela. Actualizar la documentacion canonica de SCRUM-393 cuando cambie la verdad vigente y crear la documentacion especifica del nuevo ticket en:

```text
Docs/GestorDocumental/TipologiasDocumentales/Core/
SCRUM-[ID]-contextos-explicitos-extensibles/
```

Como minimo:

```text
01-Resumen.md
02-Modelo-De-Requerimientos.md
03-Cambios-Tecnicos.md
04-Funciones.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
07-Pruebas.md
08-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
Evidencias/e2e-real.json
```

Documentar expresamente:

- causa del incidente;
- diferencia entre contexto, direccion y clave de resolucion;
- contrato por contexto;
- decision comprobada de Gestion Respuesta;
- funciones, parametros, retorno y errores;
- consultas SQL/providers realmente usados;
- compatibilidad V1/V2;
- instrucciones frontend: no inferir contexto por IDs;
- comandos y resultados reales de build/test/E2E;
- riesgos residuales.

## RESTRICCIONES CRITICAS

- No modificar almacenamiento.
- No crear otro endpoint si el GET existente cubre coherentemente la capacidad.
- No inferir contexto por presencia de identificadores.
- No asumir entrada cuando falta direccion en Radicacion V2.
- No convertir direcciones en contextos.
- No romper V1 ni cambiar la forma V2.
- No inventar parametros de Gestion Respuesta.
- No duplicar SQL o providers existentes sin justificacion.
- No poner SQL ni acceso a repositories en el controller.
- No registrar implementaciones concretas directamente en `Program.cs`.
- No concatenar valores del request en SQL.
- No exponer errores tecnicos, secretos o datos sensibles.
- No declarar E2E si no hubo API, JWT, DB y HTTP reales.
- No omitir la regresion de contextos existentes.

## CRITERIOS DE ACEPTACION

1. `RADICACION` V2 sin `tipoPlantillaTramite` devuelve `400` y nunca se transforma en `WORKFLOW`.
2. Una solicitud Radicacion con IDs Workflow relacionados conserva `contextoResuelto=RADICACION`.
3. Entrada y salida consultan su configuracion correcta.
4. `WORKFLOW` conserva la compatibilidad de SCRUM-304/309.
5. `GESTION_RESPUESTA` funciona como contexto explicito con parametros y consulta demostrados.
6. Un contexto nuevo puede agregarse mediante estrategia, DI, pruebas y documentacion sin cambiar el controller ni las estrategias existentes.
7. V1 y la respuesta comun V2 no cambian de forma.
8. PRODUCCION, TRD_SERIE, TRD_SUBSERIE y MIGRACION no presentan regresion.
9. Errores y logs son trazables y seguros.
10. Las pruebas unitarias, de contrato, repository/integracion y E2E live pasan con evidencia actual.
11. No existe ningun cambio productivo en el pipeline de almacenamiento.

## ENTREGA FINAL

Entregar:

- diagnostico confirmado con rutas y funciones reales;
- decisiones de contrato y compatibilidad;
- implementacion por capas;
- estrategia por cada contexto afectado;
- SQL/providers comprobados;
- pruebas y evidencia E2E live;
- documentacion y diagramas actualizados;
- lista de archivos modificados;
- comandos ejecutados y resultados;
- riesgos o dependencias pendientes, sin declarar como resuelto aquello que no pudo probarse.
