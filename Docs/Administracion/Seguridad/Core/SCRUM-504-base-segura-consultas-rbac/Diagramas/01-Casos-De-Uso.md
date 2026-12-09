# Casos de uso R01..R07/R16

Las ocho consultas comparten este recorrido. La identidad se acredita en Service y la autoridad vigente en la unidad antes de revelar recursos; el detalle de cada caso está en 02-Modelo-De-Requerimientos.md.

```mermaid
flowchart LR
  external_operador["Operador autenticado [external]"]
  code_controlador["RbacAdministracionConsultasController [code]"]
  code_servicio["RbacAdministracionConsultasService [code]"]
  code_contexto["RbacAdministracionContextoResolver [code]"]
  code_repositorio["RbacAdministracionConsultasRepository [code]"]
  code_unidad["RbacUnidadTrabajo [code]"]
  external_mysql["MySQL InnoDB [external]"]
  external_operador --> code_controlador
  code_controlador --> code_servicio
  code_servicio --> code_contexto
  code_servicio --> code_repositorio
  code_repositorio --> code_unidad
  code_unidad --> external_mysql
```
