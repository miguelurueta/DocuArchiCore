## 1. Discovery

- [x] 1.1 Confirmar alcance funcional: `hierarchical` sin regresión y `flatDocuments` simplificado.
- [x] 1.2 Confirmar contrato actual de `query/action` en Controller, DTOs y Service.
- [x] 1.3 Alinear fallback oficial de label (`TIPODOCUMENTO` -> `DOC {ID}`) con equipo frontend.

## 2. Specs

- [x] 2.1 Refinar `spec.md` con requisitos verificables por modo de vista.
- [x] 2.2 Definir explícitamente reglas de columnas para `flatDocuments`.
- [x] 2.3 Definir escenarios de fallback label y payload `ver_documento`.

## 3. Application

- [x] 3.1 Ajustar `ListaDocumentosRadicadoService` para bifurcar `BuildTable` por `ViewMode`.
- [x] 3.2 En `flatDocuments`, exponer solo columna principal documental y acciones necesarias.
- [x] 3.3 Implementar helper de label backend con fallback único `DOC {ID}`.
- [x] 3.4 Mantener `hierarchical`, claims y `AppResponses` sin romper contratos existentes.
- [x] 3.5 Verificar compilación local en repos impactados.

## 4. Test

- [x] 4.1 Agregar/actualizar pruebas unitarias de Service para `hierarchical` y `flatDocuments`.
- [x] 4.2 Validar pruebas de contrato: columnas `flatDocuments`, fallback label y payload `ver_documento`.
- [x] 4.3 Ejecutar `dotnet test` (o dejar evidencia de skip controlado si aplica).
- [x] 4.4 Ejecutar validación OpenSpec del cambio (`openspec validate scrum-209-actualiza-api-lista-documentos-radicados --strict`).
