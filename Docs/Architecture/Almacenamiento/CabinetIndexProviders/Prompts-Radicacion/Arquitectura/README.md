# Arquitectura servicio RADICACION Cabinet Index Providers

Esta carpeta contiene la documentacion de apoyo para acotar el alcance del servicio RADICACION.

## Documentos

| Documento | Proposito |
| --- | --- |
| `01-Matriz-Legacy-Repos-Candidatos.md` | Matriz de clases legacy, rutas y repositorios candidatos modernos. |
| `02-Requerimientos-Servicio-Radicacion.md` | Requerimientos funcionales, no funcionales y criterios de aceptacion. |
| `03-Arquitectura-Servicio-Radicacion.md` | Arquitectura del servicio, componentes, capas y decisiones. |
| `04-Casos-Uso-Servicio-Radicacion.md` | Casos de uso funcionales con diagramas. |
| `05-Diagramas-Secuencia-Servicio-Radicacion.md` | Diagramas de secuencia principales y E2E. |
| `06-Diagrama-Clases-Servicio-Radicacion.md` | Diagrama de clases y contratos sugeridos. |
| `07-Diagrama-Estados-Servicio-Radicacion.md` | Estados del flujo, fuente TRD, warnings y errores. |

## Regla central

```text
El servicio RADICACION resuelve indices y enriquece StorageContext.
El flujo de almacenamiento existente solo consume datos ya resueltos.
```

## Diagramas

Los diagramas estan escritos en Mermaid para que el visor Markdown compatible los renderice graficamente.

