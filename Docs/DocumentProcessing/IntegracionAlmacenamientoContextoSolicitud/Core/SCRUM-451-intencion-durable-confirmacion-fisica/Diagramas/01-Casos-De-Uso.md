# Casos de uso

```mermaid
flowchart LR
    Usuario[Usuario autorizado] --> Guardar[Guardar documento]
    Guardar --> Politica[Resolver politica de base y gabinete]
    Politica --> Admision[Registrar intencion con documento]
    Guardar --> Fisico[Guardar conjunto fisico]
    Fisico --> Confirmar[Verificar y confirmar manifiesto]
    Host[Hosted OCR existente] --> Recuperar[Reconciliar pagina pendiente]
    Recuperar --> Confirmar
    Lectura[Lectura OCR existente] --> Vigencia[Verificar job y version vigente]
```

El despacho/extracción compartida nueva corresponde a la fase siguiente. El gráfico no declara E2E verificado.
