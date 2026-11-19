# Inventario técnico — SCRUM-495

El inventario exhaustivo y validable está en [04 — Funciones](04-Funciones.md): 79 símbolos Roslyn, incluidos tipos, constructores, interfaces, métodos privados/públicos, propiedades, atributos y dependencias. Este documento ofrece el mapa de lectura; no reemplaza ni simplifica las firmas canónicas.

## Propiedad y rutas

| Repo | Carpeta / pieza | Responsabilidad |
|---|---|---|
| DocuArchi.Api | Controllers/Radicacion/Radicados/Autocomplete | SugerenciasRadicadosController. |
| DocuArchi.Api | Infrastructure/DependencyInjection; Infrastructure/Filters | Composición Scoped y binding local. Program.cs aporta contexto de integración. |
| MiApp.Services | Service/Radicacion/Radicados/Autocomplete | IBusquedaRadicadosService y BusquedaRadicadosService. |
| MiApp.Services | Service/Radicacion/Radicados/Autocomplete/Errors | Catálogo y fábrica de errores. |
| MiApp.Repository | Repositorio/Radicador/Radicados/Autocomplete | IBusquedaRadicadosRepository y BusquedaRadicadosRepository, incluida proyección privada de metadata. |
| MiApp.Models | Models/Radicacion/Radicados/Autocomplete | CriteriosBusquedaRadicados, SugerenciaDocumentalRadicado, ResultadoBusquedaRadicados. |
| MiApp.DTOs | DTOs/Radicacion/Radicados/Autocomplete | SolicitudSugerenciasRadicadosDto, ResultadoSugerenciasRadicadosDto, SugerenciaRadicadoDto. |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests; Tools/e2e-agent | Pruebas controladas, regresiones y runner real. |

No existe mapper/profile nuevo; el servicio proyecta explícitamente. Las dependencias compartidas de resolución, claims y motor conservan sus propias interfaces/documentación. `documentation-local.json` declara fuentes, contexto, referencias de compilación y repositorios exactos del alcance local.

## Origen de los campos de respuesta

| JSON del item | Origen | Tipo y regla |
|---|---|---|
| idRadicado | id_Radicado de la tabla documental resuelta | long positivo y seguro para JavaScript; no es PK del índice general. |
| idPlantilla | System_Plantilla_Radicado_id_Plantilla | int de la selección validada. |
| radicado | Consecutivo_Rad | string completo; conserva ceros. |
| label | Consecutivo_Rad | string igual a radicado. |
| tipo | Dirección seleccionada y validada | string entrante/saliente. |
| asunto | Asunto | string completo o null; sin truncamiento. |
| remitente | Remitente_Cor | string descriptivo o null; no ID de persona. |
| fechaRadicacion | Fecha_Radicado | string YYYY-MM-DD o null, sin conversión UTC. |

El modelo interno agrega cardinalidades documental/de índice y referencias concordantes para detectar ambigüedad antes de publicar. La evidencia de metadata/escritor y lectura real está en [acreditacion-datos-reales.json](Evidencias/acreditacion-datos-reales.json). La plantilla local entrante 67 resuelve RAD_GESTION y la saliente 69 RAD_GESTIONSALIENTE; esos valores son observaciones del entorno, no constantes del contrato.

## Request y resultado

`SolicitudSugerenciasRadicadosDto` contiene IdPlantilla long? requerido, Texto string? requerido, Tipo string? requerido y Limite int con valor predeterminado 10. Los números son Strict. La validación conjunta de DTO/filtro/servicio rechaza null y tipos incorrectos. `ResultadoSugerenciasRadicadosDto` contiene Items y HasMore; el contrato exacto y los casos límite están en [05 — Contratos API](05-Contratos-Api.md).

## Conjunto de fuentes revisado

| Repo | Commit local de implementación |
|---|---|
| MiApp.DTOs | 44f0159f6723423bf70623ed9801f6e27c9d670e |
| MiApp.Models | 0ff181c3a6360acc6619f813514fcd38803d1470 |
| MiApp.Repository | f269a239da51ebbe8afa57e8e7b7f983cf513884 |
| MiApp.Services | 918a740dcca9dfb2cad5ad14de2c9b08f7d5a338 |
| DocuArchi.Api | 393927cf4625c7b3fdf14ebe5910a6f89ff706c0 |
| DocuArchiCore | f55e22447a5474e75bec2b92ca95b000b9aed274 |

Son commits del conjunto ejecutado antes de esta reorganización documental. Los hashes por fuente, prueba y TRX están en [pruebas-controladas.json](Evidencias/pruebas-controladas.json); los de los archivos trasladados se conservan en [reubicacion-documental.json](Evidencias/reubicacion-documental.json). Las rutas históricas se resuelven mediante ese mapa y no implican nueva ejecución. La revisión arquitectónica global permanece pendiente de completar la cobertura real.

## Configuración y ejecución actuales

El checkpoint coordinador e4936f6 incorpora la organización documental y prompts FE actualizados, sin cambios de fuentes C# del conjunto revisado. Con autorización posterior del usuario, la marca de plantilla 69 pasó de 0 a 1 y la de 67 permaneció 1; [diario](Evidencias/ajuste-autorizado-plantilla-69.json). El [reporte nuevo de entrada/salida](Evidencias/e2e-real-entrada-salida.json) identifica los siete SHA/huellas del conjunto realmente ejecutado, con ambos detalles y oráculo SQL, sin reemplazar las evidencias del inventario inicial.
