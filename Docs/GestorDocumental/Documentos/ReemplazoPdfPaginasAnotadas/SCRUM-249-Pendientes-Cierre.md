# SCRUM-249 Pendientes de Cierre

## Estado

La implementacion principal esta operativa y validada con pruebas focales y E2E reales de exito, password, concurrencia, limpieza temporal, negativos disponibles y E2E positivo de cierre. La cobertura focal final paso 41/41.

## Pendientes condicionados antes de publish

### Pruebas unitarias y seguridad/QT cerradas

Cobertura cerrada:

- validaciones de request en controller;
- validacion de `ModuloRegistro` en reemplazo completo;
- validacion de paginas duplicadas;
- validacion de `ContentType` no PDF;
- bloqueo de documento firmado;
- anti-desfase por hash y geometria;
- auditoria y reemplazo completo con ejecutor compartido;
- validaciones PDF reales en `PdfPageReplacementServiceTests`;
- limpieza de temporales y backup versionado.
- traversal con ruta temporal fuera del root;
- extension no PDF a nivel de path resuelto;
- gabinete con patron de inyeccion que no debe resolver el documento valido;
- ausencia de bypass de upload en validaciones tempranas.

### E2E negativos firmados

Ya se ejecutaron negativos reales para:

- paginas duplicadas;
- `ContentType` no PDF;
- pagina fuera de rango.

Pendiente real:

- crear fixture E2E controlado de documento firmado no productivo para validar el rechazo real sin mutar documentos productivos.

Nota: el runner generico `flow:negative` no se debe ejecutar con mutaciones hasta aislar exclusivamente `paginas-anotadas`.

## Decision

El unico pendiente condicionado conocido es crear un fixture E2E controlado de documento firmado no productivo para validar el rechazo real sin mutar documentos productivos. No bloquea la evidencia funcional ejecutada, pero debe registrarse como riesgo aceptado si se publica sin ese fixture.
