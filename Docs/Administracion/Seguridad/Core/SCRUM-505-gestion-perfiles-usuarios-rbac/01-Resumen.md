# SCRUM-505 — Gestión de perfiles y membresías

Implementación local de seis comandos: asignar/reactivar y revocar el perfil de una persona, crear perfil vacío/inactivo, editar sus metadatos y activar/desactivar globalmente. Se amplían dos consultas existentes: R02 ofrece una revisión opcional de impacto; R06 admite PerfilCodigo exacto. [Inventario y fichas de las ocho APIs](03-Resumen-Funcional-Apis-Y-Funciones.md).

Se reutilizan autorización vigente, ámbito acreditado, DapperCrudEngine/QueryOptions, unidad InnoDB, exclusión y registro durable de SCRUM-504. No se crean columnas, tablas, login, emisor de claims o infraestructura de errores paralela. Los nueve permisos de gestión están provisionados y verificados; esto no sustituye la autorización de cada API. SQL y evidencia manual del cambio se mantienen en esta carpeta.

Son cambios de cinco repositorios backend coordinados por Core. React queda sin cambios, SCRUM-506 conserva los comandos permiso-perfil y SCRUM-507 la implementación visual. Antecedente: [SCRUM-504](../SCRUM-504-base-segura-consultas-rbac/README.md); sus evidencias y ocho consultas intactas se enlazan y no se reescriben aquí.

Se observaron 116/116 pruebas sobre HTTP Production y MySQL 5.1.37-community en base sintética con propietario comprobado y eliminada al terminar, sin DML en docuarchi. [Resultados y límites](05-Pruebas.md). La revisión documental local acredita correspondencia estructural y contraste declarado, no despliegue productivo. CI, reconstrucción del conjunto mergeado y entrega local final requieren su propia evidencia posterior.
