# Resumen de SCRUM-506

Se implementan dos POST bajo /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/permisos/{permisoCodigo}: asignar y revocar. Las políticas ADM_RBAC_ASIGNAR y ADM_RBAC_REVOCAR son distintas y se revalidan en la base de destino dentro de la unidad de escritura compartida.

Asignar crea/reactiva una concesión con UTC y actor del servidor. Revocar cambia solo activo y conserva la autoría de asignación. No-op y replay son resultados exitosos auditados; un conflicto de expectativa/key es 409 y nunca implica un borrado.

El esquema existente, capacidades, alias/actor acreditados, serialización, registro durable, diagnóstico y políticas se reutilizan desde SCRUM-504/505. No se agrega DDL runtime, otra auditoría, login, menú ni concesiones de autoridad reservada. Documentación previa enlazada en README.md; esta implementación tiene carpeta propia.

Las pruebas nuevas de contrato usan JWT sintéticos únicamente para fronteras HTTP. El E2E usa login real y una API Production conectada a fixture externo. Las mutaciones de prueba no apuntan a docuarchi.
