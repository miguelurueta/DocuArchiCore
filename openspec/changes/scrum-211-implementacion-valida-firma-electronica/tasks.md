## 1. Discovery and Scope Lock

- [x] 1.1 Confirmar alcance SCRUM-211: bloqueo de reemplazo por firma electronica.
- [x] 1.2 Confirmar restricciones: sin cambio de ruta, sin cambio de contrato JSON, sin cambio frontend.
- [x] 1.3 Validar componentes impactados: ReemplazoPdfService + FirmaElectronica service/repository + tests + docs.

## 2. Design and Spec Refinement

- [x] 2.1 Refinar `design.md` con punto exacto de validacion previa al reemplazo fisico.
- [x] 2.2 Completar `specs/jira-scrum-211/spec.md` con escenarios de firmado/no firmado/error consulta.
- [x] 2.3 Alinear artefactos con `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [x] 2.4 Validar OpenSpec del change y corregir hallazgos.

## 3. Backend Implementation

- [x] 3.1 Inyectar dependencia de validacion de firma en `ReemplazoPdfService`.
- [x] 3.2 Agregar validacion temprana antes de backup y antes de `File.Copy`.
- [x] 3.3 Si firmado: retornar `AppResponses` de validacion y cortar flujo.
- [x] 3.4 Garantizar que no se ejecuten backup, reemplazo fisico ni log de auditoria cuando firmado.
- [x] 3.5 Mantener flujo existente para documento no firmado.
- [x] 3.6 Ajustar DI en `DocuArchi.Api/Program.cs` solo si se requiere por nueva dependencia.

## 4. Error Handling and Observability

- [x] 4.1 Mantener manejo controlado de errores (try/catch) en servicio y capas impactadas.
- [x] 4.2 Agregar logging warning para bloqueo por firma (idDocumento, nombreGabinete, usuario, requestId).
- [x] 4.3 Agregar logging error para falla en consulta de firma.

## 5. Testing

- [x] 5.1 Actualizar `StorageDocumentReplacementServiceTests` para cubrir caso documento firmado.
- [x] 5.2 Validar que en caso firmado no se invoquen operaciones de reemplazo fisico/auditoria.
- [x] 5.3 Verificar casos existentes de no firmado sin regresion.
- [x] 5.4 Ejecutar `dotnet build` de proyectos impactados.
- [x] 5.5 Ejecutar `dotnet test` de suite impactada y registrar resultados.

## 6. Technical Documentation

- [x] 6.1 Actualizar `Docs/GestorDocumental/Documentos/ReemplazoPdf/SCRUM-202-Implementacion-Reemplazo-PDF.md`.
- [x] 6.2 Actualizar `Docs/GestorDocumental/Documentos/ReemplazoPdf/SCRUM-202-Arquitectura-Final-ReemplazoPdf.md`.
- [x] 6.3 Actualizar `Docs/GestorDocumental/Documentos/FirmaElectronica/SCRUM-208-Implementacion-Detallada.md`.
- [x] 6.4 Actualizar `Docs/GestorDocumental/Documentos/FirmaElectronica/SCRUM-208-Pruebas.md`.
- [x] 6.5 Incluir nota explicita: sin cambios de ruta y sin cambios de contrato.

## 7. Closure

- [x] 7.1 Revisar diff final para confirmar compatibilidad legacy.
- [x] 7.2 Actualizar `sync.md` con estado real por repositorio.
- [x] 7.3 Dejar change listo para PR con evidencia de build/test.
- [ ] 7.4 Preparar `openspec archive` cuando el cambio este mergeado.
