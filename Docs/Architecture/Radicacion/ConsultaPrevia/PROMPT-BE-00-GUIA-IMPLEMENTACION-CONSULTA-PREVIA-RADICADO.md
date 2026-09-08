# Guia tecnica de implementacion - Consulta Previa Radicado

## Proposito

Esta guia ordena los prompts backend para migrar la funcionalidad legacy `Panel_Val_Radicacion` hacia APIs REST modernas de DocuArchiCore.

La funcionalidad pertenece al flujo de radicacion. No es una pantalla independiente de consulta historica de radicados.

## Regla principal

Implementar un prompt por vez.

No mezclar consultas con mutaciones en el mismo PR, salvo que el Scrum lo exija explicitamente y se documente el riesgo.

## Evidencia legacy obligatoria

Ruta raiz legacy:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\
```

Rutas legacy a revisar antes de implementar:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\WebFormRadicacionEntrante.aspx
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\WebFormRadicacionEntrante.aspx.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\js\radicacion\WebFormRadicacionEntrante.js
```

Elementos legacy fuente:

```text
Panel_Val_Radicacion
Button_consulta_val_radicacion
Button_lipiar_val_radicacion
GridView_val_radicacion
Button_Asignar_nuevo_radicado
Button_Asignar_relacionado_expediente
Button_Asignar_radicado_relacionado
Hidden_resultado_consulta_previa
Hidden_selecion_radicado
Hidden_resultado_asignacion_radicado
CheckBox_val_remplaza
CheckBox_val_agrega
```

Eventos/acciones legacy observadas:

```text
v_d_r_012             -> ver documentos del radicado
a_nuevo_radic         -> copiar datos del radicado seleccionado
a_asig_dat_expe       -> anexar el nuevo radicado al expediente seleccionado
retorna_check_radicados_gred() -> relacionar radicados seleccionados
close_popup_valida()  -> cerrar panel legacy
prevent(event,this)   -> despachar accion de fila
prevent_scrol(event,this) -> manejo visual de grilla legacy
```

## Deuda tecnica legacy que no se debe migrar

Prohibido trasladar al codigo moderno:

```text
WebForms
UpdatePanel
GridView
__doPostBack
FindControl
Hidden
HiddenField
HtmlInputHidden
botones ocultos
postbacks
ids HTML como contrato
checkboxes de grilla para seleccion masiva
funciones JS legacy como contrato backend
SQL concatenado
HTML construido en backend
modales WebForms
```

Los nombres legacy pueden aparecer en documentacion, analisis legacy y pruebas de deuda tecnica, pero no como dependencia productiva de la API moderna.

## Orden recomendado

| Orden | Prompt | Tipo | Objetivo | Endpoint principal | Depende de | Desbloquea |
|---:|---|---|---|---|---|---|
| 1 | `PROMPT-BE-01-ESTRUCTURA-CAMPOS-CONSULTA-PREVIA.md` | Consulta | Entregar estructura dinamica de campos consultables por plantilla. | `GET /api/radicacion/consulta-previa/plantillas/{idPlantilla}/estructura` | Plantilla radicacion moderna | FE filtros dinamicos |
| 2 | `PROMPT-BE-02-QUERY-RADICADOS-CONSULTA-PREVIA-APPTABLE.md` | Consulta | Buscar radicados por filtros dinamicos con paginacion server-side compatible con AppTable. | `POST /api/radicacion/consulta-previa/query` | BE-01 | FE tabla resultados |
| 3 | `PROMPT-BE-03-DETALLE-RADICADO-CONSULTA-PREVIA.md` | Consulta | Devolver detalle vertical completo del radicado seleccionado. | `GET /api/radicacion/consulta-previa/{radicado}/detalle` | BE-02 | FE detalle bajo demanda |
| 4 | `PROMPT-BE-04-DOCUMENTOS-RADICADO-CONSULTA-PREVIA.md` | Consulta | Devolver documentos del radicado para AppTreeTable y visor PDF existente. | `GET /api/radicacion/consulta-previa/{radicado}/documentos` | BE-02 | FE documentos |
| 5 | `PROMPT-BE-05-COPIAR-DATOS-RADICADO-CONSULTA-PREVIA.md` | Mutacion/Preparacion | Preparar payload tipado para copiar datos al formulario de radicacion. | `POST /api/radicacion/consulta-previa/copiar-datos` | BE-03 | FE copiar datos |
| 6 | `PROMPT-BE-06-ANEXAR-EXPEDIENTE-RELACIONAR-RADICADOS.md` | Mutacion | Anexar expediente y relacionar radicados con modo reemplaza/agrega. | `POST /api/radicacion/consulta-previa/anexar-expediente`, `POST /api/radicacion/consulta-previa/relacionar` | BE-03 | FE acciones de relacion |
| 7 | `PROMPT-BE-07-PRUEBAS-CONTRATO-SEGURIDAD-OBSERVABILIDAD.md` | Calidad | Blindar contratos, seguridad, deuda legacy, observabilidad y documentacion. | Varios | BE-01 a BE-06 | Cierre enterprise |

## Rutas canonicas modernas

Controller:

```text
DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs
```

DTOs:

```text
MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs
```

Services:

```text
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/IConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/ConsultaPreviaRadicadoService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Estructura/IConsultaPreviaRadicadoEstructuraService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Estructura/ConsultaPreviaRadicadoEstructuraService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Query/IConsultaPreviaRadicadoQueryService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Query/ConsultaPreviaRadicadoQueryService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/IConsultaPreviaRadicadoActionService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionService.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorCatalog.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorDescriptor.cs
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/ConsultaPreviaRadicadoErrorResponseFactory.cs
```

### Regla anti-deuda para services

La raiz de `MiApp.Services/Service/Radicacion/ConsultaPrevia/` no debe contener archivos `.cs` directos ni convertirse en carpeta plana.

La fachada/orquestador del componente debe vivir en `Core/`:

```text
Core/IConsultaPreviaRadicadoService.cs
Core/ConsultaPreviaRadicadoService.cs
```

Esos archivos son fachada/orquestador del componente y solo deben coordinar casos de uso. La raiz solo puede contener subcarpetas:

```text
Core/
Estructura/
Query/
Detalle/
Documentos/
Acciones/
Errors/
Mapping/
Validation/
Options/
```

Regla:

- Prohibido crear archivos `.cs` directamente en `MiApp.Services/Service/Radicacion/ConsultaPrevia/`.
- La fachada/orquestador del componente debe vivir en `Core/`.
- BE-01 implementa `Estructura/`.
- BE-02 implementa `Query/`.
- BE-03 implementa `Detalle/`.
- BE-04 implementa `Documentos/`.
- BE-05 y BE-06 implementan `Acciones/`.
- `Errors/` concentra catalogo, descriptor y factory de errores.
- No crear helpers, validadores, mappers ni servicios especificos en la raiz.
- Si el controller necesita una sola dependencia, puede inyectar la fachada `IConsultaPreviaRadicadoService`; la fachada delega al servicio especifico.
- Si el controller queda mas claro inyectando el caso de uso especifico, documentar la decision. En ambos casos, no duplicar logica entre fachada y subservicios.

Repositories:

```text
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/ConsultaPreviaRadicadoRepository.cs
MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/ConsultaPreviaRadicadoDocumentoRepository.cs
```

Models:

```text
MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs
```

DI:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs
```

## Nombres canonicos

Usar estos nombres modernos en codigo:

```text
ConsultaPreviaRadicadoController
IConsultaPreviaRadicadoService
ConsultaPreviaRadicadoService
IConsultaPreviaRadicadoEstructuraService
ConsultaPreviaRadicadoEstructuraService
IConsultaPreviaRadicadoQueryService
ConsultaPreviaRadicadoQueryService
IConsultaPreviaRadicadoRepository
ConsultaPreviaRadicadoRepository
IConsultaPreviaRadicadoDocumentoRepository
ConsultaPreviaRadicadoDocumentoRepository
IConsultaPreviaRadicadoActionService
ConsultaPreviaRadicadoActionService
ConsultaPreviaRadicadoCampoDto
ConsultaPreviaRadicadoQueryRequestDto
ConsultaPreviaRadicadoQueryResponseDto
ConsultaPreviaRadicadoRowDto
ConsultaPreviaRadicadoDetalleDto
ConsultaPreviaRadicadoDocumentoDto
ConsultaPreviaRadicadoCopiarDatosRequestDto
ConsultaPreviaRadicadoCopiarDatosResponseDto
ConsultaPreviaRadicadoRelacionRequestDto
ConsultaPreviaRadicadoRelacionResponseDto
```

No usar nombres productivos basados en `Panel_Val_Radicacion`, `GridView_val_radicacion`, `REE_*`, `Button_*`, `Hidden_*`, `CheckBox_*` ni `prevent`.

## Reglas transversales

- Todo endpoint nuevo debe usar `[ApiController]` y `[Authorize]`.
- Todo controller debe retornar `ActionResult<AppResponses<T>>` salvo excepcion documentada.
- Controller no ejecuta SQL.
- Controller no accede directo a repositories.
- Service concentra reglas funcionales.
- Repository usa `DapperCrudEngine + QueryOptions` cuando exista persistencia o lectura SQL.
- SQL concatenado con valores dinamicos queda prohibido.
- No aceptar tabla, columna, alias SQL ni condicion SQL desde frontend.
- DI por extension modular, no registros sueltos en `Program.cs`.
- Errores con `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, sanitizacion, `requestId`, `Code`, `UserMessage`, `metaStatus`.
- Logs sin tokens, connection strings, SQL sensible, rutas fisicas ni contenido documental.

## Resultado esperado

Al finalizar la secuencia, React puede activar `Consulta previa` desde radicacion, consultar campos por plantilla, buscar radicados, ver detalle, ver documentos, copiar datos, anexar expediente y relacionar radicados sin depender de WebForms ni de la consulta historica equivocada.
