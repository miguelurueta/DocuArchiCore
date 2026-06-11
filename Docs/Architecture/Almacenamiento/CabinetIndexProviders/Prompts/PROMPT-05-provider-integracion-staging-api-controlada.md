# PROMPT ARQUITECTONICO - Ticket BE

# SCRUMCORE-[ID] - Provider de integracion para indices de gabinete

# (ENTERPRISE FINAL - Staging First + External API Controlled Fallback)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROL ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actua como Arquitecto de Software Senior Backend .NET, especialista en:

- integraciones backend
- resiliencia
- staging/inbox
- APIs externas
- timeouts
- circuit breaker
- auditoria
- StorageEngine
- gabinetes dinamicos
- pruebas de integracion

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTEXTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

PRECONDICION OBLIGATORIA:

```text
Antes de implementar este prompt debe estar implementado:

Docs/Architecture/Almacenamiento/Tiket/PROMPT-26.md

El provider de integracion debe recibir:

CabinetIndexProviderExecutionContext
  = CommonContext + SpecializedPayload

externalReference y parametros especializados deben venir por SpecializedPayload
si no existen en el contrato comun.

PROHIBIDO agregar parametros de integracion al contrato raiz.
PROHIBIDO redefinir CabinetIndexSeed.
PROHIBIDO aplicar regla global de "staging/API gana".
Los conflictos se resuelven por FieldOwnershipPolicy.
```

La fuente de indices puede venir de sistemas externos. La decision arquitectonica es:

```text
Preferir staging local.
Permitir API externa solo como excepcion controlada por politica.
Nunca llamar API externa dentro del begin transaction.
```

La responsabilidad de consultar staging/API pertenece al provider de integracion, no al orchestrator.

Decision de contrato:

```text
IntegrationCabinetIndexProvider
  -> StorageCabinetIndexResolution
  -> mapper de integracion
  -> CampoIndexacionDto
  -> StorageContext.EffectiveCamposIndexacion
```

El provider de integracion no crea un camino especial de persistencia. Debe converger al mismo contrato efectivo usado por los indices enviados desde frontend.

Requisito adicional:

```text
El provider de integracion puede recibir RequestIndexSeed desde frontend.
El seed puede aportar externalReference, Trd parcial o campos de indexacion propuestos.
La fuente ganadora entre seed y staging/API se decide por FieldOwnershipPolicy por campo.
Si staging/API no retorna un campo y la politica permite seed, puede conservarse el valor del frontend.
Los conflictos criticos deben fallar o resolverse segun politica explicita.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar `IntegrationCabinetIndexProvider` con soporte para:

- fuente `staging`
- fuente `externalApi`
- timeout configurable
- auditoria de fuente usada
- merge con request seed cuando la politica lo permita
- trazabilidad de origen por campo
- salida estandar
- errores controlados

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## UBICACION DE CAMBIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Services:

- `MiApp.Services\Service\GestorDocumental\AlmacenamientoDocumental\CabinetIndexing\Providers\IntegrationCabinetIndexProvider.cs`

Repository:

- `MiApp.Repository\Repositorio\GestorDocumental\AlmacenamientoDocumental\CabinetIndexing\IntegrationIndexStagingRepository.cs`

Models:

- `MiApp.Models\Models\GestorDocumental\AlmacenamientoDocumental\CabinetIndexing\Integration\`

Tests:

- `tests\TramiteDiasVencimiento.Tests\`

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PARAMETROS DEL PROVIDER

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ejemplo:

```json
{
  "source": "staging",
  "integrationCode": "SGI",
  "externalReferenceField": "ExternalReference",
  "allowExternalApiFallback": false,
  "timeoutMs": 1000,
  "required": true,
  "cacheTtlSeconds": 300
}
```

Para API externa:

```json
{
  "source": "externalApi",
  "endpointKey": "IntegrationX.IndexData",
  "timeoutMs": 1000,
  "required": true
}
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REGLAS CRITICAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

PROHIBIDO:

- Llamar API externa sin politica.
- Llamar API externa sin timeout.
- Ejecutar dentro del `begin transaction`.
- Insertar en gabinete desde provider.
- Exponer secretos o URLs sensibles en errores al usuario.
- Reintentos largos dentro del request.

OBLIGATORIO:

- Staging como fuente recomendada.
- Timeout controlado.
- Error tecnico auditable.
- Fuente usada en la resolucion.
- Salida estandar.
- Salida convertible a `CampoIndexacionDto`.
- Convergencia posterior en `StorageContext.EffectiveCamposIndexacion`.
- Paso posterior por `StorageDocumentMetadataAnalyzer`.
- Tests con staging y API fake.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Casos:

1. Staging encuentra payload y construye indices.
2. Staging no encuentra payload obligatorio y falla.
3. Staging opcional no encuentra payload y retorna warning si aplica.
4. API externa habilitada responde OK.
5. API externa timeout falla con error controlado.
6. API externa no habilitada no se llama.
7. Payload externo no puede definir columnas fisicas arbitrarias.
8. Provider no abre transacciones.
9. Resolution se puede mapear a `CampoIndexacionDto`.
10. Flujo posterior usa `EffectiveCamposIndexacion`.
11. `StorageDocumentMetadataAnalyzer` se ejecuta despues de normalizar indices.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTACION OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actualizar:

- `Architecture/02-Arquitectura.md`
- `Architecture/05-Diagramas-Secuencia.md`
- `Architecture/06-Diagramas-Estado.md`
- Manual de operacion de integraciones.
- Changelog del ticket.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

✔ Provider de integracion creado.
✔ Staging soportado.
✔ API externa controlada soportada.
✔ Timeout obligatorio.
✔ Sin llamadas dentro de transaccion.
✔ Errores auditables.
✔ Salida compatible con `CampoIndexacionDto`.
✔ Sin ruta paralela de persistencia.
✔ Tests en verde.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCION FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar provider de integracion para indices de gabinete priorizando staging local y permitiendo API externa solo bajo politica explicita, con timeout, auditoria y salida estandar.
