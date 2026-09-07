# Riesgos y compatibilidad

## Compatibilidad

El cambio es aditivo y mantiene MySQL legacy. El catálogo central acepta únicamente `RADICADO`, `ENLASE`, `NUMERORADICA` y `RECIBOCAJA`. El endpoint previo de listado conserva su contrato y scopes.

## Riesgos

- Configuraciones con cero o varios campos de radicado se rechazan para evitar consultas ambiguas.
- Tablas Workflow dinámicas sólo se usan después de validar identificadores.
- Una instalación con otro nombre legacy requerirá ampliar explícitamente el catálogo y aportar evidencia.
- La E2E depende de datos reales disponibles y por eso se ejecuta localmente.

## Rollback

Revertir los commits/PR de contexto por repositorio en orden inverso: API, Services, Repository, DTOs y Models. No hay migraciones de esquema ni datos que deshacer. El endpoint existente de listado continúa siendo compatible aun si se retira el nuevo inicializador.
