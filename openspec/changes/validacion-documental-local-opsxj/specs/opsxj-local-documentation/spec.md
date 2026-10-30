## Purpose

Comprobar localmente al cierre de OPSXJ que la documentación existente coincide estructuralmente con el código revisado, sin añadir trabajo a CI ni alterar la aplicación.

## ADDED Requirements

### Requirement: RQ-01 Alcance documental explícito
El control SHALL exigir repositorios, fuentes incluidas, exclusiones justificadas y diagramas/documentos requeridos independientes del inventario encontrado.

#### Scenario: Eliminación simultánea
- **WHEN** se elimina un diagrama y su entrada del contrato
- **THEN** falla por faltar un diagrama requerido en la lista independiente

### Requirement: RQ-02 Símbolos e inventario reales
La validación SHALL contrastar inventario, tipos, interfaces, métodos, funciones, constructores y DTOs con análisis estructural/semántico, incluyendo propietario, sobrecarga, parámetros, retornos y propiedades.

#### Scenario: Firma o propietario incorrectos
- **WHEN** un símbolo documentado cambia de propietario, tipo de parámetro o retorno
- **THEN** falla indicando archivo, símbolo y motivo

#### Scenario: Código sin inventariar
- **WHEN** aparece un miembro dentro del alcance que falta en el contrato o tabla
- **THEN** falla sin declarar inventario completo

### Requirement: RQ-03 Diagramas y casos de uso trazables
La prueba SHALL analizar sintaxis de diagramas, resolver referencias de código y justificar actores/conceptos; SHALL verificar la estructura y referencias de los casos de uso.

#### Scenario: Diagrama inválido o actor sin clasificar
- **WHEN** hay sintaxis inválida, llamada inexistente o elemento sin clasificación
- **THEN** falla con diagnóstico concreto

#### Scenario: Casos de uso incompletos
- **WHEN** falta una sección del caso de uso, su documento o un símbolo referenciado
- **THEN** falla sin afirmar cobertura de comportamiento

### Requirement: RQ-04 Evidencia local vigente
El control SHALL registrar evidencia local y reutilizarla solo si todos los insumos revisados mantienen sus hashes; SHALL distinguir exportación de inventario y validación aprobada.

#### Scenario: Resultado reutilizable
- **WHEN** una validación anterior pasó y no cambiaron sus entradas
- **THEN** el cierre reutiliza el resultado sin repetir Roslyn ni Mermaid

#### Scenario: Cambio posterior
- **WHEN** cambia fuente, documento, contrato o validador
- **THEN** invalida el resultado previo y vuelve a comprobar

### Requirement: RQ-05 Cierre OPSXJ local
Los cambios nuevos SHALL incorporar tarea y control final local antes de publicar; SHALL conservar artefactos históricos y no añadir trabajo a CI.

#### Scenario: Publicación sin contrato o validación
- **WHEN** el cambio adopta la política y falta alcance o el control falla
- **THEN** se bloquea publicación en modo arquitectónico required

#### Scenario: Revisión local explícita
- **WHEN** se ejecuta docs-review sobre una carpeta que declara contrato local
- **THEN** se ejecutan las comprobaciones estructurales y se informa el reporte local

### Requirement: RQ-06 Límites honestos
El resultado SHALL declarar alcance, exclusiones, pendientes y límites estructurales sin certificar fidelidad completa del comportamiento ni totalidad de casos de uso.

#### Scenario: Componente pendiente
- **WHEN** quedan componentes o validaciones pendientes
- **THEN** se enumeran y no se emite PASS completo
