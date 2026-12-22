# 83-Clase-StorageProcessingIntent-08aed

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_08aedd40e944["StorageProcessingIntent [code]"]
code_class_08aedd40e944 : +string AdmissionIdentity
code_class_08aedd40e944 : +string AdmissionKey
code_class_08aedd40e944 : +int Attempts
code_class_08aedd40e944 : +string Cabinet
code_class_08aedd40e944 : +stringNullable CanonicalIdentity
code_class_08aedd40e944 : +stringNullable ContentVersion
code_class_08aedd40e944 : +DateTime CreatedAt
code_class_08aedd40e944 : +stringNullable DedupeKey
code_class_08aedd40e944 : +long DocumentId
code_class_08aedd40e944 : +longNullable DuplicateOfId
code_class_08aedd40e944 : +string ExtractorVersion
code_class_08aedd40e944 : +long Id
code_class_08aedd40e944 : +stringNullable LastErrorCode
code_class_08aedd40e944 : +stringNullable LeaseOwner
code_class_08aedd40e944 : +DateTimeNullable LeaseUntil
code_class_08aedd40e944 : +longNullable ManifestId
code_class_08aedd40e944 : +DateTimeNullable NextAttemptAt
code_class_08aedd40e944 : +string Operation
code_class_08aedd40e944 : +string PolicySnapshot
code_class_08aedd40e944 : +string ProfileKey
code_class_08aedd40e944 : +string ProfileVersion
code_class_08aedd40e944 : +string RequestId
code_class_08aedd40e944 : +long Revision
code_class_08aedd40e944 : +string ScopeKey
code_class_08aedd40e944 : +string Status
code_class_08aedd40e944 : +DateTimeNullable UpdatedAt
```
