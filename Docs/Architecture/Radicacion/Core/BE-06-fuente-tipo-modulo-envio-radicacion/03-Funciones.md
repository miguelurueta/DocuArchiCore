# Funciones

## RegistroRadicacionPolicyService.Evaluate

Ruta: `MiApp.Repository/Repositorio/Radicador/Tramite/RegistroRadicacionPolicyService.cs`

Parametros:

- `RegistrarRadicacionEntranteRequestDto request`: request canonico de radicacion. Contiene `tipoModuloRadicacion`, que queda como fallback compatible.
- `TipoDocEntrante citaEstructuraTipoDoEntrante`: tipo documental resuelto por backend. Contiene `util_tipo_modulo_envio`, fuente canonica.

Retorno:

- `RegistroRadicacionDecision`
- `EjecutaQ06Q07`: depende de `requiere_respuesta`.
- `EjecutaQ08`: depende de `util_tipo_modulo_envio` backend cuando es mayor que cero.
- `EjecutaQ09`: depende de `TipoRadicado.TipoRadicacion = PQR`.

Decision aplicada:

- Si `citaEstructuraTipoDoEntrante.util_tipo_modulo_envio > 0`, ese valor manda.
- Si backend no resuelve valor valido, usa `request.tipoModuloRadicacion`.
- Si no existe informacion, usa valor seguro `1`.

Errores y excepciones:

- La funcion no consulta base de datos.
- La funcion no ejecuta SQL.
- La funcion no lanza errores funcionales propios.
- La sanitizacion de errores sigue siendo responsabilidad del flujo service/repository existente.

Dependencias externas:

- Ninguna.

## RegistrarRadicacionEntranteRepository.RegistrarRadicacionEntranteAsync

Ruta: `MiApp.Repository/Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs`

Responsabilidad relacionada:

- Ejecuta el registro transaccional.
- Delega la decision Q08 a `RegistroRadicacionPolicyService`.
- Inserta `ra_rad_estados_modulo_radicacion` cuando `decision.EjecutaQ08` es verdadero.

SCRUM-329 no mueve logica de negocio al controller ni modifica el contrato de repositorio.
