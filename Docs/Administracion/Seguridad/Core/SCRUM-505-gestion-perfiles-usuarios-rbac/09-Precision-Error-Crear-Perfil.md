# Precision del error de creacion de perfil

El conflicto de codigo existente devolvia HTTP 409 correcto, pero UserMessage y TechnicalDetail eran genericos. Se modifica solo la proyeccion contextual de RbacErrorResponseFactory, reutilizando la causa acreditada del repositorio: Codigo=RBAC_ESTADO_EN_CONFLICTO, Etapa=concurrencia y Operacion=crear_perfil, sin causa interna adicional ni commit incierto.

- HTTP 409 y message/errors[].Code=RBAC_ESTADO_EN_CONFLICTO se conservan por compatibilidad.
- errors[].UserMessage: «Ya existe un perfil con ese código. Use un código diferente para crear el perfil.»
- meta.Metadata.TechnicalCode=RBAC_PERFIL_CODIGO_EXISTENTE.
- TechnicalDetail: «La comprobación previa encontró un perfil con un código equivalente en la base de datos. No se creó otro perfil.»
- RequestId, Stage, Operation y diagnostico transaccional se conservan. No se incluye el codigo introducido, SQL, secretos ni mensajes crudos del proveedor.

No se altera el tratamiento de conflictos de idempotencia/metadatos, errores de proveedor ni resultado incierto de commit. La clasificacion se aplica despues de acreditar autoridad y encontrar el perfil; no introduce enumeracion de recursos previa a autorizacion. No se cambian DTO, tablas ni reglas de creacion. Field conserva su contrato previo.

Pruebas: 120/120 backend y 16/16 APIs HTTP TCP en la ultima ejecucion. Tres casos de contrato Production verifican precision y compatibilidad; el fixture MySQL verifica duplicado exacto/equivalente por collation sin filas/eventos nuevos. LEG: 47 miembros revisados. DOC: actualizacion de inventario/fuentes y comprobacion local requerida. ERR-01..08 aplican por cambio explicito de errores, con hashes de codigo/prueba/resultado renovados en architecture-review.json.

Fuentes: MiApp.Services/Service/Administracion/Seguridad/Rbac/RbacErrorResponseFactory.cs y pruebas de administracion en DocuArchi.Api. Traspaso normativo: [ERR](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [DOC](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md); la referencia canonica permanece en TRASPASO-REPOS.md.

Swagger conserva un pendiente separado (7.7) de declarar estados/esquema de error. Esta precision del mensaje no resuelve por si sola ese faltante documental.

## Comprobacion visible posterior a la entrega local

Host primario actualizado mediante local-delivery development: verified, compilacion Debug completa correcta. Release completo posterior correcto, con referencias ausentes tratadas como error. Sobre docuarchi se repitio el POST del codigo E2E existente: 409, UserMessage especifico, TechnicalCode=RBAC_PERFIL_CODIGO_EXISTENTE, misma semantica de Code/message y RequestId real. SQL confirma cero perfiles/eventos nuevos y tablas RBAC preexistentes sin cambios. [Respuesta real y aserciones](evidencias/error-crear-codigo-existente-real.json).

El informe local conserva el error generico anterior como antecedente y agrega R12-conflicto-preciso.html con la version corregida. La primera comparacion local del mensaje perdio una tilde por codificacion del script auxiliar; se corrigio el comparador y la repeticion completa paso. El servidor ya devolvia la cadena correcta; no se modifico de nuevo el runtime por esa incidencia del comparador.
