# Secuencia real y límites

```mermaid
sequenceDiagram
  actor external_Cli as Invocador local [external]
  participant code_Inspector as InspectorDocumentacion [code]
  external_Cli->>code_Inspector: EjecutarInventarioFuentes(argumentos: string[]): int
  code_Inspector->>code_Inspector: InspeccionarRepositorio(repo: Repositorio): System.Collections.Generic.IEnumerable<Simbolo>
  code_Inspector->>code_Inspector: ResolverRutaRepositorio(raiz: string, relativa: string): string
  code_Inspector->>code_Inspector: VerificarTipoResuelto(tipo: Microsoft.CodeAnalysis.ITypeSymbol, archivo: string, propietario: string): void
  alt Fuentes y contratos resueltos
  code_Inspector->>code_Inspector: InspeccionarRepositorio.AgregarSimbolo(simbolo: Microsoft.CodeAnalysis.ISymbol, clase: string, firma: string, parametros: string, retorno: string, interfaces: string[]? = null, deps: string[]? = null): void
  code_Inspector->>code_Inspector: DescribirEndpoint(metodo: Microsoft.CodeAnalysis.IMethodSymbol): string
    Note over code_Inspector: Emite JSON inventory y exit 0, no aprueba documentación
  else Entrada, ruta o tipo inválido
    Note over code_Inspector: El manejador emite JSON failed y exit 1
  end
```
