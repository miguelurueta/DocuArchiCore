# Observabilidad

La fase `query` registra `usuarioid`, alias, modo de vista, gabinete, alcance documental, `sourceModule` ya normalizado, disponibilidad de eliminación, cantidad de filas y total. No registra payload completo, secretos, contenido documental ni SQL.

La fase `error` expone un `requestId` para correlación y conserva el detalle técnico únicamente en los logs del servidor. El log estructurado de error no incluye secretos ni payloads documentales.
