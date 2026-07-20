# Modelo De Requerimientos

## Objetivo

Permitir que los consumidores de radicacion consulten la cabecera de la plantilla default activa desde backend, sin depender del menu y sin inferir ids en frontend.

## Actores

| Actor | Responsabilidad |
|---|---|
| Frontend Radicacion | Consultar el id default y enviarlo a validacion dinamica. |
| Usuario autenticado | Aporta token JWT con claim `defaulalias`. |
| Backend Radicacion | Expone API, valida claim y delega la resolucion. |
| Repository Plantilla | Consulta `system_plantilla_radicado`. |

## Precondiciones

| Precondicion | Detalle |
|---|---|
| Autenticacion | Token JWT valido. |
| Claim | `defaulalias` presente. |
| Datos | Existe plantilla con `util_default_radicado = 1`. |
| DI | `IPlantillaRadicacionDefaultService` registrado. |

## Postcondiciones

| Caso | Resultado |
|---|---|
| Exito | Frontend recibe `idPlantillaRadicado`, `nombrePlantilla`, `tipoPlantilla`. |
| Sin default | Frontend recibe error funcional controlado. |
| Error tecnico | Frontend recibe error sanitizado sin detalles sensibles. |

## Reglas

| Regla | Detalle |
|---|---|
| RG-01 | No modificar `GET /api/PlantillaRadicado/listaPlantilla`. |
| RG-02 | No consultar dashboard/menu para obtener id de plantilla. |
| RG-03 | No exponer `SystemPlantillaRadicado` completo. |
| RG-04 | No agregar SQL si ya existe repository funcional. |
| RG-05 | Mantener `AppResponses<T>`. |

## Flujo

1. Frontend solicita `GET /api/PlantillaRadicado/plantilla-default`.
2. Controller valida `defaulalias`.
3. Service consulta repository existente.
4. Service mapea DTO publico.
5. Frontend usa el id en `POST /validacion-dinamica/asignar-campos`.

## Requerimientos

| ID | Requerimiento | Criterio verificable |
|---|---|---|
| RQ-01 | Consultar plantilla default de radicacion por alias de usuario. | El endpoint usa claim `defaulalias`. |
| RQ-02 | No depender del menu. | No lee ni modifica endpoints de dashboard. |
| RQ-03 | No alterar `listaPlantilla`. | El endpoint existente conserva ruta y contrato. |
| RQ-04 | Exponer solo datos necesarios. | Respuesta retorna id, nombre y tipo. |
| RQ-05 | Reutilizar repository existente. | No agrega SQL nuevo para plantilla default. |
| RQ-06 | Mantener `AppResponses<T>`. | Success y errores usan wrapper actual. |
| RQ-07 | Cubrir con E2E real. | Prueba live usa JWT, API y DB reales. |

## Fuentes de verdad

| Dato | Fuente |
|---|---|
| Plantilla default | `system_plantilla_radicado.util_default_radicado = 1` |
| Alias DB | Claim `defaulalias` |
| Id plantilla | `SystemPlantillaRadicado.id_Plantilla` |
| Nombre | `SystemPlantillaRadicado.Nombre_Plantilla_Radicado` |
| Tipo | `SystemPlantillaRadicado.Tipo_Plantilla` |

## Criterios

| Criterio | Validacion |
|---|---|
| Endpoint nuevo responde 200 | Unitarias controller y E2E live. |
| Id mayor que cero | E2E live `idPlantillaRadicacion=67`. |
| No regresion de validacion dinamica | E2E usa el id devuelto para `idScript=794`. |
| DI correcto | Test `AddRadicacionCore_RegistraPlantillaRadicacionDefaultService`. |

## Fuera De Alcance

| Item | Razon |
|---|---|
| Cambiar menu dashboard | El requerimiento evita esa dependencia. |
| Cambiar `listaPlantilla` | Contrato existente debe conservarse. |
| Crear nueva consulta SQL | Ya existe repository. |
| Cambios en frontend | Este SCRUM implementa backend y documenta consumo. |
