# Metadata

- Issue: `SCRUM-405`
- Componente: Lista de documentos por radicado operacional
- Tipo: API backend nueva y compatible
- Estado documental: guía del componente reconciliada con ampliación SCRUM-503 al 2026-11-26; resultados históricos conservados con su fecha/alcance
- Repositorios funcionales: `DocuArchi.Api`, `MiApp.Services`, `MiApp.Repository`
- Repositorios reutilizados sin cambio: `MiApp.DTOs`, `MiApp.Models`
- Coordinación/evidencia: `DocuArchiCore`
- Excluido: `DocuArchiCore.react`
- OpenSpec: `openspec/changes/scrum-405-lista-documentos-radicado-opreraciones/`
- Documento de referencia estructural: `SCRUM-404-correccion-campo-radicado`
- Limitación vigente: DELETE destructivo y UI React no certificados

## Ampliación documentada SCRUM-503

- Documentación propia: [SCRUM-503](../SCRUM-503-listado-documental-permisos-acciones/01-Resumen.md).
- Código contrastado: API, DTOs, Models, Services y Repository; Core coordina pruebas/documentación.
- Contrato vigente: cinco resolutores, menú negociado ausente/1/2 y diagnóstico seguro. Cada módulo ejecuta/valida su operación.
- Evidencia funcional propia: [158 pruebas aisladas y 55 comprobaciones reales backend](../SCRUM-503-listado-documental-permisos-acciones/24-Resultados-E2E-Reales.md), sin navegador o ejecución de opciones.
- Inventario/diagramas/casos vigentes: carpeta propia SCRUM-503; esta carpeta conserva también el detalle base SCRUM-405/SCRUM-407 debidamente identificado.
- Copia previa: [manifiesto histórico](../SCRUM-503-listado-documental-permisos-acciones/Refinamiento-Historico/2026-11-26-antes-actualizar-documentacion-405/manifest.json).
