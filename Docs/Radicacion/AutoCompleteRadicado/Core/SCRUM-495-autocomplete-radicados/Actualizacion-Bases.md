# Actualización de bases durante la publicación

CI de [DTOs #206](https://github.com/miguelurueta/MiApp.DTOs/pull/206) reconstruyó Services de main con `SolicitudEnvioCorreoDto.Adjuntos`, mientras que la rama del ticket conservaba el DTO de una base anterior. El build falló con CS1061 antes de ejecutar pruebas.

Se incorporaron las seis ramas main actuales mediante merge, sin conflictos. Los cambios heredados pertenecen al historial ya integrado de correo; los archivos propios de autocomplete permanecen idénticos. El diff de cada PR se contrasta con su nueva base, por lo que esta actualización no introduce una segunda implementación de correo. Abstractions ya coincide con main.

Los SHA anteriores y actuales, rutas heredadas y diff propio están en [la evidencia de bases](Evidencias/actualizacion-bases-main.json); se conservan las evidencias de ejecuciones anteriores con sus fuentes originales. Se renuevan pruebas focales/regresión, DOC, entrega/Swagger y E2E antes de volver a integrar. CI remoto debe aprobar los HEAD nuevos. La actualización local no marca ninguna dependencia como fusionada remotamente.
