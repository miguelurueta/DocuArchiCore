# SCRUMCORE-EMAIL-02 - Contratos API

## Estado

SCRUM-241 no agrega ni modifica contratos HTTP.

## Endpoint

No aplica.

## Verbo HTTP

No aplica.

## Ruta

No aplica.

## Autorizacion

No aplica porque no se creo controller ni endpoint.

## Request Body

No aplica.

## Response Body

No aplica. El repository retorna `AppResponses<T>` internamente hacia capas superiores.

## Errores

Los errores controlados del repository se documentan en `02-Cambios-Tecnicos.md`. No se expone contrato HTTP nuevo.

## RequestId

El repository y el servicio usan `AppResponses<T>` con `AppMeta.RequestId`. Existe `IServicioCorreo.RegistrarEnvioAsync` como contrato interno con `SolicitudEnvioCorreoDto` y `RespuestaEnvioCorreoDto`; la exposicion HTTP queda fuera de alcance hasta que exista controller.
