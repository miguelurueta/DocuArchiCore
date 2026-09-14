# Estados

Convencion: `code:` identifica el metodo que conduce el flujo; `<<concepto>>` identifica estados HTTP conceptuales.

<!-- code: repo=DocuArchi.Api type=DocuArchi.Api.Controllers.Email.Despacho.ControladorCorreo member=EnviarAsync -->

```mermaid
stateDiagram-v2
  [*] --> Validando
  Validando --> Rechazada: request nulo, CRLF o claim ausente
  Validando --> Delegando: claim valido
  Delegando --> Aceptada: service.success=true
  Delegando --> ErrorServicio: service.success=false
  ErrorServicio --> [*]: respuesta sanitizada
  Aceptada --> [*]: 200 OK
  Rechazada --> [*]: 400/401
```
