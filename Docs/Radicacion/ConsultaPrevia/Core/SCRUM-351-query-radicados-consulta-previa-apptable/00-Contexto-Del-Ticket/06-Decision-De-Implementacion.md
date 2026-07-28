# Decision De Implementacion

Se extendio el componente BE-01 existente en lugar de crear un segundo controller/fachada.

La fachada `ConsultaPreviaRadicadoService` delega estructura a `Estructura/` y query a `Query/`. El repository de query vive en `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Query/`.

La proyeccion usa `RawSelect` controlado por backend porque `DynamicUiTableDto` requiere aliases canonicos. Los aliases provienen de BE-01 y de una tabla fija de traduccion interna para campos operativos conocidos; el frontend no envia nombres fisicos.

