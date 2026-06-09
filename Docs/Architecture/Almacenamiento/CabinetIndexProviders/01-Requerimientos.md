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
- Hacer la seleccion del provider con `switch` quemado en el orchestrator.

OBLIGATORIO:

- Resolver provider por politica/configuracion.
- Exigir exactamente un provider.
- Validar parametros propios del provider.
- Validar salida contra descriptor del gabinete.
- Guardar resultado normalizado en el contexto antes de la transaccion.

## 6. Criterios de aceptacion

- Existe documento de arquitectura.
- Existe diagrama de casos de uso.
- Existe diagrama de clases.
- Existe diagrama de secuencia.
- Existe diagrama de estados.
- La regla "un provider por operacion" queda documentada.
- La regla "fuera del begin transaction" queda documentada.
- La responsabilidad de APIs externas queda acotada al provider.

