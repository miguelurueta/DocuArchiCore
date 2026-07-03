# Documento Tecnico Frontend

No aplica cambio frontend.

El frontend debe seguir consumiendo Document Processing como job asincronico comun:

- crear job;
- leer `jobId`;
- consultar estado;
- mostrar artefactos por descriptor autorizado.

No debe llamar endpoints Office directos ni enviar chunks a Office.
