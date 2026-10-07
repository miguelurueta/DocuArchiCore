## 1. Contrato y planificación

- [x] 1.1 [S] Confirmar alcance, rutas, esquema, legacy y repos impactados. Origen: D-01, D-03, D-04, RQ-01, RQ-04, RQ-05.
- [x] 1.2 [M] Refinar y validar propuesta, diseño, requisitos y topología. Origen: D-01..D-08, RQ-01..RQ-10.

## 2. Contrato y datos

- [x] 2.1 [S] Añadir InstrumentoArchivisticoSubSerieDto con seis campos JSON. Origen: D-01, D-03, RQ-01, RQ-04.
- [x] 2.2 [M] Validar serie por instrumento/área y listar subseries por instrumento/serie con orden estable. Origen: D-02, D-03, RQ-02, RQ-04, RQ-07.
- [x] 2.3 [M] Resolver responsable de edición por identificación activa y única. Origen: D-04, RQ-05.

## 3. Servicios

- [x] 3.1 [M] Implementar ListSubSeriesAsync con validación, scope, mapeo y errores. Origen: D-01, D-02, D-03, D-06, RQ-01..RQ-04, RQ-07.
- [x] 3.2 [M] Aplicar visibilidad de instrumento a ciclos. Origen: D-05, RQ-06.
- [x] 3.3 [M] Aplicar visibilidad de instrumento a retención. Origen: D-05, RQ-06.
- [x] 3.4 [S] Exponer IdResponsable resuelto conservando null seguro. Origen: D-04, RQ-05.

## 4. API y composición

- [x] 4.1 [M] Añadir GET canónico con Swagger, status y log seguro. Origen: D-01, D-06, RQ-01..RQ-03, RQ-09.
- [x] 4.2 [S] Confirmar DI modular sin registros paralelos. Origen: D-01, RQ-07.
- [x] 4.3 [M] Añadir pruebas OpenAPI y contrato autenticado. Origen: D-06, D-08, RQ-01, RQ-03, RQ-09.

## 5. Documentación y E2E

- [x] 5.1 [M] Crear paquete técnico SCRUM-412 con contratos, funciones, pruebas, observabilidad, riesgos y diagramas. Origen: D-03..D-08, RQ-01..RQ-10.
- [x] 5.2 [S] Corregir documentación previa de series/expedientes. Origen: D-04, RQ-05, RQ-08, RQ-10.
- [x] 5.3 [M] Inventariar y crear E2E real con descubrimiento y evidencia sanitizada. Origen: D-08, RQ-02, RQ-09.

## 6. Validación y publicación

- [x] 6.1 [M] Ejecutar build y pruebas focales. Resultado: build 0 errores; 54 pruebas focales superadas.
- [x] 6.2 [M] Ejecutar revisión arquitectónica y registrar evidencia ligada al HEAD.
- [x] 6.3 [S] Publicar repos con diff real en orden multi-repo. <!-- opsxj:post-publish -->
- [x] 6.4 [S] Entregar contrato, archivos, pruebas, E2E y riesgos. <!-- opsxj:post-publish -->
