# Casos de uso del alcance C#

No hay endpoints HTTP en este componente. Los contratos de entrada/salida son internos.

## UC-01

**actors:** Invocador local del validador documental.

**preconditions:** Solicitud JSON con repositorios, fuentes y referencias locales disponibles.

**mainFlow:** Leer solicitud, resolver fuentes, construir modelo Roslyn y enumerar símbolos declarados.

**alternatives:** Las fuentes de contexto resuelven tipos sin agregarse al inventario documentado.

**errors:** Fuente ausente, tipo sin resolución o selector no soportado produce diagnóstico controlado.

**results:** JSON status inventory y salida 0; este resultado no es un PASS documental.

Participantes y firmas reales:

- EjecutarInventarioFuentes(argumentos: string[]): int
- InspeccionarRepositorio(repo: Repositorio): System.Collections.Generic.IEnumerable<Simbolo>
- InspeccionarRepositorio.AgregarSimbolo(simbolo: Microsoft.CodeAnalysis.ISymbol, clase: string, firma: string, parametros: string, retorno: string, interfaces: string[]? = null, deps: string[]? = null): void
- DescribirEndpoint(metodo: Microsoft.CodeAnalysis.IMethodSymbol): string

## UC-02

**actors:** Invocador local que proporciona la solicitud.

**preconditions:** La solicitud se procesa antes de emitir un inventario completo.

**mainFlow:** Comprobar rutas relativas, existencia, límites del checkout y resolución de tipos.

**alternatives:** Arrays y argumentos genéricos se revisan recursivamente; contexto y referencias pueden resolver contratos.

**errors:** Escapes, enlaces, fuentes inválidas y tipos desconocidos impiden aprobar la exportación.

**results:** JSON status failed y salida 1 desde el manejador, sin afirmar validez documental.

Participantes y firmas reales:

- EjecutarInventarioFuentes(argumentos: string[]): int
- ResolverRutaRepositorio(raiz: string, relativa: string): string
- VerificarTipoResuelto(tipo: Microsoft.CodeAnalysis.ITypeSymbol, archivo: string, propietario: string): void
