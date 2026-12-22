# 21-Clases-IOcrTextChunkService

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_IOcrTextChunkService["IOcrTextChunkService [code]"]
<<interface>> code_IOcrTextChunkService
code_IOcrTextChunkService : +ChunkAsync(ocrJobId, artifactId, text, defaultDbAlias, usuario, cancellationToken) Task~OcrTextChunkResult~
code_IOcrTextChunkService : +CrearFragmentosPorPaginaAsync(ocrJobId, artifactId, texto, paginas, alias, usuario, cancelacion) Task~OcrTextChunkResult~
```
