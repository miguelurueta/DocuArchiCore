# 28-Clases-TramoPaginaOcr

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_TramoPaginaOcr["TramoPaginaOcr [code]"]
code_TramoPaginaOcr : +TramoPaginaOcr(NumeroPagina, InicioCaracter, LongitudCaracteres)
code_TramoPaginaOcr : +int InicioCaracter
code_TramoPaginaOcr : +int LongitudCaracteres
code_TramoPaginaOcr : +int NumeroPagina
```
