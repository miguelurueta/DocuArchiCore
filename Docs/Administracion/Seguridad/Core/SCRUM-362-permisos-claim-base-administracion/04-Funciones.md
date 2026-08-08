# Funciones modificadas o agregadas

## `IRbacPermissionRepository.ResolveEffectivePermissionsAsync`

- Ruta: `MiApp.Repository/Repositorio/Administracion/Seguridad/Rbac/IRbacPermissionRepository.cs`.
- Firma: `Task<EffectivePermissionsResolutionDto> ResolveEffectivePermissionsAsync(uint userId, string defaultAlias)`.
- Responsabilidad: resolver codigos efectivos solo si usuario-perfil, perfil, perfil-permiso y permiso estan activos.
- Parametros: `userId` es la identidad interna autenticada; `defaultAlias` es el alias decidido por backend.
- Retorno: `SourceAvailable=true` con lista posiblemente vacia, o `SourceAvailable=false` y lista vacia ante fuente no disponible.
- Errores: nunca crea/repara tablas ni devuelve SQL/excepciones al cliente.

## `IAdministracionClaimsProvider.BuildAsync`

- Ruta: `MiApp.Services/Service/Seguridad/Autorizacion/Constructoras/AdministracionClaimsProvider.cs`.
- Firma: `Task<IReadOnlyCollection<Claim>> BuildAsync(uint remitDestInternoId, string defaultDbAlias)`.
- Responsabilidad: transformar permisos administrativos efectivos en claims `perm`, usando comparacion `StringComparer.Ordinal`.
- Validaciones: identificador positivo, alias no vacio y codigo con prefijo exacto `ADM_`.
- Retorno: cero o mas claims; ante fallo devuelve lista vacia (fail closed).
- Observabilidad: requestId, usuarioId, durationMs, errorCode, metaStatus y conteo, sin codigos ni secretos.

## `PermissionClaimsOrchestrator.BuildAsync`

- Ruta: `MiApp.Services/Service/Seguridad/Autorizacion/Constructoras/PermissionClaimsOrchestrator.cs`.
- Firma: recibe cuatro modelos legacy, usuario interno y alias.
- Responsabilidad: conservar `Build` legacy y agregar solo los claims del proveedor administrativo.
- Compatibilidad: mantiene `Build` para workflow y elimina duplicados exactos en la composicion final.

## `InicioModuloGestorL.IniciaModuloGestorToken`

- Ruta: `MiApp.Services/Service/GestorDocumental/Inicio/InicioModuloGestorL.cs`.
- Cambio: usa `BuildAsync` con `remitDestInterno.Id_Remit_Dest_Int` y el alias obtenido para el modulo en servidor.
- Garantia: no toma permisos, usuario ni alias desde inputs frontend.
