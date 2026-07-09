# Funciones

## AuditModuleCatalog.TryNormalize

- Ruta: `MiApp.Models/Models/GestorDocumental/Common/Audit/AuditModuleCatalog.cs`
- Firma: `public static bool TryNormalize(string? value, out string normalized)`
- Responsabilidad: normalizar texto de modulo o alias a un valor oficial.
- Parametros:
  - `value`: texto de entrada, puede venir con diferencias de mayusculas, espacios o tilde.
  - `normalized`: modulo oficial resultante.
- Retorno: `true` si reconoce la entrada; `false` si no existe alias.
- Errores controlados: no lanza por entradas nulas o vacias.
- Compatibilidad: las modalidades de radicacion se normalizan a `RADICACION`.

## RegistrarRadicacionEntranteService.RegistrarRadicacionEntranteAsync

- Ruta: `MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs`
- Firma: `Task<AppResponses<RegistrarRadicacionEntranteResponseDto>> RegistrarRadicacionEntranteAsync(RegistrarRadicacionEntranteRequestDto request, int idUsuarioGestion, string defaultDbAlias, string ipUsuario, int tipoModuloRadicacion)`
- Responsabilidad: validar y registrar una radicacion entrante.
- Parametros:
  - `request`: contrato publico actual de radicacion entrante.
  - `idUsuarioGestion`: usuario gestion autenticado.
  - `defaultDbAlias`: alias DB.
  - `ipUsuario`: IP para auditoria.
  - `tipoModuloRadicacion`: tipo funcional recibido por query.
- Retorno: `AppResponses<RegistrarRadicacionEntranteResponseDto>`.
- Errores controlados: validaciones de usuario, plantilla, descripcion, workflow y transaccion existentes.
- Cambio SCRUM-326: valida que `Descripcion_tipo_radicacion` exista, conserva esa modalidad como dato funcional y envia `RADICACION` como modulo tecnico de auditoria.

## RegistroLogRespuestalBuilder.Build

- Ruta: `MiApp.Repository/Repositorio/Radicador/Tramite/RegistroLogRespuestalBuilder.cs`
- Firma: `RegistroLogRespuestalBuildResult Build(int idRespuesta, int idUsuarioRadicador, int idUsuarioGestion, string ipUsuario, string moduloRegistro, string userOper)`
- Responsabilidad: construir los campos para insertar log Q07.
- Parametros: ids de respuesta/usuarios, IP, modulo de auditoria y usuario operador.
- Retorno: coleccion de campos candidatos para persistencia.
- Errores controlados: lanza `InvalidOperationException` si `moduloRegistro` no normaliza a `RADICACION`.
- Compatibilidad: mantiene frontera fuerte para evitar `WORKFLOW`, `DOCUARCHI` o `PRODUCCION` en Q07.

