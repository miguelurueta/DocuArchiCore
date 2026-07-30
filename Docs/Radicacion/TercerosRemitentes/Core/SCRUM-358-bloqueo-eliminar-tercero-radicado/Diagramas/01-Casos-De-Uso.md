# Casos De Uso

```mermaid
flowchart TD
    U[Usuario con permiso eliminar] --> API[DELETE terceros idRegistro]
    API --> SVC[TercerosPlantillaValidacionService]
    SVC --> GUIA{Tiene guias?}
    GUIA -- Si --> B1[Bloquear eliminacion]
    GUIA -- No --> RAD{Existe Destinatario_Externo_id_Dest_Ext?}
    RAD -- Si --> B2[Bloquear por radicacion]
    RAD -- No --> REL{Existe relacion validacion-radicacion?}
    REL -- Si --> B3[Bloquear por relacion]
    REL -- No --> DEL[Eliminar registro]
```
