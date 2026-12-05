## Purpose

Guiar a una persona sin conocimiento previo de RBAC por una interfaz web local,
con preguntas comprensibles, revisión del árbol y del impacto, y resultados
diferenciados de datos, menú visible y funcionalidad de la pantalla.

## ADDED Requirements

### Requirement: RQ-19 Recorrido íntegramente HTML
El asistente SHALL presentar preguntas, validaciones, selección de datos,
revisión, exportación y verificación desde una interfaz HTML/CSS/JavaScript puro.
El operador SHALL NOT necesitar React, Node, Vite, CDN ni editar JSON para cada
plan. La configuración de conexiones/proveedor permanece a cargo del responsable
del ambiente antes del uso.

La presentación SHALL conservar la maqueta `asistente-rbac-terminal.html`: marco
de terminal, cabecera PS, barra lateral de etapas, una pregunta por paso, botones
Anterior/Continuar, revisión con árbol y pestañas de archivos reales. Los datos
de demostración del prototipo SHALL sustituirse por lecturas del backend local.

#### Scenario: Uso normal desde el navegador
- **WHEN** el operador abre la dirección del iniciador autorizado
- **THEN** completa el recorrido y ve resultados sin responder preguntas de negocio en la terminal ni iniciar un proyecto React.

### Requirement: RQ-20 Preguntas según la operación y el estado
La UI SHALL ofrecer los recorridos OCR completo, nuevo menú, asignación existente
y verificación. SHALL pedir conexión, operación, datos del nodo/perfil pertinentes,
usuario, responsable y motivo solo cuando correspondan. SHALL mostrar estados y
preguntas condicionales reales, sin fixtures en modo real ni una pregunta de
ambiente redundante. La verificación SHALL NOT preparar escrituras.

La ayuda de cada operación SHALL explicar cuándo elegirla, qué prepara, qué
revisar y su resultado; SHALL permitir comparar las cuatro opciones. La revisión
SHALL explicar los tipos de cambio presentes con términos comprensibles y
distinguir borrador, propuesta revisable y consulta, dejando el detalle de tablas
y SQL identificado para el DBA.

#### Scenario: Nueva opción de menú
- **WHEN** se selecciona nuevo menú
- **THEN** se preguntan identidad del nodo, padre, tipo/ruta, presentación, permiso y perfil, además de la asignación individual si corresponde.

#### Scenario: Lectura o revocación
- **WHEN** se selecciona verificación o aparece una relación revocada con el perfil elegido
- **THEN** la verificación no requiere motivo de modificación y la relación revocada conserva su estado salvo solicitud explícita de reactivación.

### Requirement: RQ-21 Revisión, edición y árbol sin pérdida de contexto
La UI SHALL conservar respuestas al avanzar/retroceder, mostrar un árbol
derivado del plan y distinguir campos existentes y propuestos. SHALL mostrar
errores junto al paso y preservar el borrador ante conflicto o fallo de red.
Editar campos relevantes SHALL invalidar confirmaciones/exportaciones anteriores.

#### Scenario: Modificación de la ubicación
- **WHEN** el operador cambia padre, nombre o tipo antes de exportar
- **THEN** el árbol y resumen reflejan el cambio y la revisión anterior deja de autorizar el nuevo contenido.

#### Scenario: Fallo o conflicto al preparar el paquete
- **WHEN** el servidor informa un error o cambió el snapshot
- **THEN** las respuestas siguen disponibles y se muestran causa segura/requestId y el paso para revisar de nuevo, sin repetir una aplicación SQL.

### Requirement: RQ-22 Visibilidad y funcionalidad diferenciadas
La UI SHALL distinguir configuración de datos, permiso del menú, sesión nueva,
respuesta del menú de producto, disponibilidad de ruta React y autorización API.
SHALL informar la restricción actual ADM según contexto de sesión y la
independencia de gd.manager.configuracion para storage. SHALL NOT presentar un
permiso de menú como acceso funcional E2E ni como retirada de otros accesos.

#### Scenario: Datos correctos con pantalla pendiente
- **WHEN** la verificación de datos coincide pero la ruta no está implementada o no se ha probado
- **THEN** se informa esa condición pendiente y no se marca la pantalla como funcional.

#### Scenario: Nuevo login y contexto de producto
- **WHEN** el plan fue aplicado y se explica cómo ver el menú
- **THEN** se indica nuevo login Gestor Documental y recarga, y se aclara que Workflow/Contenedor pueden excluir los nodos ADM bajo el código actual.

### Requirement: RQ-23 Accesibilidad y presentación adaptable
La UI SHALL soportar teclado, etiquetas asociadas, errores anunciados,
estados de carga y ancho de 320px sin desbordamiento del documento. SHALL
presentar valores externos como texto, sin HTML ejecutable, y evitar doble
exportación por clics repetidos mientras una petición está pendiente.

#### Scenario: Uso en móvil y con teclado
- **WHEN** se completa el recorrido a 320px o utilizando solo teclado
- **THEN** las preguntas, acciones y errores son accesibles y el árbol/SQL no ocultan controles por desbordamiento.

#### Scenario: Contenido especial o clic repetido
- **WHEN** un nombre contiene etiquetas/comillas o se pulsa exportar varias veces durante la petición
- **THEN** se muestra como texto y no ejecuta contenido ni crea paquetes duplicados por la misma solicitud pendiente.
