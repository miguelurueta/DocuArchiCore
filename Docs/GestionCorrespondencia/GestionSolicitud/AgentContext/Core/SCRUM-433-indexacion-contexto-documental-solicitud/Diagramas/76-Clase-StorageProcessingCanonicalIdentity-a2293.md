# 76-Clase-StorageProcessingCanonicalIdentity-a2293

Atributos y operaciones declarados en el código real. Se simplifican namespaces y tipos genéricos para la vista; firmas completas, parámetros y atributos JSON en [04-Funciones.md](../04-Funciones.md). Las clases de datos sin métodos declarados muestran únicamente sus propiedades; no se inventan operaciones.

```mermaid
classDiagram
class code_class_a22933401c43["StorageProcessingCanonicalIdentity [code]"]
code_class_a22933401c43 : -UTF8Encoding Utf8
code_class_a22933401c43 : +Admission(identity, storageOperationId, operation, profileKey, profileVersion, extractorVersion) StorageProcessingCanonicalKey
code_class_a22933401c43 : +CalcularVersionPerfilOffice(perfil, motor, maximoBytes, maximoPaginas) string
code_class_a22933401c43 : +CanonicalJson(json) stringNullable
code_class_a22933401c43 : +Document(identity) StorageProcessingCanonicalKey
code_class_a22933401c43 : +Encode(domain) StorageProcessingCanonicalKey
code_class_a22933401c43 : +Hash(value) string
code_class_a22933401c43 : -IdentityFields(identity) string[]
code_class_a22933401c43 : +Intent(identity, contentVersion, operation, profileKey, profileVersion, extractorVersion) StorageProcessingCanonicalKey
code_class_a22933401c43 : +Manifest(identity, contentVersion) StorageProcessingCanonicalKey
code_class_a22933401c43 : +Number(value) string
code_class_a22933401c43 : +Policy(scope, cabinet) StorageProcessingCanonicalKey
code_class_a22933401c43 : +ProfileVersion(p, e, maxBytes, maxPages) string
code_class_a22933401c43 : +Required(value, max) string
code_class_a22933401c43 : +RequireEquivalent(expected, actual) void
code_class_a22933401c43 : -WriteCanonical(writer, value) void
note for code_class_a22933401c43 "Funcion local de ProfileVersion: Bool(b)"
```

Función local del cuerpo de `ProfileVersion`, representada como nota y conservada en el inventario; no es un método de instancia declarado por la clase: `ProfileVersion.Bool(b: bool): string`.
