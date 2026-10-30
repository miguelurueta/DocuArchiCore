# Contrato API y errores afectados — SCRUM-485

Tipo: API existente. Aplica ERR-01..08 a la resolución del propietario inicial y las ramas afectadas. No es una migración general de errores del módulo.

| Verbo | Ruta completa | Autorización | Entrada | Salida |
|---|---|---|---|---|
| POST | /api/radicacion/registrar-entrante?tipoModuloRadicacion=1 | [Authorize] y claims validados usuarioid/defaulalias; alias Workflow del servidor cuando se requiere | RegistrarRadicacionEntranteRequestDto; query int tipoModuloRadicacion | AppResponses<RegistrarRadicacionEntranteResponseDto> |

Frontera observada: `DocuArchi.Api/Controllers/Radicacion/Tramite/RadicacionController.cs`, método `RegistrarEntrante`. El controller conserva HTTP 200 en éxito y HTTP 400 para success=false del servicio. No se cambia la ruta, request, query, forma del éxito, binding ni política global de autenticación. La serialización existente conserva PropertyNamingPolicy=null: raíz success/message/data/errors/meta, AppError.Code/UserMessage y AppMeta.RequestId/Metadata.

Los errores nuevos utilizan `RADICACION_PROPIETARIO_INICIAL_` seguido del motivo. El mensaje funcional estable indica que no pudo prepararse el propietario; el detalle técnico describe el motivo sin IDs personales, SQL ni secretos.

Las ramas de usuario/grupo afectadas antes podían devolver mensajes del proveedor o del destinatario. Ahora devuelven el mensaje funcional controlado y el motivo técnico del actor. Es un ajuste explícito de esas ramas, documentado y probado; las validaciones históricas ajenas conservan sus mensajes y HTTP. El consumidor sigue usando success/message y puede consultar Code/UserMessage/meta sin incorporar campos de entrada.

| Sufijo del código | Motivo controlado |
|---|---|
| ACTOR_SIN_RELACION | Falta relación Workflow del actor Gestión |
| ALIAS_REQUERIDO | Alias Workflow autenticado no disponible |
| DEPENDENCIA_NO_CONFIGURADA | Dependencia requerida no registrada |
| IDENTIDAD_AUSENTE | No hay identidad utilizable |
| IDENTIDAD_AMBIGUA | Hay más de una identidad por Gestión |
| RELACION_CRUZADA | Relación directa/inversa, grupo o ruta contradictorios |
| CUENTA_NO_HABILITADA | Cuenta bloqueada o acceso vencido |
| GRUPO_ACTIVIDAD_INVALIDOS | Contexto de grupo/actividad/ruta no utilizable |
| RUTA_INCOMPATIBLE | Ruta del actor distinta de la canónica del trámite |
| PROPIETARIO_FLUJO_INCOMPATIBLE | El inicio de flujo prescribe otro propietario efectivo |
| CONSULTA_FALLIDA | Dependencia fallida; diagnóstico tipado disponible o limitación explícita de causa |

Metadata técnica: Stage, Operation, TechnicalCode, TechnicalDetail. Cuando hay excepción se reutiliza la proyección por lista permitida de WorkflowTerminationDiagnostics; los mensajes del proveedor no se publican. Causa desconocida no se presenta como causa precisa. Evidencia HTTP y compatibilidad: [07-Pruebas.md](07-Pruebas.md).

DTOs y endpoint son contexto de contrato revisado, no archivos modificados ni parte del inventario estructural de los tres archivos declarados. Su obligatoriedad funcional procede del binding y las validaciones existentes; esta corrección no agrega campos al consumidor.
