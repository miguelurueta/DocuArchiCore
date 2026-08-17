## 1. Refinamiento y frontera

- [x] 1.1 Confirmar que SCRUM-374 implementa Prompt 00 como política de lectura, no comandos Workflow. Origen: D-01, RQ-01.
- [x] 1.2 Confirmar repos satélite, ramas y rutas canónicas. Origen: D-02, RQ-06.
- [x] 1.3 Confirmar que no se crea tabla ni migración. Origen: D-03, RQ-02.
- [x] 1.4 Registrar dependencia de Prompts 01–03 y gate de activación. Origen: D-04, D-06, RQ-03, RQ-05.

## 2. Contratos y política

- [x] 2.1 Crear DTOs HTTP de política, acción, workflow y siguiente acción. Área: `MiApp.DTOs/DTOs/Radicacion/Terminar/`. Origen: D-03, RQ-04.
- [x] 2.2 Crear modelos internos y puerto tipado Workflow. Área: `MiApp.Models/Models/Radicacion/Terminar/`. Origen: D-02, D-04, RQ-02, RQ-03.
- [x] 2.3 Implementar consulta DA parametrizada de una fila, sin escritura. Área: `MiApp.Repository/Repositorio/Radicacion/Terminar/`. Origen: D-02, D-03, RQ-02.
- [x] 2.4 Implementar adaptador Workflow sin capacidad y seguro por defecto. Área: `MiApp.Services/Service/Radicacion/Terminar/`. Origen: D-04, RQ-03, RQ-05.
- [x] 2.5 Implementar servicio: pertenencia, estado seleccionable, coherencia y matriz cerrada de modos. Origen: D-01, D-03, D-05, RQ-01, RQ-02, RQ-04.
- [x] 2.6 Implementar catálogo/factory de errores sanitizados. Origen: D-05, RQ-01, RQ-04.

## 3. HTTP y composición

- [x] 3.1 Crear controller autenticado y contrato OpenAPI sin SQL ni reglas de negocio. Área: `DocuArchi.Api/Controllers/Radicacion/Terminar/`. Origen: D-01, D-05, RQ-01, RQ-04.
- [x] 3.2 Registrar DI modular y llamada de alto nivel en `Program.cs`. Origen: D-02, D-04, RQ-06.
- [x] 3.3 Agregar `RADICACION_TERMINATION_POLICY=false` y verificar su respuesta temprana. Origen: D-06, RQ-05.

## 4. Pruebas y documentación

- [x] 4.1 Crear pruebas focales de controller, servicio y repositorio: modos, acceso, conflicto, flag, parámetros y ausencia de efectos. Origen: D-03, D-05, D-06, RQ-01, RQ-02, RQ-04, RQ-05.
- [x] 4.2 Documentar contrato, Frontend, riesgos, observabilidad y diagramas en `Docs/Radicacion/Terminar/Core/SCRUM-374-politica-terminacion-radicado/`. Origen: D-02, D-04, D-06, RQ-06.
- [x] 4.3 Ejecutar `dotnet build`, 10 pruebas focales, OpenSpec estricto y revisión de documentación. Origen: RQ-06.

## 5. Publicación

- [x] 5.1 Ejecutar revisión arquitectónica y registrar `architecture-review.json` ligado al HEAD. Origen: D-02, D-05, RQ-06.
- [x] 5.2 Publicar sólo repos con diff funcional y actualizar el PR coordinador. Origen: D-06, RQ-06.
