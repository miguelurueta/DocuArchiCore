# Casos de uso implementados

## CU-397-01 — Listar ciclos de un instrumento

Actor: usuario autenticado. Precondiciones: JWT válido, alias empresarial resoluble e `idInstrumento > 0`.

Flujo principal: el controller obtiene alias, usuario y `requestId`; el servicio valida el ID; el repositorio localiza instrumento y tipo dentro del alias; luego filtra `ra_de_tipos_ciclos_archivo.estado_ciclo_archivo` por ese tipo; el servicio proyecta cinco campos y responde `200`.

Alternativas: cero filas produce `200` y `data: []`; ID inválido produce `400`; instrumento inexistente produce `404`; ausencia de autenticación produce `401`; una excepción de infraestructura produce `500` sanitizado.

Trazabilidad: endpoint `InstrumentosArchivisticosController.ListCycles`; servicio `InstrumentoArchivisticoCicloService.ListCyclesAsync`; repositorio `GetInstrumentAsync` y `ListCyclesAsync`.

## CU-397-02 — Resolver tipo sin confiar en el cliente

Actor: backend. El tipo y el alias no forman parte de la entrada HTTP. El repositorio obtiene `id_tipo_instrumento` desde el instrumento dentro de la conexión empresarial indicada por el contexto autenticado. TRD se representa como `1/TRD`, TVD como `2/TVD`; otros tipos se representan como `DESCONOCIDO` y pueden producir colección vacía.

No hay bifurcación manager/restringido ni filtro de área: el código implementado no define políticas de ciclos dependientes de rol u organigrama.
