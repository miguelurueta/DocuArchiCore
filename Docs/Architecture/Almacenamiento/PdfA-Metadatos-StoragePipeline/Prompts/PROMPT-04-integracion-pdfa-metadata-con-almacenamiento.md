# PROMPT ARQUITECTONICO - Ticket BE

# SCRUMCORE-[ID] - Integracion PDF/A y metadata con almacenamiento documental

# (ENTERPRISE FINAL - StorageEngine integration + no regression + E2E)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROL ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actua como Arquitecto de Software Senior Backend .NET, especialista en:

- StorageEngine
- DocumentStorageOrchestrator
- upload temporal
- jobs asincronos
- PDF/A
- metadata embebida
- pruebas E2E
- documentacion enterprise

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTEXTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ya existen:

- politica de procesamiento documental
- jobs persistentes
- API/servicios de procesamiento documental
- worker asincrono

Ahora se debe integrar con el flujo real de almacenamiento:

```text
AlmacenarDocumentoUseCase
DocumentStorageOrchestrator
StoragePhysicalPhaseExecutor
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Despues de que `StoragePhysicalPhaseExecutor` complete correctamente, el orchestrator debe resolver politica y encolar jobs documentales.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REGLA GLOBAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

El flujo actual de almacenamiento es la fuente estable.

PROHIBIDO:

- Cambiar comportamiento de upload temporal.
- Crear jobs antes de almacenar.
- Convertir PDF/A dentro del controller.
- Bloquear el request por procesos pesados.

OBLIGATORIO:

- Crear jobs solo si almacenamiento termina OK.
- Relacionar jobs con `IdAlmacen`.
- Retornar informacion de procesos pendientes si aplica.
- Mantener respuesta backward compatible.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Casos:

1. Almacenamiento sin politica no crea jobs.
2. Almacenamiento con PDF/A crea job.
3. Almacenamiento con metadata crea job.
4. Falla fisica no crea jobs.
5. Falla transaccion no crea jobs.
6. Respuesta actual no se rompe.
7. Worker procesa jobs creados por almacenamiento.
8. E2E completo: upload -> complete -> almacenamiento -> job -> worker -> completed.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTACION OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actualizar:

- Secuencia real.
- Casos de uso.
- Estados.
- Manual de operacion.
- Matriz de regresion.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

✔ Integracion post fase fisica.
✔ Sin regresion en almacenamiento actual.
✔ Jobs relacionados con IdAlmacen.
✔ Procesamiento async opera.
✔ Pruebas E2E completas.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCION FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Integrar la creacion de jobs PDF/A/metadata al final exitoso del flujo de almacenamiento documental, preservando contratos actuales y garantizando procesamiento asincrono auditable.

