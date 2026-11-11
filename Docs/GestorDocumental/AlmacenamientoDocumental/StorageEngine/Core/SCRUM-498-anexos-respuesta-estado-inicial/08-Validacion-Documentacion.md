# Alcance de validación documental local

El inventario cubre dos archivos de Services, el repositorio de relación de anexos y cinco archivos de Models. Los catálogos y la fábrica genérica aportan contexto semántico con referencias compiladas. El control utiliza fuentes y ensamblados locales.

Los métodos modificados de los archivos compartidos se contrastan en Cambios Técnicos y LEG. El controlador, DTOs y frontend se revisaron como consumidores en la evidencia 03. Los diagramas conservan la frontera del recorrido de validación de anexos. [Cobertura documental de publicación](Evidencias/18-Cobertura-Documental-Publicacion.json).

Los estados son decisiones conceptuales sobre valores int nullable, no nombres de enum de respuesta. La formalización no es predicado de ValidateParent. Los nodos code_ se vinculan a tipos reales, las llamadas muestran firmas exactas y las relaciones de clases se limitan a implementaciones y dependencias de constructor verificadas.

Los casos de uso incluyen actor, precondiciones, flujo, alternativas, errores, resultado y firmas reales. Las propiedades del inventario reflejan nulabilidad/atributos/DeclaredRequired; no prueban obligatoriedad de negocio. La frontera HTTP se describe y contrasta en 05-Contratos-Api.md, sin reclamar validación Roslyn integral de ese controlador ni de sus políticas globales.

Se exporta un candidato de inventario con el runner local, se revisan sus descripciones y luego se valida. La exportación no es PASS. Un PASS estructural acredita correspondencia del alcance declarado y consistencia documental, no ejecución HTTP/E2E, resolución del incidente ni aprobación arquitectónica final. DOC-01..08 se revalidará en fase 7 con hashes vigentes tras las pruebas finales.

Comando de control:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/Core/SCRUM-498-anexos-respuesta-estado-inicial/documentation-local.json
```

La fase 5 validó 61 símbolos. El alcance para publicar incluye 16 símbolos adicionales del repositorio, cuatro casos y cuatro diagramas. Los reportes conservan comandos, hashes y el resultado de cada alcance. [Fase 5](Evidencias/05-Validacion-Documental-Fase5.json), [publicación](Evidencias/18-Cobertura-Documental-Publicacion.json).
