# SCRUM-505 — Gestión de perfiles y membresías

## Objetivo y endpoints

Permitir la gestión administrativa con seis comandos y revisión previa de impacto. Los endpoints R08, R09, R12, R13, R14 y R15 y las ampliaciones R02/R06 se detallan en el [inventario de rutas](README.md). Repositorios: DocuArchi.Api, MiApp.DTOs, MiApp.Models, MiApp.Services y MiApp.Repository; DocuArchiCore coordina documentación y evidencia.

Implementación local de seis comandos: asignar/reactivar y revocar el perfil de una persona, crear perfil vacío/inactivo, editar sus metadatos y activar/desactivar globalmente. Se amplían dos consultas existentes: R02 ofrece una revisión opcional de impacto; R06 admite PerfilCodigo exacto. [Inventario y fichas de las ocho APIs](03-Resumen-Funcional-Apis-Y-Funciones.md).

Se reutilizan autorización vigente, ámbito acreditado, DapperCrudEngine/QueryOptions, unidad InnoDB, exclusión y registro durable de SCRUM-504. No se crean columnas, tablas, login, emisor de claims o infraestructura de errores paralela. Los nueve permisos de gestión están provisionados y verificados; esto no sustituye la autorización de cada API. SQL y evidencia manual del cambio se mantienen en esta carpeta.

Son cambios de cinco repositorios backend coordinados por Core. React queda sin cambios, SCRUM-506 conserva los comandos permiso-perfil y SCRUM-507 la implementación visual. Antecedente: [SCRUM-504](../SCRUM-504-base-segura-consultas-rbac/README.md); sus evidencias y ocho consultas intactas se enlazan y no se reescriben aquí.

La última ejecución registrada acredita 206/206 pruebas y 16/16 APIs TCP sobre HTTP Production y MySQL 5.1.37-community en base sintética con propietario comprobado y eliminada al terminar. Las comprobaciones visibles sobre docuarchi tienen autorización y evidencia separadas en [validación visible](08-Validacion-Visible-Datos-Reales.md). [Resultados y límites](05-Pruebas.md). La revisión documental local acredita correspondencia estructural y contraste declarado, no despliegue productivo. CI, reconstrucción del conjunto mergeado y entrega local final requieren su propia evidencia posterior.
