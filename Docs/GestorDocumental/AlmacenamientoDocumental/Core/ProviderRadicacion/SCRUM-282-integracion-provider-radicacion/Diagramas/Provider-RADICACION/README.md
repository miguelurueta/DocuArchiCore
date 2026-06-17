# Diagramas Provider RADICACION

Estos diagramas explican el componente `RadicacionCabinetIndexProvider` y sus fuentes internas.

No describen el flujo completo de upload/almacenamiento. Para eso ver `../Integracion-Almacenamiento/`.

| Diagrama | Proposito |
|---|---|
| `01-Estrategias-Expediente.md` | Orden conceptual de estrategias para ubicar expediente. |
| `02-Fuentes-Legacy.md` | Fuentes legacy usadas por RADICACION. |
| `03-Ownership-Campos.md` | Como se decide que campos vienen de frontend, provider o metadata. |
| `04-Trazabilidad-Provider.md` | Logs y trazas que debe dejar cada resolucion. |
| `05-Clases-Integracion.md` | Diagrama de clases detallado del provider, source service, estrategias y repositorios. |
| `06-Secuencia-Provider.md` | Secuencia arquitectonica interna del provider RADICACION. |
| `07-Estados-Provider.md` | Estados funcionales y tecnicos durante la resolucion. |
| `08-Casos-De-Uso-Provider.md` | Casos de uso del provider por actor y escenario. |

## Lectura Recomendada

Para arquitectura se recomienda leer en este orden:

1. `08-Casos-De-Uso-Provider.md`
2. `06-Secuencia-Provider.md`
3. `07-Estados-Provider.md`
4. `05-Clases-Integracion.md`
5. `01-Estrategias-Expediente.md`
