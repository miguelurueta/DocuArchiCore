# Capacidad de persistencia

RepositorioCorreo comprueba la capacidad mediante cast del motor existente. No cambia DI.

```mermaid
classDiagram
 class code_engine["DapperCrudEngine [code]"]
 class code_capability["IDapperPreparacionCertificada [code]"]
 class code_repo["RepositorioCorreo [code]"]
 code_engine ..|> code_capability
```
