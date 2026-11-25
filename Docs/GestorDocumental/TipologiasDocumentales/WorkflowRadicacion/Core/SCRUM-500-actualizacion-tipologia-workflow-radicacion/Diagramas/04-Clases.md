# Dependencias del recorrido propio

Las flechas continuas son dependencias de constructor y las discontinuas implementaciones comprobadas por Roslyn. Se representa un subconjunto del recorrido; los 1.263 símbolos completos están en [27](../27-Inventario-Tecnico.md). Ninguna dependencia corresponde al servicio de almacenamiento.

```mermaid
classDiagram
    class code_t0["ActualizarTipologiaWorkflowRadicacionController [code]"]
    class code_t1["IActualizacionTipologiaWorkflowRadicacionService [code]"]
    class code_t2["ActualizacionTipologiaWorkflowRadicacionService [code]"]
    class code_t3["ICoordinadorActualizacionTipologia [code]"]
    class code_t4["CoordinadorActualizacionTipologia [code]"]
    class code_t5["IUnidadSqlActualizacionTipologia [code]"]
    class code_t6["UnidadSqlActualizacionTipologia [code]"]
    class code_t7["IRegistroDurableXmlTipologia [code]"]
    class code_t8["RegistroDurableXmlTipologia [code]"]
    class code_t9["IRecuperadorActualizacionTipologia [code]"]
    class code_t10["RecuperadorActualizacionTipologia [code]"]
    class code_t11["IErrorActualizacionTipologiaFactory [code]"]
    class code_t12["ErrorActualizacionTipologiaFactory [code]"]
    code_t0 --> code_t1
    code_t0 --> code_t11
    code_t2 ..|> code_t1
    code_t2 --> code_t2
    code_t2 --> code_t3
    code_t2 --> code_t11
    code_t4 ..|> code_t3
    code_t4 --> code_t9
    code_t4 --> code_t7
    code_t4 --> code_t5
    code_t6 ..|> code_t5
    code_t8 ..|> code_t7
    code_t10 ..|> code_t9
    code_t10 --> code_t7
    code_t10 --> code_t5
    code_t12 ..|> code_t11
    code_t12 --> code_t12
```
