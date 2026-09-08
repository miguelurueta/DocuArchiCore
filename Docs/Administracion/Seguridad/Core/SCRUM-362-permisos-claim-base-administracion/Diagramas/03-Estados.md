# Estados de resolucion RBAC

```mermaid
stateDiagram-v2
  [*] --> LoginLegacy
  LoginLegacy --> FuenteDisponible: userId y alias validos
  LoginLegacy --> SinClaimsADM: contexto invalido
  FuenteDisponible --> ClaimsADM: permisos ADM_* activos
  FuenteDisponible --> SinClaimsADM: resultado vacio
  FuenteDisponible --> SinClaimsADM: fuente no disponible
  ClaimsADM --> JwtEmitido
  SinClaimsADM --> JwtEmitido
  JwtEmitido --> [*]
```

`JwtEmitido` mantiene sus claims hasta expiracion. Una alta o revocacion mueve el efecto a un nuevo ciclo de login, no modifica un token ya firmado.
