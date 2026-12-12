# SCRUM-506: integración de las cinco entregas backend

Los cinco PR satélite se fusionaron con CI aprobada. Sus árboles Git completos coinciden exactamente con los commits fuente revisados y probados; la comparación incluye código, contratos y pruebas. No se mezclan las ejecuciones locales con las de CI.

| Repositorio | PR | SHA fusionado | CI | Errores / advertencias |
|---|---|---|---|---|
| DocuArchi.Api | [PR](https://github.com/miguelurueta/DocuArchi.Api/pull/274) | `e72b8a7db63cda3efd2bd136f83a7be4e97f8277` | 48933118157 success | 0 / 576 |
| MiApp.DTOs | [PR](https://github.com/miguelurueta/MiApp.DTOs/pull/213) | `afb0e0942f75dd24fe21c86056278bfdea377c3a` | 48925939009 success | 0 / 575 |
| MiApp.Services | [PR](https://github.com/miguelurueta/MiApp.Services/pull/348) | `ba921b0f4ca50227eb589360bb0f4ccaaa731790` | 48932351294 success | 0 / 541 |
| MiApp.Repository | [PR](https://github.com/miguelurueta/MiApp.Repository/pull/238) | `58fa487a3edc1a12194a9eda84d4885ad931cc1d` | 48930727347 success | 0 / 343 |
| MiApp.Models | [PR](https://github.com/miguelurueta/MiApp.Models/pull/154) | `b70aa224a1fde396d353fef5a6f92fc04d1f55f3` | 48925930825 success | 0 / 255 |

El manifiesto fija también Abstractions y el snapshot funcional de Core: siete SHA verificados en un workspace temporal independiente. La reconstrucción backend-integration-release-v1 pasó con SDK 10.0.401. El smoke de la API Release se ejecutó con configuración Production y aprobó 17 comprobaciones: siete HEAD, ensamblado Release, arranque, Swagger 200, rutas/respuestas R10/R11, rechazo 401 sin token de ambas acciones y resultado público de siete campos. El host fue detenido; cero mutaciones RBAC.

Las 258 pruebas administrativas, las 22 solicitudes aisladas y el recorrido autorizado de siete solicitudes/24 comprobaciones conservan su evidencia original. La igualdad completa de árboles Git vincula esas pruebas a los cinco merges sin atribuirles una repetición inexistente ni volver a modificar el vínculo real 6/1. La reactivación y sus eventos 14/15 permanecen documentados en el [recorrido real](07-E2E-Base-Real-Autorizada.md).

[Evidencia local integrada](evidencias/entrega-integrada-local.json) · [Coordinador PR 809](https://github.com/miguelurueta/DocuArchiCore/pull/809).

La CI final de Core valida la unidad inmutable definida por manifiesto y perfiles backend/docs/e2e-node. Su resultado, atestación y posterior archivo tienen evidencia propia en el cambio OpenSpec; el build local y el smoke no los sustituyen. Esta verificación tampoco acredita React, navegador ni despliegue remoto. Las advertencias de paquetes/compilación se registran y no se declaran corregidas en SCRUM-506.
