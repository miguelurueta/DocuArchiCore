# Pruebas funcionales existentes

Cobertura automatizada:

- esquema JSON exacto y ruta HTTP;
- filtros instrumento/serie/área y orden;
- código arbitrario/fallback, estados y total;
- serie fuera de alcance sin consulta de subseries;
- responsable único, ausente y ambiguo;
- ciclos y retención fuera de alcance;
- errores sanitizados y DI existente.

La ejecución histórica del cambio obtuvo build de API con 0 errores y 54 pruebas focales correctas. Esa evidencia no se reutiliza como prueba de esta revisión documental; el resultado vigente de la prueba de documentación se registra en [07-Pruebas.md](07-Pruebas.md).

