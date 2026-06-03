# SCRUM-249 Casos de Uso

```mermaid
flowchart LR
    Frontend[Usuario Frontend Autenticado]
    Soporte[Soporte Tecnico]
    Api[API Reemplazo PDF]

    Frontend --> CU1[Subir PDF anotado temporal]
    Frontend --> CU2[Completar upload temporal]
    Frontend --> CU3[Reemplazar una pagina PDF]
    Frontend --> CU4[Reemplazar varias paginas PDF con RutaTemporalId por pagina]
    Frontend --> CU5[Cancelar upload temporal]
    Frontend --> CU11[Enviar password transitorio si el PDF original esta protegido]

    CU1 --> Api
    CU2 --> Api
    CU3 --> Api
    CU4 --> Api
    CU5 --> Api

    Api --> CU6[Validar documento no firmado]
    Api --> CU7[Procesar paginas con iText]
    Api --> CU8[Respaldar PDF original]
    Api --> CU9[Registrar logdocuarchi]
    Api --> CU12[Conservar tamaño original y re-cifrar salida cuando aplica]

    Soporte --> CU10[Consultar RequestId y auditoria]
```
