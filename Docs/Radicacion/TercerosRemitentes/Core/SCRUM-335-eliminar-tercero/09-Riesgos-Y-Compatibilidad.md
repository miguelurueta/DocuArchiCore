# Riesgos Y Compatibilidad

## Compatibilidad

- No cambia endpoints existentes de formulario, crear o editar terceros.
- No cambia nombres fisicos de tablas ni metadata de plantilla.
- Mantiene la ruta legacy-compatible `api/PlantillaRadicado`.

## Riesgos Residuales

- La eliminacion depende de que metadata tenga exactamente un campo con `IDENTI_CAMPO = 1`.
- El contrato usa body en `DELETE`; los clientes deben enviarlo explicitamente para incluir `idScript`.
- La prueba E2E requiere ambiente y datos descartables.

## Mitigaciones

- Se valida existencia unica antes de eliminar.
- El delete se filtra por primary key resuelta.
- Los errores de inconsistencia no ejecutan delete.

## Rollback

- Revertir el endpoint `DELETE /api/PlantillaRadicado/terceros/{idRegistro}` y sus metodos de service/repository si se detecta regresion critica antes de publicar.
- Mantener temporalmente el consumo legacy ASMX en clientes no migrados, ya que este SCRUM no elimina el ASMX.
- Si el problema ocurre solo en restricciones legacy, deshabilitar el consumo frontend del nuevo delete y conservar la seleccion hasta corregir backend.
- Reejecutar pruebas focales `TercerosPlantillaValidacion` y E2E live antes de reactivar el flujo moderno.
