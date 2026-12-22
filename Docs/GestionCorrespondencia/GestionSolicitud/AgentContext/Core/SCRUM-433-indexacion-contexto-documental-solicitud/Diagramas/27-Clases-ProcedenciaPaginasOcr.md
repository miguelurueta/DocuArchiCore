# 27-Clases-ProcedenciaPaginasOcr

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_ProcedenciaPaginasOcr["ProcedenciaPaginasOcr [code]"]
code_ProcedenciaPaginasOcr : +ExtraerTextoPdfPorPaginas(rutaPdf, maximoCaracteres, cancelacion) (string Texto  IReadOnlyList~TramoPaginaOcr~ Paginas)
code_ProcedenciaPaginasOcr : +ObtenerPaginasTesseract(texto, tsv) IReadOnlyList~TramoPaginaOcr~Nullable
```
