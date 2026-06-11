# Requerimientos - Construccion de indices de gabinete

## 1. Contexto

El almacenamiento documental inserta registros en gabinetes. Los gabinetes son tablas dinamicas con indices dinamicos. La fuente de los indices puede variar segun el escenario de negocio:

- Request API.
- Radicacion.
- Workflow.
- Integracion externa.
- Datos previamente aterrizados en staging.
- Procesos futuros como OCR, IA o lectura de codigos.

La arquitectura debe soportar crecimiento de fuentes sin modificar el flujo principal de almacenamiento.

## 2. Decision aprobada

```text
La construccion de indices se realiza mediante providers extensibles.
El sistema puede tener muchos providers registrados.
Para cada operacion de almacenamiento se selecciona exactamente un provider.
El provider seleccionado construye todos los indices requeridos para el gabinete.
La salida se valida contra el descriptor del gabinete.
La persistencia se hace dentro de la transaccion documental existente.
```

Decision complementaria:

```text
Existen dos fuentes validas de indices:

1. Frontend/request actual mediante Command.CamposIndexacion.
2. Provider seleccionado mediante StorageCabinetIndexResolution.

Ambas fuentes deben normalizarse al mismo contrato interno:

StorageContext.EffectiveCamposIndexacion
  -> IReadOnlyList<CampoIndexacionDto>
```

La fuente puede cambiar, pero el resto del StorageEngine no debe tener dos caminos tecnicos. Despues de normalizar los indices efectivos, el flujo debe ejecutar la misma validacion de gabinete, el mismo `StorageDocumentMetadataAnalyzer`, la misma insercion dinamica, el mismo XML, el mismo inventario y la misma trazabilidad.

Decision adicional:

```text
El frontend puede enviar todos los campos de indexacion como insumo inicial.
Cuando la fuente final sea provider, esos campos se consideran valores semilla del request.
El provider seleccionado puede usarlos para resolver, completar o normalizar indices.
Si el provider retorna valor para un campo que gobierna, ese valor prevalece sobre el valor enviado por frontend.
La salida consolidada se valida y se normaliza en StorageContext.EffectiveCamposIndexacion.
```

Ejemplo TRD:

```json
{
  "Trd": {
    "IdArea": 0,
    "IdSerie": 0,
    "IdSubSerie": 0,
    "IdTipoDocumento": 15,
    "NombreArea": "",
    "NombreSerie": "",
    "NombreSubSerie": "",
    "NombreTipoDocumento": "Contrato"
  }
}
```

El provider puede completar area, serie y subserie, y puede normalizar campos que gobierna. Si el provider resuelve un identificador critico distinto al enviado por frontend, la politica de conflicto debe decidir si falla o si permite sobrescritura. Para identificadores criticos se recomienda `Fail`.

Excepcion por ownership:

```text
Un modulo puede declarar campos FrontendOwned.
En RADICACION, IdTipoDocumento y NombreTipoDocumento son FrontendOwned.
```

## 3. Requerimientos funcionales

| ID | Requerimiento | Descripcion |
| --- | --- | --- |
| RF-001 | Seleccion unica | Para cada almacenamiento debe seleccionarse exactamente un provider. |
| RF-002 | Providers extensibles | Debe ser posible agregar providers futuros sin cambiar controller, use case ni transaction coordinator. |
| RF-003 | Parametros por provider | Cada provider puede tener parametros propios. |
| RF-004 | Salida estandar | Todos los providers deben retornar una estructura comun de indices resueltos. |
| RF-005 | Validacion de descriptor | La salida debe validarse contra el descriptor del gabinete. |
| RF-006 | Construccion pre-transaccion | La construccion debe ocurrir antes del `begin transaction`. |
| RF-007 | Persistencia transaccional | La insercion en gabinete debe ocurrir dentro de `StorageTransactionCoordinator`. |
| RF-008 | Integracion externa controlada | Si un provider consulta API externa, debe tener timeout, auditoria y politica explicita. |
| RF-009 | Staging recomendado | Para integraciones, se recomienda consumir datos locales previamente aterrizados. |
| RF-010 | Error por ambiguedad | Si mas de un provider aplica, el almacenamiento debe fallar con error claro. |
| RF-011 | Contrato unico de indices | Los indices del frontend y los indices del provider deben terminar en `StorageContext.EffectiveCamposIndexacion`. |
| RF-012 | MetadataAnalyzer comun | `StorageDocumentMetadataAnalyzer` debe ejecutarse despues de tener los indices efectivos, sin importar si vienen del frontend o del provider. |
| RF-013 | Validacion final de gabinete comun | La validacion contra metadata de gabinete debe aplicarse sobre los campos efectivos finales. |
| RF-014 | Request como semilla | Cuando se ejecute provider, los campos enviados por frontend pueden ser usados como valores semilla, sin convertirse por si solos en fuente final. |
| RF-015 | Precedencia del provider | Para los campos gobernados por el provider, el valor resuelto por el provider prevalece sobre el valor enviado por frontend. |
| RF-016 | Politica de conflicto | Los conflictos entre valor de frontend y valor de provider deben resolverse por politica explicita, recomendando falla para identificadores criticos. |

## 4. Requerimientos no funcionales

| ID | Requerimiento | Descripcion |
| --- | --- | --- |
| RNF-001 | No regresion | No romper almacenamiento actual. |
| RNF-002 | Rendimiento | No abrir transaccion mientras se consultan fuentes externas. |
| RNF-003 | Escalabilidad | Nuevas fuentes se agregan como providers. |
| RNF-004 | Observabilidad | Registrar provider seleccionado, duracion y resultado. |
| RNF-005 | Seguridad | No permitir que payload externo defina tabla o columna fisica directamente. |
| RNF-006 | Auditabilidad | Registrar fuente, politica y parametros relevantes sin exponer secretos. |
| RNF-007 | Mantenibilidad | Cumplir SOLID y Clean Architecture. |

## 5. Restricciones

PROHIBIDO:

- Construir indices dentro del `begin transaction`.
- Ejecutar multiples providers para una misma operacion.
- Mezclar campos de diferentes providers en una misma resolucion.
- Permitir columnas SQL desde payload externo.
- Insertar en gabinete desde el provider.
- Llamar API externa sin timeout/politica.
- Hacer la seleccion del provider con `switch` quemado en el punto de resolucion.
- Crear dos flujos de persistencia distintos para indices de frontend e indices de provider.
- Saltarse `StorageDocumentMetadataAnalyzer` cuando la fuente sea provider.
- Persistir directamente `StorageCabinetIndexResolution` sin normalizar a los campos efectivos vigentes.
- Tratar el request seed como una segunda fuente final cuando ya se selecciono provider.
- Sobrescribir silenciosamente identificadores criticos sin politica de conflicto.

OBLIGATORIO:

- Resolver provider por politica/configuracion.
- Exigir exactamente un provider.
- Validar parametros propios del provider.
- Validar salida contra descriptor del gabinete.
- Guardar resultado normalizado en el contexto antes de la transaccion.
- Mantener `Command.CamposIndexacion` como entrada actual/legacy desde frontend.
- Mapear `StorageCabinetIndexResolution.Fields` a `CampoIndexacionDto` cuando la fuente sea provider.
- Usar `StorageContext.EffectiveCamposIndexacion` como fuente efectiva para validacion, metadata, XML, inventario, workflow log e insercion dinamica.
- Preservar los campos enviados por frontend como `RequestIndexSeed` o estructura equivalente disponible para el provider.
- Registrar trazabilidad de origen por campo: request seed, provider, default, staging, workflow, radicacion o integracion.
- Aplicar merge con `FieldOwnershipPolicy` antes de la validacion final de gabinete.

## 6. Criterios de aceptacion

- Existe documento de arquitectura.
- Existe diagrama de casos de uso.
- Existe diagrama de clases.
- Existe diagrama de secuencia.
- Existe diagrama de estados.
- La regla "un provider por operacion" queda documentada.
- La regla "fuera del begin transaction" queda documentada.
- La responsabilidad de APIs externas queda acotada al provider.
- La regla "dos fuentes, un contrato interno" queda documentada.
- La regla "`MetadataAnalyzer` es comun para frontend y provider" queda documentada.
- La regla "request como semilla, provider como autoridad para campos gobernados" queda documentada.
- La politica de conflictos entre frontend y provider queda documentada.
