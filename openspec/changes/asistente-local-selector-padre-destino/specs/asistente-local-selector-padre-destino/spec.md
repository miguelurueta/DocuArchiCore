## Purpose

Permitir que una persona consulte los menús del destino y seleccione por nombre y ubicación el grupo administrativo donde quiere agregar una pantalla o subgrupo, preservando plantillas portables.

## ADDED Requirements

### Requirement: Consultar grupos y elegir ubicación
El asistente SHALL permitir seleccionar una conexión aprobada y consultar explícitamente su menú, mostrando contenedores administrativos visibles con jerarquía válida, su ubicación y sus opciones directas. SHALL incluir raíz y contenedores de la definición y completar el código padre al seleccionar.

#### Scenario: Ampliar grupo existente
- **WHEN** la persona consulta el destino y selecciona Terceros
- **THEN** ve su ubicación/opciones y puede agregar una pantalla o subgrupo sin escribir su código ni recrear Terceros.

#### Scenario: Elegir grupo aún propuesto
- **WHEN** agrega un contenedor a la definición
- **THEN** puede elegirlo como ubicación de otra opción antes de aplicar SQL.

### Requirement: Aislamiento de destinos y fallos
El asistente SHALL mantener el catálogo vinculado a la conexión consultada, borrar datos anteriores al cambiar destino o fallar lectura, no ofrecer respuesta parcial y preservar la validación de dependencias backend. Consultar SHALL ser una operación de lectura; JSON SHALL conservar solo códigos portables.

#### Scenario: Cambiar conexión con nombres repetidos
- **WHEN** cambia desde una conexión consultada a otra
- **THEN** no puede seleccionar datos de la conexión anterior, la consulta/plan usan la elegida y el catálogo anterior no reaparece si falla la nueva consulta.

#### Scenario: Excluir ubicaciones incompatibles
- **WHEN** el catálogo contiene pantallas, nodos ocultos/no ADM, huérfanos o ciclos
- **THEN** esos nodos no se ofrecen como contenedores de destino.

### Requirement: Ayuda y compatibilidad del recorrido
La ayuda SHALL explicar consulta, selección, código completado y permisos de ancestros. La implementación SHALL conservar modo avanzado/importación, perfiles, confirmaciones y los cinco archivos SQL existentes, con navegación de teclado y ancho320.

#### Scenario: Crear y exportar desde ubicación seleccionada
- **WHEN** se agrega la opción, se prepara destino y se confirma revisión
- **THEN** el plan conserva el padre existente y el paquete mantiene cinco archivos y ensayo ROLLBACK sin aplicar SQL.
