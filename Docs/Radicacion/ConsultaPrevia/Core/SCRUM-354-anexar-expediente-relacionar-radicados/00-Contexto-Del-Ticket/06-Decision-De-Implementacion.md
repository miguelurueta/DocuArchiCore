# Decision De Implementacion

## Repository

El prompt original indicaba `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/ConsultaPreviaRadicadoRepository.cs`. La implementación existente de Consulta Previa ya separaba `Query/ConsultaPreviaRadicadoRepository.cs`; por consistencia y para evitar deuda estructural se creó:

`MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionRepository.cs`

## Tablas Reales

| Tabla | Uso |
|---|---|
| `rad_gestion` | Valida existencia de radicados, id interno, plantilla y expediente actual. |
| `ra_relacion_radicado_externo_expediente` | Relación radicado-expediente para anexar. |
| `ra_entr_relacion_radicados` | Relación general, antecedente u otro. |
| `ra_relacion_radicados_respuestas` | Relación tipo respuesta. |

## Permisos

Se agregan claims específicos:

- `ra.consulta-previa.anexar-expediente`
- `ra.consulta-previa.relacionar-radicado`

Por compatibilidad se acepta `ra.radicado.editar` como permiso equivalente, porque en el sistema actual ya representa capacidad de modificar relaciones del radicado.

