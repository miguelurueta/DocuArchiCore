# SCRUM-401 — Crear expediente

> Vigencia SCRUM-424: [actualización as-built](SCRUM-424-Actualizacion-As-Built.md).

## Objetivo

Crear un expediente electrónico con autoridad calculada en backend, persistencia transaccional, retención archivística e índice XML compatible con el formato legacy verificado.

## Endpoint

`POST /api/gestion-expedientes`, autenticado mediante Bearer y expuesto por `GestionExpedientesCreateModelController.Create`.

## Alcance implementado

Se incorpora `POST /api/gestion-expedientes` para crear un expediente electrónico desde Gestión Documental. El flujo reside en Expedientes y no en Radicación. Incluye autorización, alcance efectivo, validación de referencias, retención TRD/TVD, reserva concurrente del consecutivo, generación backend de códigos, inserción del expediente, log funcional, índice XML inicial y compensación física.

Repositorios revisados e impactados:

| Repositorio | Responsabilidad |
|---|---|
| `DocuArchi.Api` | Controller HTTP y composición DI |
| `MiApp.DTOs` | Request y response públicos |
| `MiApp.Services` | Caso de uso, reglas y XML |
| `MiApp.Repository` | Resolución de referencias y unidad transaccional |
| `DocuArchiCore` | OpenSpec, pruebas y documentación |

`MiApp.Models` fue revisado, pero no se modificó: no se creó una tabla ni un modelo persistente nuevo.

## Evidencia legacy preservada

Se contrastó `FormGaAgregarExpediente.ButtonAceptar_Click`, `ClassGaExpediente.Registrar_Expediente_Conservacion`, `Retorna_tiempos_de_retencion_tablas_retencion` y `Retorna_tiempos_de_retencion_tablas_de_valoracion`. Se preservan el bloqueo del consecutivo, formato de códigos, reglas TRD/TVD, nombre físico del XML a nueve dígitos y estructura XML inicial.

## Límite de atomicidad

Expediente, contador y log comparten una transacción MySQL. El archivo XML no participa en esa transacción: se escribe antes del commit y se elimina mediante compensación si el commit falla. Una falla de XML provoca rollback DB. Esto ofrece consistencia coordinada, no una transacción distribuida ACID.

## Diferencias conscientes frente al legacy

- No se acepta código manual: `codigoUnico`, `codigoCorto`, consecutivo, alias DB y scope nunca llegan desde el cliente.
- Toda consulta usa `DapperCrudEngine`, `QueryOptions` y parámetros.
- Se añade log `CREA EXPEDIENTE`, aunque el cuerpo legacy de creación no lo registraba; es requisito explícito de SCRUM-401.
- No se implementan relaciones con nivel padre, expediente de producción, unidad contenedora física ni auto-registro porque no forman parte del contrato aprobado.

## Implementación relacionada: SCRUM-426

El detalle de diagnóstico seguro se documenta en su [carpeta propia](../SCRUM-426-expediente-corregir-control-error/01-Resumen.md).
