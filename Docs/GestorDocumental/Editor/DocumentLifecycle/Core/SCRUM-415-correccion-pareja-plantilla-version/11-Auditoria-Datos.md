# Auditoría de metadata

Consulta preparada de sólo lectura:

```sql
SELECT
  SUM(CASE WHEN template_id IS NULL AND template_version IS NOT NULL THEN 1 ELSE 0 END) AS id_null_version_present,
  SUM(CASE WHEN template_id IS NOT NULL AND template_version IS NULL THEN 1 ELSE 0 END) AS id_present_version_null,
  SUM(CASE WHEN COALESCE(template_id, 1) <= 0 THEN 1 ELSE 0 END) AS id_non_positive,
  SUM(CASE WHEN COALESCE(template_version, 1) <= 0 THEN 1 ELSE 0 END) AS version_non_positive
FROM ra_editor_documents;
```

Estado: pendiente de ejecución integral. El E2E sí verificó una fila temporal válida y la eliminó, pero no equivale a auditar el universo de datos. No se ejecutarán escrituras ni correcciones masivas en SCRUM-415.
