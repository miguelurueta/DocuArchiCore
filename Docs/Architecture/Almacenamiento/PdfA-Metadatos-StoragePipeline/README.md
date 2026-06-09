# PDF/A, metadatos embebidos y pipeline documental asincrono

Estado: Arquitectura propuesta aprobada para refinamiento

Fecha: 2026-06-09

Documento fuente: `Docs/Architecture/Almacenamiento/Exploracion-PdfA-Metadatos-StoragePipeline.md`

## Proposito

Este paquete documenta la arquitectura recomendada para incorporar procesamiento documental posterior al almacenamiento actual:

- Conversion PDF a PDF/A.
- Escritura de metadatos embebidos en el documento.
- Validacion documental posterior.
- Registro auditable de fallas.
- Reintentos controlados.
- APIs reutilizables de procesamiento documental.

## Decision base

La decision aprobada es conservar el flujo actual de almacenamiento y agregar procesamiento documental posterior mediante jobs y worker.

```text
Upload temporal
  -> almacenamiento actual
  -> registro de jobs documentales
  -> worker asincrono
  -> PDF/A / metadata / validacion
  -> estado final o error auditable
```

## Documentos

| Archivo | Proposito |
| --- | --- |
| `01-Requerimientos.md` | Requerimientos funcionales, no funcionales, restricciones y criterios de aceptacion. |
| `02-Arquitectura.md` | Arquitectura objetivo, componentes y ubicacion dentro del flujo real. |
| `03-Casos-Uso.md` | Casos de uso funcionales y operativos. |
| `04-Diagramas-Secuencia.md` | Secuencias Mermaid del flujo actual y flujo propuesto. |
| `05-Diagrama-Clases.md` | Contratos, servicios, worker y dependencias propuestas. |
| `06-Estados-Reintentos.md` | Estados documentales, estados de job, fallas y reintentos. |
| `07-Modelo-Datos-Jobs.md` | Tabla conceptual de jobs de procesamiento documental. |
| `Prompts/` | Prompts enterprise para convertir la arquitectura en tickets implementables. |

## Regla critica

No implementar PDF/A ni metadata embebida dentro de `AlmacenamientoDocumentalController`.

El controller debe seguir siendo una entrada HTTP delgada. La ejecucion debe vivir en servicios de aplicacion, worker y adaptadores especializados.

