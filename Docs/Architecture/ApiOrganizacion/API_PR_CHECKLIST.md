# API_PR_CHECKLIST

## Checklist bloqueante para PR de API
- [ ] Naming de ruta nuevo en minúsculas y kebab-case
- [ ] Dominio asignado correctamente (Radicacion, Workflow, GestorDocumental, GestionCorrespondencia)
- [ ] Claims requeridos documentados y validados
- [ ] Envelope AppResponses<T> preservado
- [ ] Sin cambios de contrato en endpoints legacy existentes
- [ ] Sin cambios de rutas legacy existentes
- [ ] Inventario API_INVENTORY_LEGACY.md actualizado
- [ ] Matriz API_ROUTE_CANONICAL_MATRIX.md actualizada cuando aplique
- [ ] Evidencia de build (dotnet build) adjunta
- [ ] Evidencia de pruebas (dotnet test o justificación de no ejecución) adjunta
- [ ] Swagger actualizado (tags, summary, description) sin impacto funcional
- [ ] No impacto frontend validado
