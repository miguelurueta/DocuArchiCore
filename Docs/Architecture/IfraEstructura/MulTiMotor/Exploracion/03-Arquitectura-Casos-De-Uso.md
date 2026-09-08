# Arquitectura multi-motor V2 — Casos de uso

## 1. Propósito

Esta vista define quién interactúa con la infraestructura V2, qué resultados espera y
qué límites no pueden atravesarse. Es guía de implementación de RF-001 a RF-021 del
modelo de requerimientos.

## 2. Actores

| Actor | Interés |
|---|---|
| Aplicación host | Seleccionar y validar un único proveedor al arrancar. |
| Desarrollador de dominio | Persistir mediante puertos funcionales neutrales. |
| Módulo legacy | Continuar operando mientras se migra gradualmente. |
| Equipo de plataforma | Implementar proveedores, capacidades, sesiones y executor. |
| CI/QA | Impedir nueva deuda y certificar físicamente cada objetivo. |
| Operador | Configurar el despliegue y diagnosticar incompatibilidades. |
| Motor de base de datos | Ejecutar operaciones conforme al perfil certificado. |

## 3. Contexto general

```mermaid
flowchart LR
  OP[Operador] --> CFG[Configurar un motor y aliases]
  HOST[Aplicación host] --> BOOT[Seleccionar proveedor al arrancar]
  CFG --> BOOT
  BOOT --> VER[Detectar versión efectiva]
  VER --> CAP[Validar capacidades requeridas]
  CAP --> READY[Publicar aplicación disponible]

  DEV[Desarrollador] --> NEW[Implementar funcionalidad nueva con V2]
  NEW --> PORT[Puerto funcional neutral]
  PORT --> V2[Infrastructure.Data V2]

  LEG[Módulo legacy] --> OLD[Infraestructura actual]
  QA[CI / QA] --> GUARD[Impedir nueva deuda]
  QA --> CERT[Certificar módulo por motor y versión]

  V2 --> MYSQL51[(MySQL 5.1)]
  V2 --> MYSQL8[(MySQL 8)]
  V2 --> SQL22[(SQL Server 2022)]
  OLD --> MYSQL51
  OLD --> MYSQL8
```

## 4. UC-01 — Iniciar despliegue con un proveedor certificado

Trazabilidad: RF-001, RF-002, RF-003, RF-019, RNF-008.

```mermaid
flowchart TD
  A[Host inicia] --> C{DbEngine configurado}
  C -- ausente o desconocido --> E1[Fallar antes de servir tráfico]
  C -- mysql --> M[Abrir conexión de validación MySQL]
  C -- sqlserver --> S[Abrir conexión de validación SQL Server]
  M --> MV[Detectar versión real]
  S --> SV[Detectar versión y compatibility level]
  MV --> MP{Perfil 5.1 u 8 soportado}
  SV --> SP{SQL Server 2022 soportado}
  MP -- no --> E2[Versión no soportada]
  SP -- no --> E2
  MP -- sí --> AL[Validar aliases y capacidades]
  SP -- sí --> AL
  AL --> OK{Todos los módulos activos son compatibles}
  OK -- no --> E3[Fail closed con causa sanitizada]
  OK -- sí --> R[Registrar proveedor inmutable y quedar Ready]
```

Reglas de implementación:

- La selección ocurre una sola vez en el composition root.
- La versión se obtiene del servidor; no se confía únicamente en configuración.
- El arranque no cae silenciosamente a otro proveedor o perfil.
- Los errores no contienen cadenas de conexión ni credenciales.

## 5. UC-02 — Ejecutar una operación portable no transaccional

Trazabilidad: RF-004, RF-007, RF-009, RF-012, RF-016.

```mermaid
flowchart LR
  APP[Caso de uso] --> P[Puerto funcional]
  P --> REPO[Adaptador de persistencia V2]
  REPO --> EXEC[IDatabaseExecutor]
  EXEC --> FAC[IDatabaseConnectionFactory]
  FAC --> CONN[(Conexión del proveedor activo)]
  EXEC --> DIA[Capacidad requerida: query/pagination]
  DIA --> CONN
  CONN --> MAP[Resultado neutral]
  MAP --> APP
```

Resultado esperado:

- El caso de uso no conoce Dapper, SQL, conexiones o motor.
- El repositorio no selecciona proveedor.
- Los valores se parametrizan.
- El proveedor genera quoting y paginación.
- La excepción concreta se clasifica antes de salir de infraestructura.

## 6. UC-03 — Ejecutar una operación atómica

Trazabilidad: RF-005, RF-006, RF-008, RF-010, RF-015, RNF-005.

```mermaid
flowchart TD
  APP[Caso de uso] --> UOW[IDatabaseUnitOfWork.ExecuteAsync]
  UOW --> OPEN[Abrir una conexión por alias]
  OPEN --> BEGIN[Iniciar una transacción]
  BEGIN --> SESSION[Crear IDatabaseSession]
  SESSION --> R1[Repositorio V2 A]
  SESSION --> R2[Repositorio V2 B]
  SESSION --> R3[Adaptador especializado]
  R1 --> OUT{Resultado de la operación}
  R2 --> OUT
  R3 --> OUT
  OUT -- éxito --> COMMIT[Commit exactamente una vez]
  OUT -- error o cancelación --> ROLLBACK[Rollback con token independiente]
  COMMIT --> DONE[Resultado canónico]
  ROLLBACK --> FAIL[Error original clasificado]
```

Invariantes:

- Una conexión.
- Una transacción.
- Una sesión compartida.
- Ningún repositorio abre conexiones internas.
- Ningún repositorio ejecuta commit o rollback.
- El rollback secundario no oculta el error que originó el fallo.

## 7. UC-04 — Resolver una capacidad específica del proveedor

Trazabilidad: RF-003, RF-008, RF-009, RF-010, RF-011.

```mermaid
flowchart TD
  OP[Repositorio requiere una semántica] --> REQ{Capacidad}
  REQ --> I[Identidad]
  REQ --> P[Paginación]
  REQ --> L[Lock]
  REQ --> MD[Metadata]
  I --> PROFILE[Perfil activo]
  P --> PROFILE
  L --> PROFILE
  MD --> PROFILE
  PROFILE --> YES{Capacidad soportada}
  YES -- sí --> STRAT[Estrategia concreta del proveedor]
  YES -- no --> REJECT[Rechazo explícito antes de mutar]
```

La capacidad expresa intención. El consumidor no recibe fragmentos como
`FOR UPDATE`, `UPDLOCK`, `LAST_INSERT_ID` o `SCOPE_IDENTITY`.

## 8. UC-05 — Desarrollar una funcionalidad nueva

Trazabilidad: O-01, RF-016, RA-005, RA-006.

```mermaid
flowchart TD
  D[Desarrollador inicia cambio] --> PORT[Define o reutiliza puerto funcional]
  PORT --> COMMON{Operación expresable con executor V2}
  COMMON -- sí --> ADAPTER[Adaptador común V2]
  COMMON -- no --> SPECIAL[Adaptador específico por proveedor]
  ADAPTER --> TEST[Pruebas contractuales]
  SPECIAL --> TEST
  TEST --> MATRIX[Ejecutar matriz 5.1 / 8 / SQL 2022]
  MATRIX --> ARCH[Validación de arquitectura]
  ARCH --> PASS{Sin nueva deuda}
  PASS -- no --> FIX[Corregir dependencia]
  PASS -- sí --> MERGE[Cambio elegible]
```

Está prohibido que el nuevo caso de uso dependa de:

- `IDapperCrudEngine` legacy;
- `IDbConnectionFactory` legacy;
- `QueryOptions`;
- tipos de proveedor;
- texto SQL específico;
- `DbEngine`.

## 9. UC-06 — Migrar un módulo legacy

Trazabilidad: RF-014, RF-015, RF-018, RNF-009.

```mermaid
flowchart TD
  INV[Seleccionar módulo legacy] --> CHAR[Crear pruebas de caracterización]
  CHAR --> BOUND[Identificar límite funcional y transaccional]
  BOUND --> SIMPLE[Convertir operaciones portables]
  SIMPLE --> SPEC[Extraer operaciones específicas]
  SPEC --> SAME{Comparte atomicidad con legacy restante}
  SAME -- sí --> WHOLE[Migrar límite completo o adaptar a misma sesión]
  SAME -- no --> MOD[Completar adaptación del módulo]
  WHOLE --> MOD
  MOD --> CERT[Certificar por motor y versión]
  CERT --> STATUS[Actualizar matriz de adopción]
  STATUS --> RETIRE{Sin consumidores legacy}
  RETIRE -- sí --> REMOVE[Retirar contrato legacy correspondiente]
  RETIRE -- no --> COEX[Continuar convivencia controlada]
```

La unidad de migración es el límite transaccional, no necesariamente un archivo.

## 10. UC-07 — Impedir crecimiento de deuda

Trazabilidad: RF-014, CA-010, RNF-006.

```mermaid
flowchart LR
  PR[Pull request] --> DIFF[Analizar archivos agregados/modificados]
  BASE[Inventario legacy base] --> RULE[Regla de arquitectura]
  DIFF --> RULE
  RULE --> FIND{Nueva dependencia prohibida}
  FIND -- no --> PASS[Control aprobado]
  FIND -- sí --> ALLOW{Ruta de proveedor/migración autorizada}
  ALLOW -- sí --> PASS
  ALLOW -- no --> FAIL[Pipeline falla con archivo y regla]
```

La regla trabaja sobre el diff y sobre un baseline congelado: permite convivencia sin
exigir limpieza total, pero evita que la deuda aumente.

## 11. UC-08 — Certificar un módulo

Trazabilidad: RF-018, RNF-001, RNF-002, RNF-007.

```mermaid
flowchart TD
  M[Módulo V2] --> T51[Suite física MySQL 5.1]
  M --> T8[Suite física MySQL 8]
  M --> TS[Suite física SQL Server 2022]
  T51 --> G{Las tres matrices aprueban}
  T8 --> G
  TS --> G
  G -- no --> PART[Estado parcial; no habilitar globalmente]
  G -- sí --> FULL[V2 cobertura inicial completa]
  FULL --> EVID[Guardar commit, versiones, configuración y resultados]
```

## 12. Casos de uso fuera de alcance

- Cambiar de motor mientras el proceso está ejecutándose.
- Usar MySQL para un alias y SQL Server para otro.
- Coordinar una transacción entre motores.
- Traducir automáticamente SQL legacy.
- Declarar soporte global porque un único módulo aprobó la matriz.

