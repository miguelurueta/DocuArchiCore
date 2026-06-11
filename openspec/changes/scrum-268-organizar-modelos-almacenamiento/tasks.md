## 1. Discovery

- [ ] 1.1 Revisar el issue Jira SCRUM-268 y confirmar que el alcance es deuda técnica estructural, sin cambios funcionales.
- [ ] 1.2 Inventariar todos los archivos `.cs` ubicados directamente en `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/`.
- [ ] 1.3 Listar para cada archivo: clase, namespace actual, dependencias, consumidores, destino propuesto, namespace nuevo y riesgo.
- [ ] 1.4 Confirmar subcarpetas existentes a conservar: `CabinetIndexProviders`, `Enums`, `Exceptions`, `Expediente`, `ExpedienteXml`, `Inventario`, `Metadata`, `Physical`, `TemporaryUpload`.
- [ ] 1.5 Confirmar que no se moverán modelos ya ubicados en subcarpetas.

## 2. Architecture Refinement

- [ ] 2.1 Validar la matriz archivo -> carpeta destino contra el inventario real.
- [ ] 2.2 Confirmar carpetas nuevas estrictamente necesarias: `Core`, `Validation`, `Options`, `Identity`, `DiskQuota`, `Gabinete`, `IndiceElectronico`, `AnexosRespuesta`, `Workflow`, `Compensation`, `Preindex`, `Xml`, `Naming`.
- [ ] 2.3 Documentar cualquier modelo no listado y decidir clasificación o permanencia justificada.
- [ ] 2.4 Confirmar política oficial `Namespace = Ruta física`.
- [ ] 2.5 Documentar excepciones de namespace antes de mover archivos si existe reflection o lookup por nombre completo.

## 3. Reflection, Serialization And Dependency Audit

- [ ] 3.1 Buscar usos de `Assembly.GetTypes`, `Type.GetType`, `GetType`, assembly scanning, Scrutor y `Activator.CreateInstance`.
- [ ] 3.2 Buscar usos de `typeof(...).FullName`, `typeof(...).Name`, `GetProperty`, `GetProperties` y lookups por string.
- [ ] 3.3 Auditar AutoMapper: `AddAutoMapper`, `Profile`, `CreateMap`.
- [ ] 3.4 Auditar DI registration y assembly scanning.
- [ ] 3.5 Auditar serialización/deserialización con `System.Text.Json`, `Newtonsoft.Json`, atributos JSON y constructores.
- [ ] 3.6 Registrar hallazgos y mitigaciones en documentación.

## 4. Structural Move

- [ ] 4.1 Crear solo las carpetas nuevas aprobadas.
- [ ] 4.2 Mover modelos raíz a carpetas existentes cuando aplique: `Inventario`, `Metadata`, `Physical`, `Expediente`.
- [ ] 4.3 Mover modelos raíz restantes a carpetas nuevas según matriz aprobada.
- [ ] 4.4 Actualizar namespaces para reflejar ruta física.
- [ ] 4.5 Actualizar `using` afectados en `MiApp.Models`, `MiApp.Services`, `MiApp.Repository`, `DocuArchi.Api` y tests.
- [ ] 4.6 Confirmar que no se cambiaron nombres de clases, propiedades, constructores, visibilidad ni atributos JSON.

## 5. Contract Tests

- [ ] 5.1 Agregar pruebas contractuales para `StorageContext`.
- [ ] 5.2 Agregar pruebas contractuales para `StoragePlanModel`.
- [ ] 5.3 Agregar pruebas contractuales para `StorageTransactionResult`.
- [ ] 5.4 Agregar pruebas contractuales para `StorageValidationResult`.
- [ ] 5.5 Agregar pruebas contractuales para `AlmacenarDocumentoCommand` y `AlmacenarDocumentoResult`.
- [ ] 5.6 Validar serialización JSON, deserialización JSON, mismas propiedades públicas, mismos tipos públicos y preservación de atributos.

## 6. Build And Tests

- [ ] 6.1 Ejecutar `dotnet build ..\MiApp.Models\MiApp.Models.csproj --no-restore`.
- [ ] 6.2 Ejecutar `dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore`.
- [ ] 6.3 Ejecutar `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore`.
- [ ] 6.4 Ejecutar pruebas focales StorageEngine.
- [ ] 6.5 Documentar warnings preexistentes y warnings nuevos si aparecen.
- [ ] 6.6 Corregir todo error de compilación atribuible al cambio.

## 7. E2E

- [ ] 7.1 Levantar `DocuArchi.Api` localmente o confirmar ambiente IIS disponible.
- [ ] 7.2 Ejecutar `Tools/e2e-agent` con escenario existente SCRUM-250 o SCRUM-267 sin `CabinetIndexSeed`.
- [ ] 7.3 Validar login, upload init, upload chunk, status, complete, `POST /api/gestor-documental/almacenamiento` y cleanup.
- [ ] 7.4 Registrar report JSON/HTML del E2E en documentación.
- [ ] 7.5 Si cleanup queda bloqueado por política del agente, repetir con `--allow-destructive` solo para recursos creados por el agente.

## 8. Documentation

- [ ] 8.1 Crear `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/TECHDEBT-Organizacion-Modelos-AlmacenamientoDocumental.md`.
- [ ] 8.2 Crear `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/TECHDEBT-Model-Namespace-Policy.md`.
- [ ] 8.3 Crear `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/TECHDEBT-Model-Migration-Report.json`.
- [ ] 8.4 Documentar estructura anterior, estructura final y matriz completa de movimientos.
- [ ] 8.5 Documentar auditoría reflection, serialización, AutoMapper y DI.
- [ ] 8.6 Documentar comandos ejecutados, builds, pruebas, E2E, riesgos y excepciones.

## 9. OpenSpec And Governance

- [ ] 9.1 Ejecutar `openspec validate scrum-268-organizar-modelos-almacenamiento`.
- [ ] 9.2 Confirmar que no hay cambios funcionales fuera del alcance.
- [ ] 9.3 Publicar con `opsxj:orchestrate:publish` después de implementación y evidencias.
- [ ] 9.4 Cerrar con `opsxj:orchestrate:archive` después de merge.
