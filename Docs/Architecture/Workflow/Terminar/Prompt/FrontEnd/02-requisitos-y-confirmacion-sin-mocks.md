# Prompt FE-02 — Requisitos y confirmación sin mocks

## Rol

Actúa como desarrollador frontend React/TypeScript senior. Convierte la selección de conector del preview en una preparación de transición segura y declarativa dentro de Radicación / Documentos. No implementes todavía `POST /terminaciones`.

## Dependencias

- FE-01 integrado.
- Backend Prompt 02 disponible con `ConnectorRuleSet`, violaciones y definición de parámetros funcionales permitidos.
- Decisión documentada sobre cómo una respuesta del editor pasa de borrador local a evidencia persistida que el backend pueda validar.

Si el contrato no describe un dato que una regla necesita, mostrarlo como requisito no resuelto y bloquear la confirmación; no adivinar un campo, una opción o un valor por defecto.

## Objetivo

Agregar, junto al `AppTable` reutilizable de transiciones que consume `CapDocument`, una preparación basada en datos reales: requisitos del conector seleccionado, información contextual confirmada y un resumen de intención. La interfaz puede orientar al usuario, pero la validación definitiva continúa en backend.

## Alcance

1. Mantener la composición de selección/preparación dentro de `src/modules/Workflow/Terminar/`; el adaptador de Radicación sólo aporta la ubicación visual y reacciona al resultado. Mantener HTTP en services y estado remoto en hooks.
2. Renderizar exclusivamente las reglas y parámetros declarados por `ConnectorRuleSet`: respuesta, anexos, firma, autorización, expediente, copias, balance y política de Radicación cuando estén soportados por contrato.
3. Reutilizar las fuentes existentes de adjuntos y gabinete sólo como representación visual; no considerar un archivo local o un editor sin persistir como regla satisfecha.
4. Incorporar un resumen de confirmación con tarea, nombre de conector, tipo y requisitos. Los textos, destino o correos deben provenir del contrato seguro, no de constantes locales.
5. No crear ni trasladar valores estáticos para radicado, fecha, destinatario, opciones o certificado local. Las etiquetas y datos del nuevo flujo vienen únicamente de contratos de Radicación/Workflow autorizados.
6. Mantener `Automatico` y `Reasignacion` sin acción de confirmación. Para `Final`, preparar sólo la presentación; la escritura pertenece a FE-04.
7. Si el preview se invalida, cambia la tarea o cambia el conector, descartar la preparación anterior y volver a requerir selección explícita.

## Datos que nunca deben construirse en React

- alias, usuario efectivo, ruta, actividad origen/destino, estado o permiso;
- estado de feature flag, modo de consistencia, configuración de correo o destinatarios derivados;
- tipos de respuesta, prioridades, firmas o emails por constantes locales, salvo que el API los devuelva como opciones autorizadas;
- evidencias de firma, anexo, autorización o respuesta que el API no pueda volver a verificar.

## Experiencia y accesibilidad

- Asociar cada requisito bloqueante a texto accesible y a su control si existe.
- Deshabilitar la confirmación cuando falte requisito visible o exista violación estructurada.
- Mantener foco, Escape/cancelación y navegación por teclado con los componentes `AppModal`, `AppInputSelect`, `AppCheckbox`, `AppInputTags` y `AppButton` existentes cuando correspondan.
- Indicar que el servidor volverá a validar al confirmar; no prometer éxito por una validación de cliente.

## Pruebas requeridas

- Mapeo de cada requisito contractual a su estado visual.
- Un requisito no configurado, indeterminado o no soportado bloquea la confirmación de forma segura.
- No se renderizan valores estáticos del modal anterior como datos operativos.
- Al cambiar tarea, preview o conector se elimina el estado de formulario obsoleto.
- Accesibilidad de errores, foco de modal y acciones de cancelar.

## Criterios de aceptación

- La UI representa requisitos declarativos, no reglas de negocio duplicadas.
- El modal no crea confirmaciones de envío/correo/certificados locales.
- No existe aún un POST de terminación en este corte; tampoco se modifica la carga, captura o visualización de documentos ya existente.
- Las brechas de contrato o persistencia quedan bloqueadas y documentadas, no ocultas por mocks.
