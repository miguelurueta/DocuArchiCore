# 09-Clases-DisponibilidadPersistidaDocumento

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_DisponibilidadPersistidaDocumento["DisponibilidadPersistidaDocumento [code]"]
code_DisponibilidadPersistidaDocumento : +DisponibilidadPersistidaDocumento(Estado, Motivo, Version, Extraccion, Fragmentos, PuedePreparar, Sello)
code_DisponibilidadPersistidaDocumento : +string Estado
code_DisponibilidadPersistidaDocumento : +stringNullable Extraccion
code_DisponibilidadPersistidaDocumento : +IReadOnlyList~ReferenciaFragmentoComun~ Fragmentos
code_DisponibilidadPersistidaDocumento : +stringNullable Motivo
code_DisponibilidadPersistidaDocumento : +bool PuedePreparar
code_DisponibilidadPersistidaDocumento : +string Sello
code_DisponibilidadPersistidaDocumento : +stringNullable Version
class code_DisponibilidadPersistidaProcesamientoService["DisponibilidadPersistidaProcesamientoService [code]"]
code_DisponibilidadPersistidaProcesamientoService : +DisponibilidadPersistidaProcesamientoService(intenciones, politicas, despachos, trabajos, referencias, opciones, preparaciones)
code_DisponibilidadPersistidaProcesamientoService : +ConsultarDisponibilidadPersistidaAsync(identidad, limiteFragmentos, cancelacion) Task~DisponibilidadPersistidaDocumento~
class code_IDisponibilidadPersistidaProcesamientoService["IDisponibilidadPersistidaProcesamientoService [code]"]
<<interface>> code_IDisponibilidadPersistidaProcesamientoService
code_IDisponibilidadPersistidaProcesamientoService : +ConsultarDisponibilidadPersistidaAsync(identidad, limiteFragmentos, cancelacion) Task~DisponibilidadPersistidaDocumento~
class code_ReferenciaFragmentoComun["ReferenciaFragmentoComun [code]"]
code_ReferenciaFragmentoComun : +ReferenciaFragmentoComun(Id, Archivo, Pagina, Orden)
code_ReferenciaFragmentoComun : +string Archivo
code_ReferenciaFragmentoComun : +string Id
code_ReferenciaFragmentoComun : +int Orden
code_ReferenciaFragmentoComun : +intNullable Pagina
code_DisponibilidadPersistidaDocumento --> code_ReferenciaFragmentoComun
code_DisponibilidadPersistidaProcesamientoService ..|> code_IDisponibilidadPersistidaProcesamientoService
```
