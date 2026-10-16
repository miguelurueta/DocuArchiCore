# Casos de uso

`Usuario autenticado → preparar formulario → seleccionar organigrama/área → seleccionar instrumento → derivar ciclo y serie → seleccionar subserie → autocompletar textos opcionales → crear expediente`.

Backend: autoriza cada listado y vuelve a validar todo al crear. Manager usa alcance global; usuario restringido solo área principal+permitidas activas del organigrama.

```mermaid
flowchart LR
    U[Usuario autenticado] --> M[Preparar formulario]
    U --> J[Seleccionar jerarquía]
    U --> A[Autocompletar textos opcionales]
    U --> C[Crear expediente]
    M --> S[Backend resuelve scope y defaults]
    J --> S
    A --> S
    C --> V[Backend revalida jerarquía]
    V --> P[(MySQL + XML)]
```
