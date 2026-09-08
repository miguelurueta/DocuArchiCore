# Arquitectura multi-motor V2 — Diagramas de secuencia

## 1. Convenciones

- `Host`: composition root de la aplicación.
- `Provider`: paquete del proveedor seleccionado.
- `Profile`: capacidades de motor y versión.
- `Session`: única conexión y transacción de una UoW.
- Las secuencias son normativas para la implementación.
- Ninguna flecha desde aplicación transporta SQL o tipos concretos de proveedor.

## 2. Arranque y validación del proveedor

Trazabilidad: RF-001, RF-002, RF-003, RF-019.

```mermaid
sequenceDiagram
  autonumber
  participant H as Host
  participant C as IConfiguration
  participant R as IDatabaseProviderResolver
  participant P as IDatabaseProvider
  participant F as ConnectionFactory
  participant V as IServerVersionReader
  participant G as CapabilityGate
  participant M as ModuleRequirementCatalog
  participant O as Observability

  H->>C: leer DbEngine y aliases
  H->>R: Resolve(engine)
  alt motor ausente o desconocido
    R-->>H: UnsupportedProvider
    H->>O: registrar fallo sanitizado
    H-->>H: abortar antes de Ready
  else proveedor registrado
    R-->>H: Provider inmutable
    H->>F: OpenValidationConnectionAsync(alias)
    F-->>H: conexión concreta encapsulada
    H->>V: ReadEffectiveVersionAsync(connection)
    V-->>H: versión, edición y compatibilidad
    H->>P: ResolveProfile(version)
    alt versión no certificada
      P-->>H: UnsupportedVersion
      H-->>H: abortar antes de Ready
    else perfil soportado
      P-->>H: DatabaseProfile + capabilities
      H->>M: GetActiveModuleRequirements()
      M-->>H: capacidades y aliases requeridos
      H->>G: Validate(profile, requirements)
      alt requisito ausente
        G-->>H: CapabilityUnavailable
        H-->>H: abortar antes de Ready
      else compatible
        G-->>H: Eligible
        H->>O: provider/version/profile ready
        H-->>H: publicar Ready
      end
    end
  end
```

## 3. Consulta V2 no transaccional

Trazabilidad: RF-004, RF-007, RF-009, RF-012.

```mermaid
sequenceDiagram
  autonumber
  participant A as Application Service
  participant P as Functional Port
  participant R as V2 Repository Adapter
  participant E as IDatabaseExecutor
  participant F as ConnectionFactory
  participant D as Provider Dialect
  participant DB as Active Database
  participant X as ExceptionClassifier

  A->>P: ejecutar consulta funcional
  P->>R: query tipado + cancellationToken
  R->>E: QueryAsync(specification)
  E->>D: BuildQuery(specification)
  D-->>E: command text + parameter contract
  E->>F: OpenAsync(alias, token)
  F-->>E: conexión abierta
  E->>DB: comando parametrizado
  alt éxito
    DB-->>E: filas
    E-->>R: resultado tipado
    R-->>P: resultado funcional
    P-->>A: resultado canónico
  else excepción concreta
    DB-->>E: provider exception
    E->>X: Classify(exception)
    X-->>E: DatabaseFailure neutral
    E-->>R: failure neutral
    R-->>A: resultado de aplicación
  end
  E->>E: disponer conexión
```

## 4. Inserción con identidad

Trazabilidad: RF-007, RF-008.

```mermaid
sequenceDiagram
  autonumber
  participant R as Repository Adapter
  participant E as IDatabaseExecutor
  participant I as IIdentityStrategy
  participant S as IDatabaseSession
  participant DB as Database

  R->>E: InsertReturningIdAsync(command, session?)
  E->>I: BuildInsertIdentity(command, activeProfile)
  alt MySQL 5.1 o MySQL 8
    I-->>E: estrategia MySQL certificada
  else SQL Server 2022
    I-->>E: estrategia SQL Server certificada
  end
  E->>S: ExecuteScalarAsync(command)
  S->>DB: INSERT + retorno en misma conexión
  DB-->>S: identity
  S-->>E: identity
  alt identity positiva y una fila
    E-->>R: long identity
  else resultado nulo, cero o ambiguo
    E-->>R: ContractViolation
  end
```

La aplicación nunca recibe ni construye la sintaxis concreta de identidad.

## 5. Unidad de trabajo exitosa

Trazabilidad: RF-005, RF-006, RS-05.

```mermaid
sequenceDiagram
  autonumber
  participant A as Application Service
  participant U as IDatabaseUnitOfWork
  participant F as ISessionFactory
  participant S as IDatabaseSession
  participant R1 as Repository A
  participant R2 as Repository B
  participant DB as Database

  A->>U: ExecuteAsync(alias, operation, token)
  U->>F: OpenAsync(alias, token)
  F->>DB: Open connection
  F->>DB: BEGIN configured isolation
  F-->>U: Session(connection, transaction)
  U->>R1: OperationAsync(data, Session, token)
  R1->>DB: command A + same transaction
  DB-->>R1: exact row count
  R1-->>U: result A
  U->>R2: OperationAsync(data, Session, token)
  R2->>DB: command B + same transaction
  DB-->>R2: exact row count
  R2-->>U: result B
  U->>S: CommitAsync(token)
  S->>DB: COMMIT
  DB-->>S: completed
  U-->>A: canonical result
  U->>S: DisposeAsync()
```

## 6. Fallo, cancelación y rollback

Trazabilidad: RF-006, RF-012, RNF-005.

```mermaid
sequenceDiagram
  autonumber
  participant A as Application Service
  participant U as UnitOfWork
  participant S as Session
  participant R as Repository
  participant DB as Database
  participant X as ExceptionClassifier
  participant O as Observability

  A->>U: ExecuteAsync(operation, requestToken)
  U->>R: OperationAsync(Session, requestToken)
  R->>DB: comando dentro de transacción
  alt excepción o cancelación antes de commit
    DB-->>R: error concreto
    R-->>U: propagar error original
    U->>S: RollbackAsync(CancellationToken.None)
    alt rollback exitoso
      S->>DB: ROLLBACK
    else rollback falla
      S-->>U: rollback failure
      U->>O: registrar rollback failure correlacionado
      Note right of U: No sustituye el error original.
    end
    U->>X: Classify(original error)
    X-->>U: DatabaseFailure neutral
    U-->>A: error original clasificado
  end
  U->>S: DisposeAsync()
```

## 7. Lock portable y concurrencia

Trazabilidad: RF-010, CA-008.

```mermaid
sequenceDiagram
  autonumber
  participant A as Application
  participant U as UnitOfWork
  participant R as Repository
  participant L as IRowLockStrategy
  participant DB as Database

  A->>U: ExecuteAsync
  U->>R: LoadForUpdateAsync(id, Session)
  R->>L: BuildLock(readSpecification, profile)
  alt MySQL 5.1 / MySQL 8
    L-->>R: estrategia MySQL equivalente
  else SQL Server 2022
    L-->>R: estrategia SQL Server equivalente
  end
  R->>DB: lectura bloqueante parametrizada
  DB-->>R: estado persistente bloqueado
  R-->>U: entidad + token
  U->>R: ConditionalUpdateAsync(expectedToken, Session)
  R->>DB: CAS dentro de misma transacción
  alt exactamente una fila
    DB-->>R: updated
    U->>DB: COMMIT
  else cero o múltiples filas
    DB-->>R: conflict/contract violation
    U->>DB: ROLLBACK
  end
```

## 8. Migración válida de un límite transaccional legacy

Trazabilidad: RF-014, RF-015, RA-008.

```mermaid
sequenceDiagram
  autonumber
  participant A as Application
  participant U as V2 UnitOfWork
  participant S as V2 Session
  participant N as New V2 Repository
  participant L as Legacy Operation Adapter
  participant DB as Active Database

  A->>U: ExecuteAsync
  U->>S: abrir única conexión/transacción
  U->>N: WriteAsync(data, Session)
  N->>DB: escritura V2 con misma transacción
  U->>L: ExecuteLegacySemanticAsync(data, Session)
  Note right of L: El adaptador no abre conexión<br/>ni confirma transacción.
  L->>DB: escritura adaptada con misma transacción
  alt todo exitoso
    U->>DB: COMMIT único
    U-->>A: éxito
  else cualquier fallo
    U->>DB: ROLLBACK único
    U-->>A: fallo neutral
  end
```

Este adaptador es temporal y sólo se admite con evidencia de que participa en la misma
conexión y transacción.

## 9. Anti-secuencia prohibida

```mermaid
sequenceDiagram
  autonumber
  participant A as Application
  participant V as V2 Repository
  participant L as Legacy Repository
  participant DB as Database

  A->>V: WriteAsync()
  V->>DB: BEGIN transaction A
  V->>DB: COMMIT A
  A->>L: WriteAsync()
  L->>DB: BEGIN transaction B
  L->>DB: error
  L->>DB: ROLLBACK B
  Note over A,DB: Estado parcial: esta secuencia está prohibida<br/>si el caso promete atomicidad.
```

## 10. Pipeline de protección y certificación

Trazabilidad: RF-018, CA-010, CA-012.

```mermaid
sequenceDiagram
  autonumber
  participant D as Developer
  participant CI as Pipeline
  participant AR as Architecture Rules
  participant T51 as MySQL 5.1 Fixture
  participant T8 as MySQL 8 Fixture
  participant TS as SQL Server 2022 Fixture
  participant E as Evidence Store

  D->>CI: push / pull request
  CI->>AR: analizar diff + baseline legacy
  alt nueva deuda no autorizada
    AR-->>CI: fail con archivo y regla
    CI-->>D: cambio rechazado
  else arquitectura válida
    AR-->>CI: pass
    par matriz contractual
      CI->>T51: ejecutar suite
      CI->>T8: ejecutar suite
      CI->>TS: ejecutar suite
    end
    T51-->>CI: result
    T8-->>CI: result
    TS-->>CI: result
    alt todas aprueban
      CI->>E: guardar commit, versiones y resultados
      CI-->>D: elegible
    else alguna falla
      CI-->>D: no certificado
    end
  end
```

## 11. Reglas transversales para implementar las secuencias

1. El token de cancelación del request no debe impedir el intento de rollback.
2. El commit sólo ocurre después de validar resultados y conteos.
3. El executor no abre una conexión cuando recibe una sesión.
4. Un repositorio no dispone una sesión que no creó.
5. Los errores concretos no atraviesan la frontera de infraestructura.
6. Los logs identifican proveedor, versión, alias y operación; nunca secretos.
7. La misma suite funcional se ejecuta en los tres objetivos iniciales.

