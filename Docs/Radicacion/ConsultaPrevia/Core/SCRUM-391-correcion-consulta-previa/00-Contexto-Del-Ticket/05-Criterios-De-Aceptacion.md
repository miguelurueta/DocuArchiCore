# Criterios de aceptación

- El contrato de SCRUM-353 conserva todos sus campos y agrega `referencia` de
  forma opcional.
- `remitente` puede devolver una referencia `tercero_externo` válida.
- `destinatario` puede devolver una referencia `remitente_interno` válida y
  activa.
- Los campos ordinarios y las referencias inválidas no incluyen `referencia`.
- La llamada repetida no persiste cambios en el radicado origen.
- Pruebas unitarias, build integrado y E2E real quedan aprobados antes de
  publicar.
