# PROMPT-07 - Validacion contra legacy y documentacion

## Rol

Actua como ingeniero senior .NET. Valida la implementacion RADICACION contra el comportamiento legacy documentado y actualiza la documentacion tecnica.

## Contexto legacy validado

El `.asmx.vb` legacy no arma indices directamente; delega a `Classgestionrespuesta`.

Puntos legacy relevantes:

- `Classgestionrespuesta.Guardar_Documento_Respuesta`: arma matriz minima y llama almacenamiento.
- `ClassWorkflowDigitalizacion.Obtiene_Valores_Campos_Documento_Enlazados`: ordena valores segun campos visibles del gabinete.
- `Classgestionrespuesta.Retorna_parametros_almacenamiento_documento_permanente`: copia TRD/gestion desde documento seleccionado cuando existe.
- `Class_Ra_gabexp_relacion_index_gabinete_expediente`: permite resolver valores desde expediente por relacion default.

## Tarea

1. Documentar la diferencia intencional del nuevo flujo:

```text
Legacy: TRD puede venir del documento origen.
Nuevo RADICACION: si hay expediente, se hereda primero desde expediente.
Nuevo RADICACION: si no hay expediente, se permite fallback a documento origen.
Nuevo RADICACION: IdTipoDocumento y NombreTipoDocumento siempre vienen del frontend.
```

2. Actualizar los documentos de arquitectura afectados:
   - requerimientos;
   - arquitectura;
   - secuencia;
   - prompts generales si aplica.
3. Agregar una seccion "RADICACION - reglas de prioridad TRD".
4. Registrar decisiones de compatibilidad:
   - matriz final sigue respetando estructura visible del gabinete;
   - persistencia sigue dentro de transaccion;
   - provider no inserta ni actualiza.
5. Ejecutar pruebas relevantes y reportar resultado.

## Restricciones

- No modificar comportamiento legacy.
- No presentar fallback a documento origen como primera fuente.
- No permitir que documento origen pise tipo documental del frontend.

## Criterios de aceptacion

- Documentacion refleja la prioridad final aprobada.
- Implementacion y pruebas coinciden con la documentacion.
- Hay trazabilidad clara de por que RADICACION se aparta parcialmente del legacy.

