# Modelo de requerimientos

## Objetivo

Conservar una decisión de merge basada en evidencia remota inmutable.

## Actores

Mantenedor de OPSXJ, GitHub Actions y administrador que configura la protección de rama.

## Precondiciones

Existe una PR de `DocuArchiCore`, un `build-manifest.json` activo y acceso de lectura a los repositorios declarados.

## Postcondiciones

El gate publica éxito únicamente cuando el plan y la atestación schema 2 son compatibles; de lo contrario expone un código de bloqueo.

## Reglas

Los cambios funcionales requieren una unidad nueva. Sólo la evidencia incluida en la allowlist puede reutilizar una atestación remota.

## Flujo

El detector resuelve el plan, la validación pesada se ejecuta si procede y el gate compara unidad, SHA, digest, perfiles, heads y checks requeridos.

## Criterios

El merge requiere `Immutable validation gate` exitoso y los checks requeridos por la PR.

## Fuera De Alcance

No hay Controller, API, DTO, modelo, Service, Repository, DI, persistencia ni flujo de usuario.
