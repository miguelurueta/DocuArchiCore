# Casos de uso

```mermaid
flowchart TD
    U[Usuario radica desde frontend] --> F[Frontend envia request actual]
    F --> A[POST /api/radicacion/registrar-entrante]
    A --> S[Service resuelve tipo documental]
    S --> P[Policy evalua util_tipo_modulo_envio]
    P -->|2 o 3| Q08[Insertar ra_rad_estados_modulo_radicacion]
    P -->|1| Skip[No insertar Q08]
    P -->|0/null| FB[Fallback tipoModuloRadicacion]
```
