> Evidencia documental histórica de la entrega parcial del adaptador. Para el estado implementado actual consultar [README](../README.md), el contrato y las pruebas finales. Las tareas pendientes mencionadas abajo pertenecen a ese momento anterior.

# Secuencia del adaptador interno

Vista de detalle de la entrega implementada, con consumidor conceptual porque aún no se registró la frontera HTTP. [Fuente, parámetros y límites](../04-Funciones.md). No representa una secuencia de API terminada.

```mermaid
sequenceDiagram
  actor concept_Consumidor as Consumidor interno [concept]
  participant code_Adaptador as SolicitudDocumentalConsultaAdapter [code]
  participant code_Contextos as IContextoDocumentalRadicadoService [code]
  participant code_Listado as IListaDocumentosRadicadosRepository [code]
  concept_Consumidor->>code_Adaptador: ConsultarDocumentosRelacionadosSolicitudAsync(contexto, pagina, tamanoPagina, cancelacion)
  alt Token cancelado antes de resolver
    code_Adaptador-->>concept_Consumidor: OperationCanceledException
  else Entrada interna inválida
    code_Adaptador-->>concept_Consumidor: Resultado Exitoso=false, Etapa=validate
  else Entrada interna válida
    code_Adaptador->>code_Contextos: ResolveAsync(contexto, cancelacion)
    code_Contextos-->>code_Adaptador: ContextoDocumentalServiceResult
    alt Cancelación tras resolver
      code_Adaptador-->>concept_Consumidor: OperationCanceledException
    else Contexto fallido o Data=null
      code_Adaptador-->>concept_Consumidor: Resultado Exitoso=false, contexto y causa originales
    else Gabinete/campo/radicado canónicos incompletos
      code_Adaptador-->>concept_Consumidor: Rechazo ConfigurationInvalid sin consultar listado
    else Contexto autorizado y completo
      code_Adaptador->>code_Adaptador: Construir request legacy nuevo con campos canónicos y filtros vacíos
      alt Cancelación antes del listado
        code_Adaptador-->>concept_Consumidor: OperationCanceledException
      else Lectura admitida
        code_Adaptador->>code_Listado: SolicitaDocumentosRelacionadosAsync(consulta, contexto.DefaultAlias.Trim())
        code_Listado-->>code_Adaptador: AppResponses de listado original
        alt Cancelación tras lectura
          code_Adaptador-->>concept_Consumidor: OperationCanceledException
        else Fallo legacy o Data=null
          code_Adaptador-->>concept_Consumidor: Resultado Exitoso=false, Etapa=read-rows y listado original
        else Listado exitoso con Data
          code_Adaptador-->>concept_Consumidor: Resultado Exitoso=true con contexto/listado internos
        end
      end
    end
  end
  Note over code_Adaptador,code_Listado: En cualquier dependencia, excepción distinta de cancelación produce Resultado fallido con causa original y etapa. Esta rama sustituye el retorno normal.
```

El repositorio no acepta CancellationToken. Las comprobaciones antes/después de la lectura no prometen cancelar la consulta DB en vuelo. Contexto/Listado/Causa no se serializan; la traducción HTTP y la autorización de filas/conteos corresponden a las tareas pendientes.
