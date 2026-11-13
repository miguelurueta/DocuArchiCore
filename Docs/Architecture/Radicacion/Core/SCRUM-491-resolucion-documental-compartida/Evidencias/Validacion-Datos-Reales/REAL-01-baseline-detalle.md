# REAL-01: línea base E2E del endpoint actual

Resultado ejecutado: **5 solicitudes HTTP y 20 comprobaciones aprobadas**, con API completa en Production, login real, JWT validado y MySQL local existente. No usa TestServer, mocks ni tablas de fixture.

| Caso | HTTP observado |
|---|---|
| GET `/api/radicacion/consulta-previa/2600466700158/detalle?idPlantilla=67&tipo=entrante` | 200; documento 1050, plantilla 67, identidad coincidente con SQL y 17 campos visibles |
| La misma ruta con idPlantilla=0 | 400 |
| La misma ruta con tipo=interno | 400 |
| La misma ruta sin token | 401 |
| Consecutivo inexistente bajo la misma plantilla | 404 |

Se comprobaron identidad contra SQL independiente, contrato PascalCase de los campos, visibilidad y correlación entre data y meta. Los hashes de documento, referencia general y consecutivos son idénticos antes/después. El login puede producir su auditoría propia; no se ejecutaron escrituras documentales. La instancia temporal se cerró al finalizar.

[Resultado sanitizado y comprobaciones](REAL-01-baseline-detalle.json). [Fuente ejecutada](Fuentes-Ejecutadas/scrum491-baseline-real.cjs). El launcher requiere las dependencias y configuración privada del repositorio y un checkpoint development vigente; no incorpora credenciales. Comparte el arranque de API completa y el exportador SQL de `Tools/e2e-agent/run-scrum485-real.cjs`, invocados sin ejecutar su flujo de escrituras.

**Límite de aceptación:** acredita el endpoint existente antes de adoptar la capacidad nueva. Ningún consumidor invoca todavía el resolvedor de SCRUM-491, por lo que no acredita su aceptación E2E. La integración mínima del GET de detalle fue propuesta al usuario y permanece pendiente de su autorización; no se modificó código productivo para esta línea base.

Decisión posterior: el usuario solicita cerrar SCRUM-491 sin adelantar la adopción de SCRUM-492 ni exigir E2E HTTP del resolvedor. [Registro](../decision-cierre-sin-e2e.json). La línea base conserva su alcance; no se transforma en aceptación del resolvedor nuevo.
