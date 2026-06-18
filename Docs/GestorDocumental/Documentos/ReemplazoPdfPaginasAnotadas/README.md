# SCRUM-249 Reemplazo de Paginas PDF Anotadas

Documento principal:

- [SCRUM-249-Documentacion-Tecnica.md](SCRUM-249-Documentacion-Tecnica.md)
- [SCRUM-249-Integracion-Frontend-Reemplazo-Paginas-PDF-Anotadas.md](SCRUM-249-Integracion-Frontend-Reemplazo-Paginas-PDF-Anotadas.md)
- [SCRUM-249-Requerimientos-Tecnicos.md](SCRUM-249-Requerimientos-Tecnicos.md)
- [SCRUM-285 preservar rotacion y cajas en reemplazo PDF](../Core/SCRUM-285-preservar-rotacion-reemplazo-pdf/01-Resumen.md)

Documentos de soporte:

- [SCRUM-249-Arquitectura.md](SCRUM-249-Arquitectura.md)
- [SCRUM-249-Contrato-API.md](SCRUM-249-Contrato-API.md)
- [SCRUM-249-Implementacion-Detallada.md](SCRUM-249-Implementacion-Detallada.md)
- [SCRUM-249-Procesamiento-PDF.md](SCRUM-249-Procesamiento-PDF.md)
- [SCRUM-249-Auditoria-LogDocuArchi.md](SCRUM-249-Auditoria-LogDocuArchi.md)
- [SCRUM-249-Evidencia-E2E.md](SCRUM-249-Evidencia-E2E.md)
- [SCRUM-249-Pruebas.md](SCRUM-249-Pruebas.md)
- [SCRUM-249-Observabilidad.md](SCRUM-249-Observabilidad.md)
- [SCRUM-249-Seguridad.md](SCRUM-249-Seguridad.md)
- [SCRUM-249-Runbook.md](SCRUM-249-Runbook.md)
- [SCRUM-249-Metadata.md](SCRUM-249-Metadata.md)

Actualizacion SCRUM-285:

- El reemplazo fisico de paginas anotadas preserva `/Rotate`, `MediaBox`, `CropBox`, `TrimBox`, `BleedBox`, `ArtBox` y `GetPageSizeWithRotation()` de la pagina original.
- No cambia el contrato del endpoint `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`.
- No cambia el flujo de upload temporal del frontend.

Diagramas:

- [diagramas/SCRUM-249-Diagrama-Secuencia.md](diagramas/SCRUM-249-Diagrama-Secuencia.md)
- [diagramas/SCRUM-249-Diagrama-Clases.md](diagramas/SCRUM-249-Diagrama-Clases.md)
- [diagramas/SCRUM-249-Diagrama-Estados.md](diagramas/SCRUM-249-Diagrama-Estados.md)
- [diagramas/SCRUM-249-Casos-Uso.md](diagramas/SCRUM-249-Casos-Uso.md)
