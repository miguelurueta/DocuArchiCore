## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-268 y confirmar que el alcance es deuda técnica estructural, sin cambios funcionales.
- [x] 1.2 Inventariar todos los archivos `.cs` ubicados directamente en `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/`.
- [x] 1.3 Listar para cada archivo: clase, namespace actual, dependencias, consumidores, destino propuesto, namespace nuevo y riesgo.
- [x] 1.4 Confirmar subcarpetas existentes a conservar: `CabinetIndexProviders`, `Enums`, `Exceptions`, `Expediente`, `ExpedienteXml`, `Inventario`, `Metadata`, `Physical`, `TemporaryUpload`.
- [x] 1.5 Confirmar que no se moverán modelos ya ubicados en subcarpetas.

## 2. Architecture Refinement

- [x] 2.1 Validar la matriz archivo -> carpeta destino contra el inventario real.
- [x] 2.2 Confirmar carpetas nuevas estrictamente necesarias: `Core`, `Validation`, `Options`, `Identity`, `DiskQuota`, `Gabinete`, `IndiceElectronico`, `AnexosRespuesta`, `Workflow`, `Compensation`, `Preindex`, `Xml`, `Naming`.
- [x] 2.3 Documentar cualquier modelo no listado y decidir clasificación o permanencia justificada.
- [x] 2.4 Confirmar política oficial `Namespace = Ruta física`.
- [x] 2.5 Documentar excepciones de namespace antes de mover archivos si existe reflection o lookup por nombre completo.

## 3. Reflection, Serialization And Dependency Audit

- [x] 3.1 Buscar usos de `Assembly.GetTypes`, `Type.GetType`, `GetType`, assembly scanning, Scrutor y `Activator.CreateInstance`.
- [x] 3.2 Buscar usos de `typeof(...).FullName`, `typeof(...).Name`, `GetProperty`, `GetProperties` y lookups por string.
- [x] 3.3 Auditar AutoMapper: `AddAutoMapper`, `Profile`, `CreateMap`.
- [x] 3.4 Auditar DI registration y assembly scanning.
- [x] 3.5 Auditar serialización/deserialización con `System.Text.Json`, `Newtonsoft.Json`, atributos JSON y constructores.
- [x] 3.6 Registrar hallazgos y mitigaciones en documentación.

## 4. Structural Move

- [x] 4.1 Crear solo las carpetas nuevas aprobadas.
- [x] 4.2 Mover modelos raíz a carpetas existentes cuando aplique: `Inventario`, `Metadata`, `Physical`, `Expediente`.
- [x] 4.3 Mover modelos raíz restantes a carpetas nuevas según matriz aprobada.
- [x] 4.4 Actualizar namespaces para reflejar ruta física.
- [x] 4.5 Actualizar `using` afectados en `MiApp.Models`, `MiApp.Services`, `MiApp.Repository`, `DocuArchi.Api` y tests.
- [x] 4.6 Confirmar que no se cambiaron nombres de clases, propiedades, constructores, visibilidad ni atributos JSON.

## 5. Contract Tests

- [x] 5.1 Agregar pruebas contractuales para `StorageContext`.
- [x] 5.2 Agregar pruebas contractuales para `StoragePlanModel`.
- [x] 5.3 Agregar pruebas contractuales para `StorageTransactionResult`.
- [x] 5.4 Agregar pruebas contractuales para `StorageValidationResult`.
- [x] 5.5 Agregar pruebas contractuales para `AlmacenarDocumentoCommand` y `AlmacenarDocumentoResult`.
- [x] 5.6 Validar serialización JSON, deserialización JSON, mismas propiedades públicas, mismos tipos públicos y preservación de atributos.

## 6. Build And Tests

- [x] 6.1 Ejecutar `dotnet build ..\MiApp.Models\MiApp.Models.csproj --no-restore`.
- [x] 6.2 Ejecutar `dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore`.
- [x] 6.3 Ejecutar `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore`.
- [x] 6.4 Ejecutar pruebas focales StorageEngine.
- [x] 6.5 Documentar warnings preexistentes y warnings nuevos si aparecen.
- [x] 6.6 Corregir todo error de compilación atribuible al cambio.

## 7. E2E

- [x] 7.1 Levantar `DocuArchi.Api` localmente o confirmar ambiente IIS disponible.
- [x] 7.2 Ejecutar `Tools/e2e-agent` con escenario existente SCRUM-250 o SCRUM-267 sin `CabinetIndexSeed`.
- [x] 7.3 Validar login, upload init, upload chunk, status, complete, `POST /api/gestor-documental/almacenamiento` y cleanup.
- [x] 7.4 Registrar report JSON/HTML del E2E en documentación.
- [x] 7.5 Si cleanup queda bloqueado por política del agente, repetir con `--allow-destructive` solo para recursos creados por el agente.

## 8. Documentation

- [x] 8.1 Crear `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/TECHDEBT-Organizacion-Modelos-AlmacenamientoDocumental.md`.
- [x] 8.2 Crear `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/TECHDEBT-Model-Namespace-Policy.md`.
- [x] 8.3 Crear `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/TECHDEBT-Model-Migration-Report.json`.
- [x] 8.4 Documentar estructura anterior, estructura final y matriz completa de movimientos.
- [x] 8.5 Documentar auditoría reflection, serialización, AutoMapper y DI.
- [x] 8.6 Documentar comandos ejecutados, builds, pruebas, E2E, riesgos y excepciones.

## 9. OpenSpec And Governance

- [x] 9.1 Ejecutar `openspec validate scrum-268-organizar-modelos-almacenamiento`.
- [x] 9.2 Confirmar que no hay cambios funcionales fuera del alcance.
- [x] 9.3 Preparar publicación con PRs, evidencias y validación previa de `opsxj:orchestrate:publish`.
- [x] 9.4 Dejar identificado que `opsxj:orchestrate:archive` aplica únicamente después de merge.
