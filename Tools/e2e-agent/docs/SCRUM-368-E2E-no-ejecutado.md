# SCRUM-368 — Justificación de E2E no ejecutado

## Decisión

No se ejecuta una prueba E2E viva en este workspace para el contrato de
`ListaDocumentosRadicados`.

## Motivos verificables

1. El cambio actual es backend y el frontend todavía debe implementar el envío
   explícito de `SourceModule` y el manejo del evento
   `gestor_documental.eliminar_documento`.
2. La operación de verificación posterior es un `DELETE` documental real; no
   debe ejecutarse contra un gabinete o documento sin una cuenta, un gabinete y
   un identificador de prueba expresamente autorizados.
3. No existe en este cambio un escenario E2E aislado que pueda crear y limpiar
   de forma segura el documento de prueba.

## Cobertura sustitutiva ejecutada

`dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~ListaDocumentosRadicadoServiceTests|FullyQualifiedName~ListaDocumentosRadicadosContractRegressionTests"`

Resultado: 19 pruebas superadas y 0 fallidas. Cubre el contrato de metadata,
la normalización de origen, la ausencia de la acción de eliminar para origen
inválido, la compatibilidad de `DocumentId`, el rechazo de éxito ficticio y la
sanitización de errores.

## Precondiciones para una E2E posterior

- Frontend integrado enviando un valor permitido: `DOCUARCHI`, `WORKFLOW` o
  `PRODUCCION`.
- Ambiente de pruebas, credenciales y gabinete documental autorizados.
- Documento efímero identificable, con autorización explícita para borrarlo.
- Verificación de que el query devuelve `CanDelete=true` antes de invocar
  `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}` con
  `nombreGabinete` y `sourceModule`.
