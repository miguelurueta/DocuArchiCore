# Observabilidad

## Alcance

SCRUM-278 consolida contrato y validacion de seed. No introduce logs nuevos obligatorios porque no agrega provider real ni cambia el flujo de almacenamiento end-to-end.

## Campos Que Deben Preservarse

Cuando el flujo de Cabinet Index Providers se ejecute, la observabilidad debe poder correlacionarse con:

```text
requestId
usuarioId
sourceModule
providerName
providerVersion
hasTrdSeed
camposIndexacionCount
idTipoDocumento
nombreTipoDocumentoPresent
durationMs
errorCode
metaStatus
```

## Eventos Esperados En Tickets Posteriores

Logs Information:

```text
seed construido
TRD recibido
provider context construido
resolution point ejecutado
campos efectivos construidos
```

Logs Warning:

```text
TRD ausente pero permitido
campos frontend-owned incompletos
payload opcional ausente segun policy
conflicto frontend-owned protegido
```

Logs Error:

```text
seed invalido
version no soportada
payload invalido
provider faltante
policy faltante
```

## Sanitizacion

No registrar:

```text
tokens
passwords
connection strings
contenido documental
SQL sensible
rutas fisicas
stack trace completo hacia frontend
```

## Errores Funcionales

Codigos relevantes:

```text
CABIDX_SEED_INVALID
CABIDX_SEED_PROVIDER_REQUIRED
CABIDX_SEED_VERSION_UNSUPPORTED
CABIDX_SEED_PAYLOAD_INVALID
CABIDX_POLICY_NOT_FOUND
CABIDX_PROVIDER_NOT_FOUND
```

## Riesgos

- Si `Payload` se registra completo puede exponer datos funcionales no necesarios.
- Si no se registra `requestId`, las fallas de provider no podran correlacionarse con el request de almacenamiento.
- Si se expone `ex.Message` crudo, se puede filtrar SQL, rutas o detalles internos.
