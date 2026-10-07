# Pruebas

Cobertura automatizada:

- esquema JSON exacto y ruta HTTP;
- filtros instrumento/serie/área y orden;
- código arbitrario/fallback, estados y total;
- serie fuera de alcance sin consulta de subseries;
- responsable único, ausente y ambiguo;
- ciclos y retención fuera de alcance;
- errores sanitizados y DI existente.

Build de API: 0 errores. Pruebas focales ejecutadas en .NET 10; los avisos NU1900 corresponden a la consulta de vulnerabilidades de NuGet sin red y no a fallas de compilación.

