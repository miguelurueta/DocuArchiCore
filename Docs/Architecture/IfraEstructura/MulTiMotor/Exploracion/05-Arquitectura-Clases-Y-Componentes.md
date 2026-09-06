# Arquitectura multi-motor V2 — Clases y componentes

## 1. Propósito y reglas de lectura

Esta vista define las fronteras de implementación. Los nombres son candidatos
arquitectónicos: pueden ajustarse en el diseño, pero sus responsabilidades y dirección de
dependencias deben conservarse.

- `<|..`: implementación.
- `-->`: uso.
- Aplicación depende de puertos funcionales.
- Infraestructura implementa los puertos.
- Sólo los paquetes de proveedor conocen drivers concretos.
- `QueryOptions`, Dapper, conexiones y transacciones permanecen en infraestructura.

## 2. Vista de capas

Trazabilidad: RF-013, RF-016, RNF-006, RNF-010.

```mermaid
classDiagram
  namespace Application {
    class ApplicationService
    class IFunctionalRepository {
      <<interface>>
      +ExecuteAsync(command, cancellationToken) Task~Result~
    }
  }

  namespace Infrastructure_Data_Abstractions {
    class IDatabaseProvider {
      <<interface>>
      +Engine DatabaseEngine
      +Profile DatabaseProfile
      +Capabilities DatabaseCapabilities
    }
    class IDatabaseExecutor {
      <<interface>>
    }
    class IDatabaseUnitOfWork {
      <<interface>>
    }
    class IDatabaseSession {
      <<interface>>
    }
  }

  namespace Infrastructure_Data_Common {
    class DapperDatabaseExecutor
    class DatabaseUnitOfWork
    class DatabaseSession
  }

  namespace Infrastructure_Data_Providers {
    class MySqlDatabaseProvider
    class SqlServerDatabaseProvider
  }

  namespace Infrastructure_Module {
    class V2FunctionalRepository
  }

  ApplicationService --> IFunctionalRepository
  IFunctionalRepository <|.. V2FunctionalRepository
  V2FunctionalRepository --> IDatabaseExecutor
  V2FunctionalRepository --> IDatabaseUnitOfWork
  IDatabaseExecutor <|.. DapperDatabaseExecutor
  IDatabaseUnitOfWork <|.. DatabaseUnitOfWork
  IDatabaseSession <|.. DatabaseSession
  IDatabaseProvider <|.. MySqlDatabaseProvider
  IDatabaseProvider <|.. SqlServerDatabaseProvider
  DapperDatabaseExecutor --> IDatabaseProvider
  DatabaseUnitOfWork --> IDatabaseProvider
```

Dependencia prohibida: `ApplicationService --> DapperDatabaseExecutor`.

## 3. Modelo de proveedor y perfiles

Trazabilidad: RF-001, RF-002, RF-003, RF-013.

```mermaid
classDiagram
  class DatabaseEngine {
    <<enumeration>>
    MySql
    SqlServer
  }

  class DatabaseProfile {
    +Engine DatabaseEngine
    +Family string
    +Version Version
    +Edition string?
    +CompatibilityLevel string?
    +Capabilities DatabaseCapabilities
  }

  class DatabaseCapabilities {
    +ReturningIdentity bool
    +Pagination bool
    +RowLock bool
    +SkipLocked bool
    +Schemas bool
    +CrossSchemaTransaction bool
    +TransactionalDdl bool
    +Json bool
    +FullText bool
  }

  class IDatabaseProviderResolver {
    <<interface>>
    +Resolve(engine) IDatabaseProvider
  }

  class IDatabaseProvider {
    <<interface>>
    +Engine DatabaseEngine
    +ResolveProfile(serverInfo) DatabaseProfile
  }

  class MySqlDatabaseProvider
  class SqlServerDatabaseProvider
  class IServerVersionReader {
    <<interface>>
    +ReadAsync(connection, token) Task~DatabaseServerInfo~
  }
  class MySqlServerVersionReader
  class SqlServerVersionReader

  IDatabaseProviderResolver --> IDatabaseProvider
  IDatabaseProvider <|.. MySqlDatabaseProvider
  IDatabaseProvider <|.. SqlServerDatabaseProvider
  IDatabaseProvider --> DatabaseProfile
  DatabaseProfile --> DatabaseEngine
  DatabaseProfile --> DatabaseCapabilities
  IServerVersionReader <|.. MySqlServerVersionReader
  IServerVersionReader <|.. SqlServerVersionReader
  MySqlDatabaseProvider --> MySqlServerVersionReader
  SqlServerDatabaseProvider --> SqlServerVersionReader
```

Decisiones:

- No se modelan MySQL 5.1 y 8 como proveedores totalmente separados.
- Se modelan como perfiles certificados del proveedor MySQL.
- SQL Server 2022 es el perfil inicial del proveedor SQL Server.
- Las capacidades avanzadas se habilitan desde el perfil, no con condiciones dispersas.

## 4. Capacidades pequeñas de dialecto

Trazabilidad: RF-003, RF-008, RF-009, RF-010, RF-011, RF-012.

```mermaid
classDiagram
  class IIdentifierQuoter {
    <<interface>>
    +Quote(identifier) string
    +QuoteQualified(parts) string
  }
  class IPaginationStrategy {
    <<interface>>
    +Apply(query, page) DatabaseCommandSpec
  }
  class IIdentityStrategy {
    <<interface>>
    +BuildInsert(command) DatabaseCommandSpec
  }
  class IRowLockStrategy {
    <<interface>>
    +BuildLockedRead(query, mode) DatabaseCommandSpec
  }
  class ISchemaMetadataReader {
    <<interface>>
    +ReadTableAsync(name, session, token) Task~TableMetadata~
  }
  class IDatabaseExceptionClassifier {
    <<interface>>
    +Classify(exception) DatabaseFailure
  }

  class MySqlIdentifierQuoter
  class MySqlPaginationStrategy
  class MySqlIdentityStrategy
  class MySqlRowLockStrategy
  class MySqlSchemaMetadataReader
  class MySqlExceptionClassifier

  class SqlServerIdentifierQuoter
  class SqlServerPaginationStrategy
  class SqlServerIdentityStrategy
  class SqlServerRowLockStrategy
  class SqlServerSchemaMetadataReader
  class SqlServerExceptionClassifier

  IIdentifierQuoter <|.. MySqlIdentifierQuoter
  IPaginationStrategy <|.. MySqlPaginationStrategy
  IIdentityStrategy <|.. MySqlIdentityStrategy
  IRowLockStrategy <|.. MySqlRowLockStrategy
  ISchemaMetadataReader <|.. MySqlSchemaMetadataReader
  IDatabaseExceptionClassifier <|.. MySqlExceptionClassifier

  IIdentifierQuoter <|.. SqlServerIdentifierQuoter
  IPaginationStrategy <|.. SqlServerPaginationStrategy
  IIdentityStrategy <|.. SqlServerIdentityStrategy
  IRowLockStrategy <|.. SqlServerRowLockStrategy
  ISchemaMetadataReader <|.. SqlServerSchemaMetadataReader
  IDatabaseExceptionClassifier <|.. SqlServerExceptionClassifier
```

No debe agregarse un `IDatabaseDialect` monolítico que acumule consultas de negocio.
Cada consumidor recibe sólo las capacidades que utiliza.

## 5. Conexión, sesión y unidad de trabajo

Trazabilidad: RF-004, RF-005, RF-006, RF-015.

```mermaid
classDiagram
  class DatabaseAlias {
    +Value string
  }

  class IDatabaseConnectionFactory {
    <<interface>>
    +OpenAsync(alias, token) ValueTask~DbConnection~
  }

  class IDatabaseSessionFactory {
    <<interface>>
    +OpenAsync(alias, options, token) Task~IDatabaseSession~
  }

  class IDatabaseSession {
    <<interface>>
    +Alias DatabaseAlias
    +Profile DatabaseProfile
    +HasTransaction bool
    +CommitAsync(token) Task
    +RollbackAsync(token) Task
    +DisposeAsync() ValueTask
  }

  class DatabaseSession {
    -connection DbConnection
    -transaction DbTransaction?
    -state SessionState
  }

  class IDatabaseUnitOfWork {
    <<interface>>
    +ExecuteAsync~T~(alias, operation, token) Task~T~
  }

  class DatabaseUnitOfWork {
    -sessionFactory IDatabaseSessionFactory
    +ExecuteAsync~T~(alias, operation, token) Task~T~
  }

  class MySqlConnectionFactory
  class SqlServerConnectionFactory
  class ProviderSessionFactory

  IDatabaseConnectionFactory <|.. MySqlConnectionFactory
  IDatabaseConnectionFactory <|.. SqlServerConnectionFactory
  IDatabaseSessionFactory <|.. ProviderSessionFactory
  ProviderSessionFactory --> IDatabaseConnectionFactory
  IDatabaseSession <|.. DatabaseSession
  IDatabaseUnitOfWork <|.. DatabaseUnitOfWork
  DatabaseUnitOfWork --> IDatabaseSessionFactory
  DatabaseSession --> DatabaseAlias
  DatabaseSession --> DatabaseProfile
```

Invariantes de `DatabaseSession`:

- conserva la conexión y transacción concretas internamente;
- no permite commit después de commit o rollback;
- rollback es idempotente después de completarse;
- dispone transacción antes de conexión;
- no expone credenciales;
- no permite cambiar alias o perfil.

## 6. Executor y especificaciones internas

Trazabilidad: RF-007, RF-008, RF-009, RF-012.

```mermaid
classDiagram
  class IDatabaseExecutor {
    <<interface>>
    +QueryAsync~T~(query, session, token) Task~IReadOnlyList_T~
    +QuerySingleAsync~T~(query, session, token) Task~T~
    +InsertAsync(command, session, token) Task~int~
    +InsertReturningIdAsync(command, session, token) Task~long~
    +UpdateAsync(command, session, token) Task~int~
    +DeleteAsync(command, session, token) Task~int~
  }

  class DapperDatabaseExecutor
  class QuerySpec {
    +Table DatabaseObjectName
    +Projection IReadOnlyList~DatabaseColumn~
    +Predicate PredicateSpec?
    +Order IReadOnlyList~OrderSpec~
    +Page PageSpec?
  }
  class CommandSpec {
    +Table DatabaseObjectName
    +Values IReadOnlyDictionary
    +Predicate PredicateSpec?
  }
  class DatabaseCommandSpec {
    +CommandText string
    +Parameters object
  }
  class IDatabaseCommandCompiler {
    <<interface>>
    +Compile(query, profile) DatabaseCommandSpec
    +Compile(command, profile) DatabaseCommandSpec
  }

  IDatabaseExecutor <|.. DapperDatabaseExecutor
  DapperDatabaseExecutor --> IDatabaseCommandCompiler
  DapperDatabaseExecutor --> IDatabaseExceptionClassifier
  IDatabaseCommandCompiler --> QuerySpec
  IDatabaseCommandCompiler --> CommandSpec
  IDatabaseCommandCompiler --> IIdentifierQuoter
  IDatabaseCommandCompiler --> IPaginationStrategy
  IDatabaseCommandCompiler --> IIdentityStrategy
  IDatabaseCommandCompiler --> DatabaseCommandSpec
```

`QuerySpec` y `CommandSpec` son internos a infraestructura. No reemplazan los puertos
funcionales de aplicación.

## 7. Repositorio común y adaptador especializado

Trazabilidad: RF-016, RF-017.

```mermaid
classDiagram
  class IEditorDocumentStore {
    <<application port>>
    +FindAsync(id, token) Task~EditorDocument~
    +SaveAsync(document, token) Task~EditorDocumentId~
  }

  class EditorDocumentStore {
    <<common V2 adapter>>
    -executor IDatabaseExecutor
    -unitOfWork IDatabaseUnitOfWork
  }

  class IEditorDocumentSpecialOperation {
    <<infrastructure port>>
    +ExecuteAsync(data, session, token) Task~Result~
  }

  class MySqlEditorDocumentSpecialOperation
  class SqlServerEditorDocumentSpecialOperation

  IEditorDocumentStore <|.. EditorDocumentStore
  EditorDocumentStore --> IDatabaseExecutor
  EditorDocumentStore --> IDatabaseUnitOfWork
  EditorDocumentStore --> IEditorDocumentSpecialOperation
  IEditorDocumentSpecialOperation <|.. MySqlEditorDocumentSpecialOperation
  IEditorDocumentSpecialOperation <|.. SqlServerEditorDocumentSpecialOperation
  MySqlEditorDocumentSpecialOperation --> IDatabaseSession
  SqlServerEditorDocumentSpecialOperation --> IDatabaseSession
```

El puerto de aplicación expresa negocio. El puerto interno especializado expresa una
operación, no una cadena SQL.

## 8. Convivencia y puente legacy

Trazabilidad: RF-014, RF-015, RNF-009.

```mermaid
classDiagram
  class LegacyRepository
  class IDapperCrudEngineLegacy {
    <<legacy>>
  }
  class IDbConnectionFactoryLegacy {
    <<legacy>>
  }

  class V2Repository
  class IDatabaseSession
  class ILegacyOperationAdapter {
    <<temporary infrastructure port>>
    +ExecuteAsync(data, session, token) Task~Result~
  }
  class LegacyOperationAdapter

  LegacyRepository --> IDapperCrudEngineLegacy
  LegacyRepository --> IDbConnectionFactoryLegacy
  V2Repository --> IDatabaseSession
  V2Repository --> ILegacyOperationAdapter
  ILegacyOperationAdapter <|.. LegacyOperationAdapter
  LegacyOperationAdapter --> IDatabaseSession
```

Restricciones:

- V2 no llama directamente repositorios legacy que abren conexiones.
- El adaptador temporal recibe la sesión V2.
- No posee commit, rollback ni fábrica de conexiones.
- Debe tener responsable y condición de retiro documentados.

## 9. Composición

Trazabilidad: RF-013, RF-019.

```mermaid
classDiagram
  class DatabaseOptions {
    +Engine DatabaseEngine
    +Aliases AliasOptions
  }
  class DatabaseProviderRegistration {
    <<composition root>>
    +AddDatabaseInfrastructureV2(services, configuration)
  }
  class IDatabaseProviderResolver
  class MySqlProviderPackage
  class SqlServerProviderPackage
  class ModuleRequirementCatalog
  class CapabilityGate
  class StartupDatabaseValidator

  DatabaseProviderRegistration --> DatabaseOptions
  DatabaseProviderRegistration --> IDatabaseProviderResolver
  DatabaseProviderRegistration --> MySqlProviderPackage
  DatabaseProviderRegistration --> SqlServerProviderPackage
  StartupDatabaseValidator --> IDatabaseProviderResolver
  StartupDatabaseValidator --> ModuleRequirementCatalog
  StartupDatabaseValidator --> CapabilityGate
```

Los dos hosts deben invocar el mismo registro V2. No deben duplicar ramas de selección.

## 10. Dependencias físicas permitidas

| Componente | Puede conocer |
|---|---|
| Application | Puertos funcionales, modelos de aplicación y dominio |
| Data.Abstractions | Tipos neutrales propios |
| Data.Common | Dapper y contratos neutrales |
| Provider.MySql | MySql.Data, SQL y metadata MySQL |
| Provider.SqlServer | Microsoft.Data.SqlClient, SQL y metadata SQL Server |
| Module adapter | Executor, UoW y puertos internos necesarios |
| Legacy | Infraestructura actual durante la transición |
| Controller | Servicios de aplicación; nunca proveedor o executor |

## 11. Dependencias prohibidas

- Application → Dapper.
- Application → MySql.Data.
- Application → Microsoft.Data.SqlClient.
- Controller → conexión o transacción.
- Repository V2 → `DbEngine`.
- Repository V2 → service locator.
- Repository V2 → fábrica de conexiones cuando participa en una UoW.
- Provider MySQL → Provider SQL Server.
- Proveedor → reglas de negocio.
- Common → consulta específica de un módulo.

