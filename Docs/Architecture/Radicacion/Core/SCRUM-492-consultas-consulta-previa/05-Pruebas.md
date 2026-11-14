# Verificación de SCRUM-492

- [Baseline real](01-Baseline-Real.md): preserva defectos previos; no es aceptación.
- [Selecciones antes de corregir](03-Verificacion-Selects-Reales.md): 9 solicitudes, 17 comprobaciones, 9 fallos conservados.
- [API real corregida](Evidencias/aceptacion-selects-reales.json): 23 solicitudes y 33 comprobaciones aprobadas con API completa Production, login/JWT real y MySQL local. Las 12 opciones, filtros ID/texto, limpieza, combinación, orden, filas y COUNT coinciden con SQL independiente. El alcance de integridad comprobado se declara en la evidencia; no afirma igualdad de toda la base concurrente.
- [Regresión controlada](Evidencias/regresion-selects-controlada.json): 161 aprobadas, cero fallidas/omitidas; incluye la matriz ampliada de 32 errores HTTP Production para estructura/query/detalle/autocomplete. [Matriz HTTP](Evidencias/http-production-selects-controlado.json) con timeout, DbException, causa desconocida/no disponible y fallo secundario de logging. Motor/metadata/claims controlados; no es E2E de negocio.
- [React](Evidencias/react-selects-intentos.json): implementación experimental revertida por instrucción del usuario. La ejecución 15/15 se conserva como historial, sin aceptación actual. FE-06 debe implementarse y probarse por separado.
- [Legibilidad](Evidencias/revision-legibilidad.json): 67 miembros revisados con SHA256, 19 excepciones públicas justificadas. La validación estructural LEG no reemplaza aceptación.

Comandos locales ejecutados: `py .tmp/scrum492-compilar.py tests`, `py .tmp/scrum492-probar.py`, `py .tmp/scrum492-revisar-leg.py --verify`. Runner real versionado: `node Tools/e2e-agent/run-scrum492-selects-real.cjs --live --current-test-db`.

No hay Docker ni cambios de CI para validación documental. DOC valida estructura/firmas/diagramas; no demuestra fidelidad completa del comportamiento. Los escenarios reales generales de tabla compartida y plantilla histórica inactiva siguen sin datos existentes; no se modifican configuraciones/históricos para producir un PASS. La publicación requiere renovar unidad/recibo/snapshots y completar revisión global.

Las 51 pruebas/TypeScript y la E2E del experimento frontend son históricas; no son validación del estado restaurado. La regresión adicional de SCRUM-491 conserva su evidencia independiente.
