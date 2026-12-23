# Riesgos y compatibilidad SCRUM-434

No cambia el endpoint, DTO, nombres JSON ni catálogo HTTP existente. El constructor del indexador añade una dependencia interna: DI y composiciones de prueba se actualizaron juntas. Repository/Models/DTOs mantienen sus commits base; no hay migración SQL. Los archivos locales del usuario en Api se preservan.

La lectura preparada consulta únicamente persistencia; no compara el archivo físico original. La fidelidad a cambios físicos depende de los eventos/versiones comunes. Esto evita OCR/parser/acceso físico online, pero no certifica invalidaciones físicas que el núcleo aún no haya publicado.

La salida tiene límites de documentos, fragmentos, caracteres y 4000 tokens estimados; no garantiza entregar todo el OCR de un radicado grande. Las E2E comprueban igualdad con cada chunk de los fixtures pequeños y registran truncated. La consulta común lee el conjunto acotado del archivo, valida integridad y selecciona referencias; no incorpora un motor de búsqueda ni paginación pública adicional.

Dos lecturas concurrentes con cambios de revisión se rechazan completamente; el consumidor no debe tratar ese conflicto como documento vacío. La política de preparación apagada no bloquea resultados comunes existentes ni concede permisos. Exclusión o ausencia no crea un job desde la lectura.

La integración del adaptador con HTTP/tool sigue en SCRUM-435. Pruebas internas y E2E con composición real no prueban esa futura integración. Las pruebas de interfaz visual frontend tampoco forman parte de esta implementación.

Validación documental y LEG son locales; no se añaden tareas documentales a CI. La publicación requiere CI de los repositorios con código y reconstrucción final de Core; no se declara terminada hasta conservar sus resultados. Historial previo: SCRUM-431 contratos/resolución, SCRUM-432 persistencia y SCRUM-433 indexación/reconciliación.
