# Casos De Uso

```mermaid
flowchart LR
    Admin[Operador tecnico] --> Config[Actualiza Radicacion:CamposFijos]
    Config --> Api[DocuArchi.Api]
    Front[Frontend radicacion] --> Form[Solicita estructura de formulario]
    Form --> Policy[Politica campos fijos]
    Policy --> Meta[max_leng_campo]
    Front --> Registro[Envia radicacion]
    Registro --> Validacion[ValidaDimensionCamposService]
    Validacion --> Policy
    Validacion --> Resultado[Resultado validacion]
```
