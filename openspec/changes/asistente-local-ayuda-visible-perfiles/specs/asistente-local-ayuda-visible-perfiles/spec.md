## Purpose

Permitir a personas con poco conocimiento técnico construir menús y perfiles administrativos con explicaciones visibles mientras completan sus campos y un manual local consultable.

## ADDED Requirements

### Requirement: Ayuda visible por campo
El asistente SHALL mostrar propósito, ejemplo o instrucción y condición de uso junto a cada campo del recorrido de plantillas; el control SHALL asociar su ayuda de forma accesible sin alterar el dato ingresado.

#### Scenario: Preparar un perfil OCR
- **WHEN** la persona abre la definición y el apartado de perfil
- **THEN** ve ayuda para modo/código/nombre y explicación de que incluir un perfil agrupa permisos sin asignar personas.

### Requirement: Manual autónomo y contextual
El asistente SHALL ofrecer un manual HTML navegable, con los mismos textos de campos, pasos/botones, ejemplo OCR, cinco archivos y límites de asignación, que pueda consultarse por archivo local y desde el formulario sin revelar datos del destino.

#### Scenario: Consultar al diligenciar
- **WHEN** la persona abre el enlace de manual de un campo
- **THEN** el manual abre en otra pestaña en la explicación correspondiente y conserva las respuestas del formulario.

#### Scenario: Consultar sin servidor
- **WHEN** la persona abre ayuda-perfiles.html desde el equipo con sus recursos locales
- **THEN** puede leer el manual, navegar sus apartados e imprimirlo sin sesión ni red externa.

#### Scenario: Construir un módulo nuevo desde cero
- **WHEN** la persona consulta el ejemplo de Un módulo nuevo
- **THEN** encuentra valores por campo y pasos para agregar un contenedor, su pantalla y permisos, incluir un perfil después de ambas opciones, guardar la plantilla y revisar el paquete; la guía aclara que la pantalla requiere desarrollo independiente.

#### Scenario: Ampliar un módulo existente
- **WHEN** la persona consulta el ejemplo de ampliación
- **THEN** encuentra instrucciones y valores para una pantalla y un subgrupo bajo un contenedor administrativo existente, una pantalla bajo el nuevo subgrupo y la comprobación separada de permisos de los padres, sin volver a registrar el módulo existente.

### Requirement: Preservar flujo y legibilidad
La ayuda SHALL conservar planificación/exportación/confirmaciones existentes y ser legible en 320 píxeles, teclado y modo oscuro, sin ejecutar SQL ni guardar datos personales.

#### Scenario: Crear perfil y revisar paquete
- **WHEN** la persona incluye perfil OCR, prepara destino y confirma la revisión
- **THEN** el paquete mantiene cinco archivos, ensayo ROLLBACK y asignación opcional desactivada por defecto.
