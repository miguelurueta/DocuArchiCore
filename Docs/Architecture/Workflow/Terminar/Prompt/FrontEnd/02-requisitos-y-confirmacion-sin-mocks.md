# Prompt FE-02 — Requisitos y confirmación sin mocks

## Rol

Actúa como desarrollador frontend React/TypeScript senior. Convierte la selección de conector del preview en una preparación de transición segura y declarativa dentro de Radicación / Documentos. No implementes todavía `POST /terminaciones`.

## Dependencias

- FE-01 construido y probado como núcleo según el [orden canónico](README.md).
  FE-RT-01 realizará después la composición y activación en Radicación; no se exige
  una integración operativa previa ni se activa preview por la mera presencia de tarea.
- Contrato público de preview verificado: `Requisitos` publica `Codigo`, `Descripcion` y `Procedencia`; no publica `ConnectorRuleSet`, parámetros editables ni evaluación de cumplimiento.
- Decisión documentada sobre cómo una respuesta del editor pasa de borrador local a evidencia persistida que el backend pueda validar.

La ausencia de evaluación no significa incumplimiento. Mostrar los requisitos como información y aclarar que backend los valida al ejecutar. No inventar estados satisfecho/pendiente ni bloquear por esa ausencia. Diferir cualquier formulario o evaluación detallada hasta disponer de contrato y persistencia verificados.

## Objetivo

Agregar, junto al `AppTable` reutilizable de transiciones que consume `CapDocument`, una preparación basada en datos reales: requisitos del conector seleccionado, información contextual confirmada y un resumen de intención. La interfaz puede orientar al usuario, pero la validación definitiva continúa en backend.

`CapDocument` es el consumidor futuro de esta preparación mediante FE-RT-01. Construir
y probar el componente reutilizable ahora; completar la evidencia del consumidor en
ese corte, sin introducir dependencias de Radicación dentro del núcleo.

## Alcance

1. Mantener la composición de selección/preparación dentro de `src/modules/Workflow/Terminar/`; el adaptador de Radicación sólo aporta la ubicación visual y reacciona al resultado. Mantener HTTP en services y estado remoto en hooks.
2. Renderizar exclusivamente `Requisitos.Codigo/Descripcion/Procedencia` del DTO público, sin interpretar el código como regla ejecutable. No fabricar campos, parámetros ni evidencias; no agregar propiedades al POST de FE-03 (`idConector` y `tokenVersion`).
3. Reutilizar las fuentes existentes de adjuntos y gabinete sólo como representación visual; no considerar un archivo local o un editor sin persistir como regla satisfecha.
4. Incorporar un resumen de confirmación con tarea, nombre, destino público y requisitos
   efectivamente publicados. No exigir tipo Normal/Final: lo resuelve backend al ejecutar.
   La confirmación de transición es neutral y no promete sucesora ni finalización previa.
5. No crear ni trasladar valores estáticos para radicado, fecha, destinatario, opciones o certificado local. Las etiquetas y datos del nuevo flujo vienen únicamente de contratos de Radicación/Workflow autorizados.
6. No crear comandos específicos Automatico/Reasignacion ni inferir tipos del preview.
   FE-03 ejecuta el comando común y FE-04 presenta el resultado Final confirmado;
   este corte no ejecuta ninguno. La evaluación detallada de requisitos pendiente no
   se considera implementada por adoptar una confirmación neutral.
7. Si el preview se invalida, cambia la tarea o cambia el conector, descartar la preparación anterior y volver a requerir selección explícita.

## Datos que nunca deben construirse en React

- alias, usuario efectivo, ruta, actividad origen/destino, estado o permiso;
- estado de feature flag, modo de consistencia, configuración de correo o destinatarios derivados;
- tipos de respuesta, prioridades, firmas o emails por constantes locales, salvo que el API los devuelva como opciones autorizadas;
- evidencias de firma, anexo, autorización o respuesta que el API no pueda volver a verificar.

## Experiencia y accesibilidad

- Presentar los requisitos como información accesible, sin indicadores de cumplimiento no publicados.
- Deshabilitar ante selección ausente, `Permitida=false`, contrato estructural inválido o preview obsoleto. Un requisito informativo sin evaluación no deshabilita la confirmación. Una denegación explícita del servidor se presenta según su contrato, sin inventar violaciones detalladas.
- Mantener foco, Escape/cancelación y navegación por teclado con los componentes `AppModal`, `AppInputSelect`, `AppCheckbox`, `AppInputTags` y `AppButton` existentes cuando correspondan.
- Indicar que el servidor volverá a validar al confirmar; no prometer éxito por una validación de cliente.

## Pruebas requeridas

- Mapeo fiel de código, descripción y procedencia; no aparecen estados de evaluación inventados.
- Requisitos informativos permiten confirmación neutral; selección no permitida o invalidada la bloquea.
- Un código de requisito desconocido conserva su descripción pública y no activa lógica local.
- No se renderizan valores estáticos del modal anterior como datos operativos.
- Al cambiar tarea, preview o conector se elimina el estado de formulario obsoleto.
- Accesibilidad de errores, foco de modal y acciones de cancelar.

## Criterios de aceptación

- La UI representa requisitos declarativos, no reglas de negocio duplicadas.
- El modal no crea confirmaciones de envío/correo/certificados locales.
- No existe aún un POST de terminación en este corte; tampoco se modifica la carga, captura o visualización de documentos ya existente.
- La captura/evaluación detallada sin contrato queda diferida y documentada; no bloquea artificialmente el comando público existente. Su validación autoritativa permanece en backend.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Este corte no cambia APIs ni su manejo de errores. Aplicar el consumo compatible de errores públicos; no acreditar cumplimiento backend de [ERR-01 a ERR-08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) mediante pruebas de UI. Si se publica revisión, justificar `apiErrorReview.scope=not_applicable` para este alcance.
