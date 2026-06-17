# Rastros BD Almacenamiento

```mermaid
flowchart LR
    A[Request CORRESPO interno] --> A1[CORRESPO.ID=9979]
    A1 --> A2[registro_producion_documental.ID=23054]
    A2 --> A3[ra_anexos_respuesta.id=162]
    A1 --> A4[ID_EXPEDIENTE=576]
    A1 --> A5[ENLASE=2600466700021]

    B[Request ESAL externo] --> B1[ESAL.ID=5237]
    B1 --> B2[registro_producion_documental.ID=23055]
    B1 --> B3[ID_EXPEDIENTE=557]
    B1 --> B4[ENLASE=S002189729]
    B2 --> B5[Sin ra_anexos_respuesta]

    C[Request radicado-only] --> C1[CONTABIL.ID=16183]
    C1 --> C2[registro_producion_documental.ID=23053]
    C1 --> C3[ID_EXPEDIENTE=575]
    C1 --> C4[ENLASE=2600466700019]
    C2 --> C5[Sin ra_anexos_respuesta]
```
