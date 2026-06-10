# PROMPT-06 - Pruebas del provider RADICACION

## Rol

Actua como ingeniero senior .NET. Agrega pruebas enfocadas en reglas de precedencia, sin depender de base de datos real salvo que el repositorio ya tenga infraestructura de integracion.

## Casos minimos

1. Con expediente relacionado:
   - expediente retorna area/serie/subserie;
   - front retorna tipo documental;
   - resultado combina expediente + tipo documental frontend.

2. Sin expediente, con documento origen:
   - documento origen retorna area/serie/subserie y tambien otro tipo documental;
   - resultado toma area/serie/subserie del documento origen;
   - resultado conserva tipo documental del frontend.

3. Sin expediente ni documento origen:
   - resultado usa seed frontend;
   - falla si falta campo obligatorio de gabinete.

4. Provider intenta pisar `IdTipoDocumento`:
   - merge conserva frontend;
   - warning registrado.

5. Provider intenta pisar `NombreTipoDocumento`:
   - merge conserva frontend;
   - warning registrado.

6. Campo obligatorio queda vacio despues del merge:
   - `CabinetIndexValidationService` falla antes de transaccion.

7. Fuente frontend/request sin provider:
   - comportamiento actual se mantiene.

## Tarea

- Crear mocks/fakes de repositorios de RADICACION.
- Probar provider aislado.
- Probar merge/politica.
- Probar integracion liviana del orchestrator si existen tests equivalentes.

## Restricciones

- No usar datos productivos.
- No depender de orden accidental de diccionarios; validar por nombre fisico/logico.
- No afirmar exito solo por ausencia de excepcion; validar campos efectivos.

## Criterios de aceptacion

- Las reglas de prioridad quedan cubiertas.
- Tests nombran explicitamente expediente, documento origen y tipo documental frontend.
- No se abre transaccion durante construccion de indices.

