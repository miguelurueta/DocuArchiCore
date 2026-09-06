# Prompt 01 — Baseline y contratos neutrales V2

## ROL ESPERADO

Actúa como arquitecto .NET responsable de definir fronteras estables y verificables antes de construir adaptadores.

## CONTEXTO

La infraestructura actual se apoya en MySQL 5.1 y en `DapperCrudEngine + QueryOptions`. V2 coexistirá con ella sin migración masiva. Consulta toda la exploración MultiMotor, especialmente requerimientos, clases y el Programa A del plan detallado.

Decisión tecnológica vinculante: aplicar `Exploracion/08-ADR-Seleccion-Dapper-Para-MultiMotor-V2.md`. Los contratos deben permitir una implementación interna con Dapper sin exponer Dapper al dominio o aplicación. Entity Framework queda fuera de alcance.

## OBJETIVO

Congelar el baseline y crear los contratos neutrales mínimos de V2: identidad tipada del perfil, capacidades, conexión/sesión, comando parametrizado, executor, unidad de trabajo, dialecto, traducción de errores, health check y resultado de validación. Define contratos pequeños; evita un motor CRUD universal.

## TRABAJO REQUERIDO

- Inventariar referencias de proveedor, SQL dialectal, transacciones y composición de dependencias actuales.
- Definir invariantes, ownership de conexión/transacción y comportamiento de cancelación/dispose.
- Modelar capacidades explícitas; nunca inferirlas dispersando comparaciones de strings.
- Agregar pruebas de arquitectura que impidan referencias de proveedores desde dominio, aplicación y núcleo neutral.
- Registrar ADR de coexistencia V1/V2 y matriz requisito-contrato-prueba.

## RESTRICCIONES CRÍTICAS

- Sin implementación de proveedor ni migración de repositorios legacy.
- Sin superficie HTTP ni cambio funcional de dominio.
- SQL parametrizado; no introducir Entity Framework.
- `DapperCrudEngine + QueryOptions` solo se documenta como frontera legacy.
- No usar un service locator ni exponer `DbConnection` concreta en contratos neutrales.
- Ubicar documentación existente, actualizar documentación existente y solicitar ruta al usuario si no se encuentra.

## CRITERIOS DE ACEPTACIÓN

- Los contratos compilan sin paquetes concretos de MySQL o SQL Server.
- Estados y errores inválidos están especificados y probados.
- Las capacidades de `mysql51`, `mysql8` y `sqlserver2022` son representables sin condicionales en consumidores.
- El inventario tiene dueño y destino: conservar, encapsular o migrar después de H1.
- Gate A aprobado con evidencia revisable.

## PRUEBAS OBLIGATORIAS

Ejecutar build, unit y focal. Añadir pruebas de arquitectura/dependencias y pruebas unitarias de invariantes, cancelación y ciclo de vida. No se exigen aún conexiones físicas porque esta fase no implementa adaptadores.

## DOCUMENTACIÓN TÉCNICA

Actualizar la documentación existente y materializar la evidencia en `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/`, incluyendo `01-Resumen.md`, `02-Cambios-Tecnicos.md` y `05-Pruebas.md`. Documentar funciones, parámetros, retorno y errores, ADR, dependencias permitidas/prohibidas y trazabilidad.

## ENTREGABLE FINAL

Entregar contratos, pruebas, baseline cuantificado, ADR, deuda explícitamente diferida y evidencia del gate A. No continuar automáticamente al núcleo si el gate falla.
