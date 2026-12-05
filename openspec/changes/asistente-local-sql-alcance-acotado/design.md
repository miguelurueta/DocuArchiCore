## Decisions

### D-01 Cierre de dependencias

Obtener-SnapshotAlcancePlanRbac selecciona filas por claves del plan y referencias lógicas. Incluye ancestros completos, ocupación de rutas involucradas, relaciones completas de esos menús, perfiles declarados y sus permisos, y actores/usuario solicitados. Las membresías activas de perfiles compartidos con permisos añadidos se representan como conjuntos de IDs, sin volcar auditoría ni datos de personas ajenas. Incluir referencias ausentes como ausencia verificable; no depender de conteos globales.

### D-02 Un alcance para runtime y SQL

Al exportar comparar proyecciones inicial/actual en lugar del snapshot global; al verificar usar esa misma proyección para distinguir pendiente. SQL comprueba filas conservadas/actualizadas e inserciones equivalentes, conjuntos completos de relaciones por dueño y membresías revisadas. Permitir replay antes/después sin permitir vínculos extra. Mantener control explícito de rutas y dependencias externas por código. No prometer aislamiento ante escrituras simultáneas fuera de la ventana DBA existente.

### D-03 SQL compacto y legible

Esquema de tablas relevantes agrupado en una comparación de columnas por tabla mediante filas derivadas UNION ALL; sin GROUP_CONCAT ni límites de truncado. Base/versión, InnoDB, AUTO_INCREMENT e índices únicos requeridos se conservan. Literales ASCII imprimibles sin barra inversa usan comillas SQL duplicadas; Unicode/barras/controles conservan CONVERT hexadecimal, compatible con NO_BACKSLASH_ESCAPES. No sustituir por cadenas concatenadas sin escape.

### D-04 Contratos y evidencia

No cambian bodies/envelope/estados/códigos HTTP. Un cambio ajeno ya no es motivo de 409; cambios de dependencias, vínculos, identidad, permisos y miembros relevantes siguen rechazados. No repetir operaciones ni cambiar intención de plantilla; cuatro archivos y ensayo ROLLBACK permanecen. Revisión ERR existente, pruebas HTTP Production sanitización/causa/correlación y Docker real con fixtures. Documentación propia incremental PS y hashes; LEG C# no aplica.

## Risks

Omitir dependencias puede permitir cambios no revisados: pruebas explícitas de ancestros, rutas ocupadas, relaciones extra, perfiles/miembros/actores e inserciones equivalentes son obligatorias. El archivo previo del operador permanece intacto y debe regenerarse con proceso nuevo. El modo de ventana controlada y detenerse ante error siguen vigentes; no se crea migración/ledger ni se aplica SQL real.
