# 01-Casos-De-Uso

Alcance: coordinación interna de SCRUM-433. Los colaboradores compartidos externos conservan su clase/método real y se enlazan con documentación previa; no se afirma expandir cada instrucción de esos módulos. Decisiones completas y errores en Flujo-Tecnico-Operacion.txt.

```mermaid
flowchart TB
external_Invocador["Invocador interno autorizado [external]"]
code_SolicitudDocumentalContextIndexingService["SolicitudDocumentalContextIndexingService [code]"]
code_DisponibilidadPersistidaProcesamientoService["DisponibilidadPersistidaProcesamientoService [code]"]
code_PreparacionDocumentoProcesamientoRepository["PreparacionDocumentoProcesamientoRepository [code]"]
code_Persistencia["SolicitudDocumentalContextIndexRepository [code]"]
external_Invocador -->|UC-01 UC-02 UC-03| code_SolicitudDocumentalContextIndexingService
code_SolicitudDocumentalContextIndexingService -->|UC-04| code_DisponibilidadPersistidaProcesamientoService
code_SolicitudDocumentalContextIndexingService -->|UC-04 demanda acotada| code_PreparacionDocumentoProcesamientoRepository
code_SolicitudDocumentalContextIndexingService -->|UC-05 UC-06| code_Persistencia
```
