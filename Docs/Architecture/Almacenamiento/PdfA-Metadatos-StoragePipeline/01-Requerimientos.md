# Requerimientos - PDF/A, metadatos embebidos y procesamiento documental

## 1. Contexto funcional

El sistema ya permite cargar archivos por upload temporal y luego almacenarlos en gabinetes documentales. Los gabinetes son tablas dinamicas con indices dinamicos y pueden ser alimentados desde diferentes escenarios:

- API.
- Workflow.
- Integraciones externas.
- Cargas masivas.
- Procesos internos.

Ahora se requiere agregar capacidades documentales opcionales:

- Conversion de PDF a PDF/A.
- Escritura de metadatos embebidos dentro del documento.
- Validacion posterior del resultado documental.
- Registro de fallas.
- Reintentos.

## 2. Requerimientos funcionales

| ID | Requerimiento | Descripcion |
| --- | --- | --- |
| RF-001 | Conservar almacenamiento actual | El flujo actual de upload temporal y almacenamiento final debe conservarse. |
| RF-002 | Registrar jobs documentales | Luego de almacenar correctamente, se deben crear jobs para procesos pendientes. |
| RF-003 | Convertir PDF/A | El sistema debe poder convertir un PDF almacenado a PDF/A. |
| RF-004 | Escribir metadata embebida | El sistema debe poder escribir metadata en el PDF final. |
| RF-005 | Validar PDF/A | El sistema debe validar que el resultado cumple la politica configurada. |
| RF-006 | Procesar async | PDF/A y metadata embebida deben ejecutarse asincronicamente por defecto. |
| RF-007 | Registrar errores | Toda falla debe persistirse en tabla de jobs, no solo en logs. |
| RF-008 | Reintentar | Debe existir mecanismo para reintentar jobs fallidos. |
| RF-009 | Exponer API de procesamiento | PDF/A y metadata deben poder ejecutarse como API independiente. |
| RF-010 | Configurar por politica | La ejecucion debe depender de configuracion por gabinete, sourceModule, tipo documental o integracion. |

## 3. Requerimientos no funcionales

| ID | Requerimiento | Descripcion |
| --- | --- | --- |
| RNF-001 | No regresion | No romper contratos actuales de almacenamiento. |
| RNF-002 | Escalabilidad | PDF/A debe poder ejecutarse fuera del request HTTP. |
| RNF-003 | Rendimiento | Evitar transacciones largas mientras se convierte PDF/A. |
| RNF-004 | Observabilidad | Registrar duracion, estado, error y reintentos por job. |
| RNF-005 | Idempotencia | Reintentos no deben duplicar documentos ni corromper archivos. |
| RNF-006 | Seguridad | No usar rutas ni metadata no confiable sin validacion. |
| RNF-007 | Trazabilidad | Cada job debe relacionarse con `idAlmacen` y `requestId`. |
| RNF-008 | Mantenibilidad | Cumplir Clean Architecture y SOLID. |

## 4. Restricciones

- No modificar el controller para agregar logica PDF/A.
- No bloquear el request HTTP con procesos pesados por defecto.
- No perder el archivo original si falla PDF/A o metadata.
- No abrir transacciones de BD durante conversion documental pesada.
- No escribir SQL dinamico alimentado por payload de cliente.
- No eliminar jobs fallidos sin auditoria.
- No imprimir rutas fisicas ni datos sensibles al usuario final.

## 5. Criterios de aceptacion

- El documento se almacena con el flujo actual.
- Si la politica lo exige, se crean jobs documentales.
- El worker procesa jobs pendientes.
- Si un job falla, queda `FAILED` o `RETRY_PENDING` con error tecnico.
- Existe API o comando para reintentar.
- Existe API independiente para conversion PDF/A y metadata.
- El controller de almacenamiento sigue delgado.
- Existen pruebas unitarias, integracion y E2E.
- Existe documentacion de arquitectura, estados, datos y operacion.

