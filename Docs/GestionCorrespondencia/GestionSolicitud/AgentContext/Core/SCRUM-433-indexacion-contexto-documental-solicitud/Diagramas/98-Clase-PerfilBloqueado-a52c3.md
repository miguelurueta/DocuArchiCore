# 98-Clase-PerfilBloqueado-a52c3

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_a52c343b6f2c["PerfilBloqueado [code]"]
code_class_a52c343b6f2c : +PerfilBloqueado(PerfilOcr, MotorOcr, PerfilOffice, MotorOffice)
code_class_a52c343b6f2c : +CalcularVersionPerfil(maximoBytes, maximoPaginas) string
code_class_a52c343b6f2c : +string Clave
code_class_a52c343b6f2c : +int CupoParalelo
code_class_a52c343b6f2c : +bool EsOffice
code_class_a52c343b6f2c : +long Id
code_class_a52c343b6f2c : +ulongNullable LimiteBytes
code_class_a52c343b6f2c : +intNullable LimitePaginas
code_class_a52c343b6f2c : +bool MotorActivo
code_class_a52c343b6f2c : +OcrEngineConfigNullable MotorOcr
code_class_a52c343b6f2c : +OfficeEngineConfigNullable MotorOffice
code_class_a52c343b6f2c : +bool PerfilActivo
code_class_a52c343b6f2c : +OcrProfileConfigNullable PerfilOcr
code_class_a52c343b6f2c : +OfficeProfileConfigNullable PerfilOffice
```
