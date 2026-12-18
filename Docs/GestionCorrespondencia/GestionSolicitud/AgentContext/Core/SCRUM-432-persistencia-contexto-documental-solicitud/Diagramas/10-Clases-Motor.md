# 10-Clases-Motor

Vista de persistencia interna de SCRUM-432. Firmas completas en inventario y decisiones en el flujo TXT. No representa una API ni un lector OCR terminado.

```mermaid
classDiagram
direction TB
class code_DapperCrudEngine["DapperCrudEngine [code]"]
class code_IDapperCrudContextoTransactionEngine["IDapperCrudContextoTransactionEngine [code]"]
code_DapperCrudEngine : +EliminarReferenciasContextoAsync(opciones  QueryOptions, conexion  IDbConnection, transaccion  IDbTransaction, cancelacion  CancellationToken) Task~QueryResult~int~~
code_DapperCrudEngine ..|> code_IDapperCrudContextoTransactionEngine
code_IDapperCrudContextoTransactionEngine : +EliminarReferenciasContextoAsync(opciones  QueryOptions, conexion  IDbConnection, transaccion  IDbTransaction, cancelacion  CancellationToken) Task~QueryResult~int~~
```
