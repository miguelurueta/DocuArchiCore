## ADDED Requirements

### Requirement: RQ-40 Perfiles del origen consultados para elegir
El constructor portable SHALL mostrar instalación de consulta, búsqueda y selector de perfiles en modos definir y requerir. SHALL consultar páginas completas mediante el contrato /local/consultas existente, sin endpoints nuevos; mostrar nombre/código/estado, excluir capacidad reservada y bloquear inactivos. El origen de consulta SHALL ser contexto local no serializado ni confundido con destino final. Fallo/cambio de origen SHALL retirar catálogo anterior sin borrar la definición ni incorporar perfiles automáticamente.

#### Scenario: Seleccionar perfil existente
- **WHEN** el operador consulta y elige un perfil activo
- **THEN** código/nombre/descripción se completan como borrador y todavía debe pulsar Incluir perfil

### Requirement: RQ-41 Equivalencia según contrato vigente
Seleccionar un candidato SHALL NOT certificar equivalencia. En definir SHALL conservar sus textos reales y validar equivalencia al preparar cada destino; permisos adicionales incompatibles siguen bloqueando. En requerir SHALL conservar nombre/descripción/permisos adicionales del destino y no crear el perfil. Nombre y descripción del borrador nuevo/definir SHALL ser visibles; descripción importada no se reemplaza por texto fijo. Incluir SHALL exigir descripción válida del contrato vigente; si el candidato tiene descripción vacía, SHALL orientar a Reutilizar sin modificar el contrato servidor. Código manual/JSON y No incluir perfil SHALL seguir disponibles; no asignar usuarios.

#### Scenario: Perfil con permisos adicionales
- **WHEN** se reutiliza un perfil activo que ya contiene permisos fuera de la plantilla
- **THEN** el plan conserva esos permisos; el mismo candidato en definir se rechaza por el contrato de equivalencia vigente

### Requirement: RQ-42 Lista escalable y segura
La búsqueda SHALL usar código/nombre/descripción sin distinguir mayúsculas/acentos y acotar opciones visibles con aviso de total, manteniendo selección explícita. La consulta SHALL ser atómica en UI: no ofrecer resultados parciales si falla una página. Los datos SHALL insertarse como texto, controles etiquetados y ayudas visibles, sin desbordar320px ni exponer secretos. El servidor SHALL seguir revalidando en el destino.

#### Scenario: Segunda página y fallo
- **WHEN** hay más de200 perfiles o falla la lectura posterior
- **THEN** un perfil de la última página es localizable al completar la consulta; una lectura fallida deja el selector vacío y mensaje de reintento sin alterar la plantilla
