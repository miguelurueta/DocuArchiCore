# Riesgos y compatibilidad

## Compatibilidad

Endpoint y DTO aditivos. No cambia contratos de SCRUM-395 ni lógica TRD/TVD preexistente. La ruta histórica se conserva y se clasifica explícitamente en Swagger `gestor-documental`; el frontend deja de necesitar área para esta consulta.

## Riesgos

- Configuración incorrecta de áreas podría ocultar o ampliar resultados; mitigado con intersección de organigrama y E2E de no filtración.
- La cobertura de área adicional usa un permiso temporal controlado al área 44; el E2E demuestra la rama y el permiso fue retirado al finalizar. Una interrupción abrupta del proceso sigue siendo un riesgo operativo, mitigado por identificación exacta y verificación posterior del registro.
- `Microsoft.OpenApi` 2.3.0 reporta NU1903; deuda preexistente fuera del alcance funcional.
- Los fixtures 9/10 y series 25–27 son datos controlados identificables en la base local.

## Rollback

Revertir commits en orden API → Services → Repository → DTOs → Core. Para retirar fixtures locales, eliminar primero series 25–27 y después instrumentos 9 y 10, comprobando previamente sus nombres SCRUM-396 y ausencia de referencias nuevas. No ejecutar ese rollback sobre otros ambientes sin verificación.
