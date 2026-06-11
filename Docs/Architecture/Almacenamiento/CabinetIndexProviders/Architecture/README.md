# Documentos de arquitectura - Cabinet Index Providers

Esta carpeta contiene los documentos base de arquitectura para la construccion extensible de indices de gabinete.

## SCRUM-267 - Contrato estable

La arquitectura base ya cuenta con la extension opcional `CabinetIndexSeed`.
Los providers especificos deben usar:

```text
CabinetIndexProviderExecutionContext = CommonContext + SpecializedPayload
```

`CabinetIndexSeed.Payload` no reemplaza datos comunes del contrato de
almacenamiento. La salida final para el StorageEngine es
`StorageContext.EffectiveCamposIndexacion`.

## Visor grafico

Si el visor Markdown no renderiza Mermaid, abrir en navegador:

```text
Diagramas-Graficos.html
```

Ese archivo muestra la representacion grafica de los diagramas principales.

## Documentos

| Archivo | Proposito |
| --- | --- |
| `Diagramas-Graficos.html` | Visor HTML para ver diagramas Mermaid renderizados graficamente. |
| `01-Requerimientos.md` | Requerimientos funcionales, no funcionales, restricciones y criterios de aceptacion. |
| `02-Arquitectura.md` | Arquitectura objetivo, ubicacion en el flujo real y reglas de responsabilidad. |
| `03-Diagrama-Casos-Uso.md` | Casos de uso y diagrama Mermaid. |
| `04-Diagrama-Clases.md` | Contratos, resolvers, providers, policies y validadores. |
| `05-Diagramas-Secuencia.md` | Secuencia principal y escenarios con integracion/API externa. |
| `06-Diagramas-Estado.md` | Estados de resolucion, construccion, validacion y error. |
| `07-Deuda-Tecnica-Revision.md` | Hallazgos de deuda tecnica, correcciones aplicadas y deuda aceptada. |
