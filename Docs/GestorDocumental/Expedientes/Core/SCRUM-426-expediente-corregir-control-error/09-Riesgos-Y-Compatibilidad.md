# Riesgos y compatibilidad — SCRUM-426

La recuperación DB/XML sigue siendo compensatoria. Un rollback, una compensación o Dispose pueden fallar; el diagnóstico conserva el principal y señala los secundarios, sin prometer reversión. Un fallo de commit deja incertidumbre; un fallo de liberación posterior al commit requiere consultar el expediente antes de repetir POST.

La preservación de causas compartidas se limita a dos lecturas Dapper, lookup y retención. Se ejecutan regresiones de edición, retención y almacenamiento; el logger compartido de retención evita volcar la nueva cadena y conserva una respuesta serializada equivalente. Los consumidores React inspeccionados toleran Metadata y priorizan UserMessage; no se certifica compatibilidad universal ni recorrido visual de navegador.

No hay DDL, cambios de ACL, configuración IIS, payload ni nuevas rutas. Despliegue compatible: Repository → Services → API → Core; reversión en orden inverso. La clasificación usa números del proveedor y vocabulario fijo: cuando no existe una causa clasificable se informa el contexto real disponible, sin divulgar texto crudo. El incidente remoto y otras APIs permanecen fuera del alcance.
