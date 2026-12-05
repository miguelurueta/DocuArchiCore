## 1. Implementación

- [x] 1.1 [M] Actualizar identidad automática en modelos portable y previo; contrato reservas opcionales/vacías, rechazar PK manual. Áreas ConfiguracionRbac/DesplieguesRbac/PlanRbac; D-01/D-03, RQ-01/RQ-03. Verificación componentes y planes sin IDs aplicables.
- [x] 1.2 [M] Adaptar registros/guards/verificación SQL y comprobar AUTO_INCREMENT/UNIQUE sin fijar contador. Áreas PaquetesSql/ConsultasRbac; D-01/D-02, RQ-01/RQ-02/RQ-04. Verificación Docker rollback/replay/destinos distintos y esquema incompatible.
- [x] 1.3 [M] Eliminar controles/ayudas de reservas en ambos modos y mantener confirmaciones. Áreas HTML/JS/informe; D-03, RQ-03/RQ-04. Verificación navegador y paquete descargable.

## 2. Validación y entrega

- [x] 2.1 [L] Actualizar fixtures/casos al DDL real, ejecutar Docker/HTTP/browser y errores Production. D-04, RQ-01..04. Verificación resultados observados, no DB real.
- [x] 2.2 [M] Documentar contratos, inventario/diagramas/casos y revisión ERR-01..08 con hashes en carpeta propia. D-04, RQ-04. Verificación enlaces y evidencia vigente; LEG C# no aplica.
- [x] 2.3 [S] Iniciar instancia nueva con módulos actualizados para el operador y verificar recursos. D-03, RQ-03. Verificación enlace de inicio nuevo, sin modificar datos reales.
