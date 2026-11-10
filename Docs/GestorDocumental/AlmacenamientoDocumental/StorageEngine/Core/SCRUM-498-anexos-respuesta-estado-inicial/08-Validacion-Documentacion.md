# Alcance de validación documental local

Se inventarían íntegramente dos archivos de Services (validador y fábrica de anexos) y cinco de Models (padre, esquema de relación, input, error y enum de fase). `documentation-local.json` declara fuentes y contexto; los catálogos y fábrica genérica se aportan como contexto semántico con DLLs Models/DTOs ya compiladas. No hay restore de aplicación ni servicios remotos en este control.

Las dependencias compiladas resuelven otros tipos/namespaces consumidos; no implican auditoría integral de esos ensamblados. El coordinador, repositorio, controlador, DTOs y frontend se contrastan manualmente con sus hashes en evidencia 03, y quedan fuera de la exhaustividad Roslyn de este contrato. No se ocultan como conceptos de negocio: el diagrama acotado representa al consumidor transaccional como participante externo a esta frontera y remite el recorrido completo a la documentación de contexto.

Los estados son decisiones conceptuales sobre valores int nullable, no nombres de enum de respuesta. La formalización no es predicado de ValidateParent. Los nodos code_ se vinculan a tipos reales, las llamadas muestran firmas exactas y las relaciones de clases se limitan a implementaciones y dependencias de constructor verificadas.

Los casos de uso incluyen actor, precondiciones, flujo, alternativas, errores, resultado y firmas reales. Las propiedades del inventario reflejan nulabilidad/atributos/DeclaredRequired; no prueban obligatoriedad de negocio. La frontera HTTP se describe y contrasta en 05-Contratos-Api.md, sin reclamar validación Roslyn integral de ese controlador ni de sus políticas globales.

Se exporta un candidato de inventario con el runner local, se revisan sus descripciones y luego se valida. La exportación no es PASS. Un PASS estructural acredita correspondencia del alcance declarado y consistencia documental, no ejecución HTTP/E2E, resolución del incidente ni aprobación arquitectónica final. DOC-01..08 se revalidará en fase 7 con hashes vigentes tras las pruebas finales.

Comando de control:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/Core/SCRUM-498-anexos-respuesta-estado-inicial/documentation-local.json
```

Resultado de fase 5: control local aprobado para 61 símbolos, cuatro casos de uso y cuatro diagramas, sin hallazgos en ese alcance. El reporte vigente, comando y hashes se conservan en [evidencia de fase 5](Evidencias/05-Validacion-Documental-Fase5.json). La aprobación arquitectónica global permanece pendiente.
