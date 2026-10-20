# SCRUM-427: corrección del lookup de subserie

Este documento conserva la evidencia del alcance original. El usuario amplió SCRUM-427 para corregir nombre, tema y asunto: véase [02-Nombre-Tema-Asunto.md](02-Nombre-Tema-Asunto.md). Las restricciones y resultados siguientes corresponden al fix de subserie, no a la ampliación pendiente.

## Alcance

Bug: https://contasoftcompany.atlassian.net/browse/SCRUM-427.
Coordinador: https://github.com/miguelurueta/DocuArchiCore/pull/710.

`MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteWriteRepository.cs:206` sustituye exclusivamente `NOMBRE_SUB_SERIE AS Name` por `Nombre_Subserie AS Name`.
Se conserva el alias `Name`, utilizado por `NameLookup` y `ExpedienteCreateLookup.SubSerie`, y todos los filtros.

Creación y edición consumen `ResolveLookupAsync` antes de sus respectivas transacciones. Services, API, DTO, Models, frontend, retención, autorización, concurrencia y observabilidad no se modifican. No hay migración de esquema.

Contexto previo: [creación SCRUM-401](../SCRUM-401-crear-expediente/01-Resumen.md), [edición SCRUM-402](../SCRUM-402-editar-expediente/07-Pruebas.md) y [PROMPT-17](../../../../Architecture/Expediente/PROMPT-17-BE-CORRECCION-LOOKUP-SUBSERIE-EXPEDIENTE.md).

## Evidencia local del 2026-10-20

Ambiente: Docker Desktop 28.5.1, MySQL `mysql:8.0` en contenedor descartable, base sintética `scrum427_test`, alias del fixture `da`. No se utilizaron cuentas ni datos de aplicación. El esquema mínimo y sus datos están versionados en `tests/TramiteDiasVencimiento.Tests/Database/ExpedienteSubserieLookup/`; no son scripts de despliegue.

Motor: `DapperCrudEngine` real y `ExpedienteWriteRepository` real. Únicamente la interfaz transaccional que este lookup no utiliza tiene un mock estricto con verificación de cero llamadas.

Antes del parche, el test `ExpedienteSubserieLookupMySqlTests.Lookup_ResuelveNombreFisico_ConservaFiltros_YPermiteNull` falló con `EXPEDIENTE_LOOKUP_FAILED`, en `OneAsync:422` y `ResolveLookupAsync:201`. La comprobación SQL previa también verificó el error MySQL 1054 al seleccionar el identificador anterior.

Después del parche:

| Comprobación | Resultado |
|---|---|
| Subserie válida devuelve su nombre, serie y autor | PASS |
| IdSubSerie null devuelve lookup válido y SubSerie null | PASS |
| Subserie de otra serie | PASS: null |
| Subserie de otro instrumento | PASS: null |
| Subserie inactiva | PASS: null |
| Subserie no pública | PASS: null |
| Subserie inexistente | PASS: null |
| Ausencia de llamadas al motor transaccional | PASS |

Comando ejecutado después del parche:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --configuration Release --no-restore --filter "FullyQualifiedName~ExpedienteSubserieLookupMySqlTests|FullyQualifiedName~CrearExpedienteTests|FullyQualifiedName~ExpedienteEdit|FullyQualifiedName~ExpedienteRepositoryTests|FullyQualifiedName~ExpedientesApiTests|FullyQualifiedName~InstrumentoArchivisticoRetencionTests"
```

Resultado: **38 aprobadas, 0 fallidas, 0 omitidas**, duración de tests 27 s. La ejecución compiló Repository, Services, API, Core y sus dependencias. Se observaron warnings preexistentes; no se alteraron para esta corrección.

Logs de trabajo locales: `.tmp/scrum427-before.log` y `.tmp/scrum427-after.log`. El resultado anterior es reproducible mediante el fixture versionado; los logs temporales no forman parte del artefacto publicado.

## Validaciones pendientes y límites

- Confirmar el identificador en el esquema del alias del ambiente real. El fixture reproduce el contrato documentado, no acredita el esquema de cada despliegue.
- POST real con y sin subserie: respuesta, persistencia, auditoría y XML.
- PUT real con y sin subserie, incluido cambio solo de nombre: guardado y auditoría con versión vigente.
- Rechazos HTTP sin escrituras para subseries incompatibles/inactivas/no públicas.
- Autorización explícita del ambiente y las cuentas para esas escrituras, solicitada al usuario.
- Publicación satélite, CI final y cierre Jira/OpenSpec.

El inventario `e2e:inventory -- --scope SCRUM-427 --format json` no encontró cobertura específica del ticket. Existen runners de SCRUM-401/402; deben revisarse y adaptarse para los casos de subserie después de confirmar ambiente y cuentas. La prueba MySQL del lookup no sustituye estos E2E.

## Revisión arquitectónica

La revisión estática confirma una proyección corregida en la capa de persistencia, con interfaz, mapeo, filtros y contratos intactos. No se detecta necesidad de modificar DI ni añadir Controllers, DTOs, Models o métodos de servicio. La observabilidad de PROMPT-16 queda separada.

La aprobación para publicación permanece pendiente de la evidencia funcional exigida por PROMPT-17; no se declara ausencia universal de regresiones ni se cierra el Bug.
