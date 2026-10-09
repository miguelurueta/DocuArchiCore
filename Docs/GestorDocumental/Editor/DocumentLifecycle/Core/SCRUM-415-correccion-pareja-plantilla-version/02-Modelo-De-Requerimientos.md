# Modelo de requerimientos

## Objetivo

Mantener una pareja plantilla/versión coherente durante todo el ciclo resolve/full-save.

## Actores

- Cliente frontend autenticado.
- API pública `DocuArchi.Api`.
- Base de datos empresarial seleccionada por el claim.

## Precondiciones

JWT válido, claim `defaulalias`, contexto activo, entidad positiva y tarea positiva para modo initial.

## Postcondiciones

Una respuesta exitosa contiene ambos valores nulos o ambos positivos; full-save persiste o preserva la misma pareja.

## Reglas

No se infiere el ID desde el código fuera del inicializador, no se aceptan parejas parciales y el actor proviene del JWT.

## Criterios de aceptación

Pruebas focales, contrato documental, build y E2E real deben aprobar sin duplicar endpoints o repositorios.

## Fuera de alcance

Migraciones, corrección masiva de datos, cambios frontend, nuevas rutas y cambio de plantilla durante update.

| ID | Requerimiento | Evidencia |
|---|---|---|
| RQ-01 | Resolve exitoso entrega ambos valores nulos o ambos positivos | `ServiceResolveEditorDocumentContractTests` |
| RQ-02 | Initial conserva el ID y la versión realmente seleccionados | `ServiceInitialContentEditorTests` |
| RQ-03 | Full-save rechaza parejas parciales/no positivas antes de conectar | `ServiceFullSaveEditorDocumentTests` |
| RQ-04 | Rutas, autorización, JSON camelCase y `AppResponses<T>` permanecen compatibles | pruebas de controllers |
| RQ-05 | La verificación real recorre initial, create y existing con la misma pareja | escenario E2E reutilizado de SCRUM-413 |
| RQ-06 | Símbolos documentados resuelven estructuralmente contra assemblies compilados | `Scrum413DocumentationContractTests` parametrizada |

## Casos de uso

### CU-01 Resolver contenido inicial

- Actor: cliente autenticado.
- Precondiciones: claim `defaulalias`, contexto y entidad válidos, `idTareaWf > 0`.
- Flujo: controller valida; resolve delega al inicializador; el inicializador selecciona definición, versión activa e hidrata HTML; resolve devuelve la misma pareja.
- Alternos: contexto inexistente, plantilla/versión ausente, tokens requeridos faltantes o pareja inválida.
- Resultado: HTTP 200 con `mode=initial` o error funcional sanitizado.

### CU-02 Guardar y volver a resolver

- Actor: cliente autenticado.
- Precondiciones: pareja nula o positiva y claims `defaulalias`/`usuarioid`.
- Flujo: el cliente transforma `templateDefinitionId` a `templateId`; full-save valida antes de abrir conexión; una consulta posterior devuelve la pareja persistida.
- Alternos: 400 por pareja inválida; 409 por conflicto de contexto, cambio de plantilla o metadata persistida incoherente.
- Resultado: documento guardado sin inferencias del cliente.
