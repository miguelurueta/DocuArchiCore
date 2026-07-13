# Documento tecnico frontend

No se requiere cambio de frontend.

El request de eliminacion no cambia y no se agrega payload. La correccion es backend: el delete ya no falla por `NUMPAG_CARP` insuficiente cuando las demas condiciones funcionales y transaccionales permiten eliminar.

El frontend debe seguir mostrando el resultado existente de la API. Si persiste un 409, debe corresponder a otra regla de negocio o a una inconsistencia real distinta a `NUMPAG_CARP`.

