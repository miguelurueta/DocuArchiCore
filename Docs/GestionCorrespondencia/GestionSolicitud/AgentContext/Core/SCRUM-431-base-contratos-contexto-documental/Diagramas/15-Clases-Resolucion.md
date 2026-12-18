# 15-Clases-Resolucion

Miembros propios reales (incluye privados); tipos acortados para lectura. Firmas completas y atributos en 04-Funciones.md. No se presentan miembros heredados como propios.

```mermaid
classDiagram
direction TB
class code_ContextoDocumentalRadicadoService["ContextoDocumentalRadicadoService [code]"]
class code_IContextoDocumentalRadicadoService["IContextoDocumentalRadicadoService [code]"]
class code_ContextoDocumentalServiceResult["ContextoDocumentalServiceResult [code]"]
class code_ContextoDocumentalRequest["ContextoDocumentalRequest [code]"]
code_ContextoDocumentalRadicadoService : -_resolvers IReadOnlyDictionary~ContextoDocumentalResolutionSource, IContextoDocumentalResolver~
code_ContextoDocumentalRadicadoService : +ContextoDocumentalRadicadoService(resolvers  IEnumerable~IContextoDocumentalResolver~, logger  ILogger~ContextoDocumentalRadicadoService~) void
code_ContextoDocumentalRadicadoService : -Error(status  int, code  string) ContextoDocumentalServiceResult
code_ContextoDocumentalRadicadoService : -HashRadicado(radicado  stringNullable) string
code_ContextoDocumentalRadicadoService : +ResolveAsync(request  ContextoDocumentalRequest, cancellationToken  CancellationToken) Task~ContextoDocumentalServiceResult~
code_ContextoDocumentalRadicadoService : -ValidationError(requestId  string, usuarioId  intNullable, radicadoHash  string, stopwatch  Stopwatch, code  string, source  ContextoDocumentalResolutionSourceNullable   null) ContextoDocumentalServiceResult
code_ContextoDocumentalRadicadoService ..|> code_IContextoDocumentalRadicadoService
code_IContextoDocumentalRadicadoService : +ResolveAsync(request  ContextoDocumentalRequest, cancellationToken  CancellationToken) Task~ContextoDocumentalServiceResult~
code_ContextoDocumentalServiceResult : +ContextoDocumentalServiceResult(Success  bool, HttpStatus  int, Code  string, Data  ContextoDocumentalRadicadoDtoNullable, Causa  ExceptionNullable   null) void
code_ContextoDocumentalServiceResult : +Causa ExceptionNullable
code_ContextoDocumentalServiceResult : +Code string
code_ContextoDocumentalServiceResult : +Data ContextoDocumentalRadicadoDtoNullable
code_ContextoDocumentalServiceResult : +HttpStatus int
code_ContextoDocumentalServiceResult : +Success bool
code_ContextoDocumentalRequest : +ContextoDocumentalRequest(Radicado  string, SourceModule  stringNullable, ResolutionSource  stringNullable, Tipo  stringNullable, IdRutaWorkflow  intNullable, IdTareaWorkflow  intNullable, UsuarioId  int, DefaultAlias  string, DefaultWorkflowAlias  stringNullable, RequestId  string, UsuarioLogin  stringNullable   null, UsuarioRadicadorId  intNullable   null, WorkflowAccessMode  stringNullable   null, ReferenciaOrigen  ReferenciaOrigenDocumentalNullable   null) void
code_ContextoDocumentalRequest : +DefaultAlias string
code_ContextoDocumentalRequest : +DefaultWorkflowAlias stringNullable
code_ContextoDocumentalRequest : +IdRutaWorkflow intNullable
code_ContextoDocumentalRequest : +IdTareaWorkflow intNullable
code_ContextoDocumentalRequest : +Radicado string
code_ContextoDocumentalRequest : +ReferenciaOrigen ReferenciaOrigenDocumentalNullable
code_ContextoDocumentalRequest : +RequestId string
code_ContextoDocumentalRequest : +ResolutionSource stringNullable
code_ContextoDocumentalRequest : +SourceModule stringNullable
code_ContextoDocumentalRequest : +Tipo stringNullable
code_ContextoDocumentalRequest : +UsuarioId int
code_ContextoDocumentalRequest : +UsuarioLogin stringNullable
code_ContextoDocumentalRequest : +UsuarioRadicadorId intNullable
code_ContextoDocumentalRequest : +WorkflowAccessMode stringNullable
```
