## Purpose

Garantizar que la definición exportada corresponda al punto de partida y a las opciones incorporadas explícitamente por el usuario, avisando de los campos pendientes.

## ADDED Requirements

### Requirement: RQ-01 Punto de partida coherente
El asistente SHALL cargar automáticamente el punto de partida seleccionado, preservar el anterior si falla y distinguir una plantilla importada.

#### Scenario: Seleccionar módulo nuevo desde OCR
- **WHEN** se selecciona Un módulo nuevo sin pulsar Cargar
- **THEN** la definición muestra cero menús personalizados y ningún menú OCR

#### Scenario: Importar una plantilla
- **WHEN** se importa JSON válido
- **THEN** se conserva su contenido y se identifica como importación

### Requirement: RQ-02 Borradores explícitos
El asistente SHALL impedir descarga y avance si hay una opción personalizada o perfil modificado sin incorporar, explicar cómo continuar y permitir descartar los campos de opción sin quitar nodos ya incorporados.

#### Scenario: Campos escritos sin Agregar
- **WHEN** se intenta descargar o continuar con una opción pendiente
- **THEN** se muestra un aviso y no se descarga ni prepara el destino

#### Scenario: Incorporación y modificación posterior
- **WHEN** se agrega una opción válida y se modifican después sus campos
- **THEN** la opción incorporada permanece y se exige incorporar o descartar el nuevo borrador

#### Scenario: Perfil pendiente
- **WHEN** se elige crear perfil sin pulsar Incluir perfil y se intenta avanzar
- **THEN** se exige incluirlo o seleccionar No incluir perfil

### Requirement: RQ-03 SQL personalizado e incorporación atómica
El asistente SHALL exportar los nodos incorporados del módulo nuevo sin agregar OCR; una incorporación inválida SHALL conservar la propuesta anterior y los campos para corregirlos.

#### Scenario: Grupo y pantalla personalizados
- **WHEN** se incorporan un grupo y una pantalla en un módulo nuevo y se prepara un paquete
- **THEN** el ensayo contiene sus códigos y relaciones, ningún menú o permiso OCR y finaliza con ROLLBACK

#### Scenario: Validación fallida
- **WHEN** una opción incumple la validación
- **THEN** la definición anterior permanece exportable tras descartar o corregir el borrador
