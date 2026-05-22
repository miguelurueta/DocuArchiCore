## 1. Discovery and Scope Lock

- [ ] 1.1 Confirmar alcance SCRUM-211: bloqueo de reemplazo por firma electronica.
- [ ] 1.2 Confirmar restricciones: sin cambio de ruta, sin cambio de contrato JSON, sin cambio frontend.
- [ ] 1.3 Validar componentes impactados: ReemplazoPdfService + FirmaElectronica service/repository + tests + docs.

## 2. Design and Spec Refinement

- [ ] 2.1 Refinar `design.md` con punto exacto de validacion previa al reemplazo fisico.
- [ ] 2.2 Completar `specs/jira-scrum-211/spec.md` con escenarios de firmado/no firmado/error consulta.
- [ ] 2.3 Alinear artefactos con `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [ ] 2.4 Validar OpenSpec del change y corregir hallazgos.

## 3. Backend Implementation

- [ ] 3.1 Inyectar dependencia de validacion de firma en `ReemplazoPdfService`.
- [ ] 3.2 Agregar validacion temprana antes de backup y antes de `File.Copy`.
- [ ] 3.3 Si firmado: retornar `AppResponses` de validacion y cortar flujo.
- [ ] 3.4 Garantizar que no se ejecuten backup, reemplazo fisico ni log de auditoria cuando firmado.
- [ ] 3.5 Mantener flujo existente para documento no firmado.
- [ ] 3.6 Ajustar DI en `DocuArchi.Api/Program.cs` solo si se requiere por nueva dependencia.

## 4. Error Handling and Observability

- [ ] 4.1 Mantener manejo controlado de errores (try/catch) en servicio y capas impactadas.
- [ ] 4.2 Agregar logging warning para bloqueo por firma (idDocumento, nombreGabinete, usuario, requestId).
- [ ] 4.3 Agregar logging error para falla en consulta de firma.

## 5. Testing

- [ ] 5.1 Actualizar `StorageDocumentReplacementServiceTests` para cubrir caso documento firmado.
- [ ] 5.2 Validar que en caso firmado no se invoquen operaciones de reemplazo fisico/auditoria.
- [ ] 5.3 Verificar casos existentes de no firmado sin regresion.
- [ ] 5.4 Ejecutar `dotnet build` de proyectos impactados.
- [ ] 5.5 Ejecutar `dotnet test` de suite impactada y registrar resultados.

## 6. Technical Documentation

- [ ] 6.1 Actualizar `Docs/GestorDocumental/Documentos/ReemplazoPdf/SCRUM-202-Implementacion-Reemplazo-PDF.md`.
- [ ] 6.2 Actualizar `Docs/GestorDocumental/Documentos/ReemplazoPdf/SCRUM-202-Arquitectura-Final-ReemplazoPdf.md`.
- [ ] 6.3 Actualizar `Docs/GestorDocumental/Documentos/FirmaElectronica/SCRUM-208-Implementacion-Detallada.md`.
- [ ] 6.4 Actualizar `Docs/GestorDocumental/Documentos/FirmaElectronica/SCRUM-208-Pruebas.md`.
- [ ] 6.5 Incluir nota explicita: sin cambios de ruta y sin cambios de contrato.

## 7. Closure

- [ ] 7.1 Revisar diff final para confirmar compatibilidad legacy.
- [ ] 7.2 Actualizar `sync.md` con estado real por repositorio.
- [ ] 7.3 Dejar change listo para PR con evidencia de build/test.
- [ ] 7.4 Preparar `openspec archive` cuando el cambio este mergeado.
