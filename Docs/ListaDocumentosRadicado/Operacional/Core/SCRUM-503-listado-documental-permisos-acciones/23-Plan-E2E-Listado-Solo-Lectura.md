# SCRUM-503 — Corrida real supervisada del listado

Actualización 029: plan ejecutado con autorización del usuario; [55 comprobaciones reales PASS](24-Resultados-E2E-Reales.md). Manifiesto completado con cinco orígenes y perfiles existentes. Se retiraron únicamente los trabajos automáticos del host temporal; no se sustituyeron los servicios de la API. Las indicaciones de preparación que siguen se conservan como procedimiento y no representan el estado actual.

Se prepara [manifiesto](E2E/manifest-listado-solo-lectura.json) y [runner acotado](../../../../../Tools/e2e-agent/run-scrum503-listado-readonly.cjs). No se han ejecutado login, API real o SQL de negocio en esta preparación. Los datos y la supervisión aún no están acordados; no se marca 6.7 o E2E PASS. El modo --plan solo lee el manifiesto y no utiliza credenciales ni red.

Aplicar la aclaración 17: esta API entrega datos y menú, mientras cada módulo realiza sus validaciones. La corrida backend verifica contexto, menú, contrato y aislamiento. No ejecuta ninguna opción, no valida políticas de negocio de módulos ni necesita mutaciones documentales. La integración de navegador y los ejecutores pertenecen a la entrega frontend/módulos separados descrita en 22; no se atribuyen al PASS del listado.

Antes de iniciar: checkpoint nativo development verificado y API sirviendo los commits revisados; usuario presente supervisando; referencias reales seleccionadas/aprobadas para WF/RA/PR/DA/MIG. El perfil carolina existe en config.local.json y se reutiliza sin copiar contraseñas/tokens al manifiesto. Confirmar el actor al iniciar, sin asumir equivalencia de identidades GD/RA/DA/WF. Producción utiliza un registro real con su expediente; no existe caso válido PR sin expediente en este plan.

Cada fixture declara un ID técnico de caso, approved=true, request con campos permitidos del origen y expected.NombreGabinete/Ids. PR incluye expected.IdExpediente y puede usar redundancias de gabinete/documento para desambiguar la clave compuesta. MIG conserva su ID unsigned como cadena. WF/RA llevan las referencias de tarea/radicado ya acreditadas por sus módulos. expected.Ids debe ser no vacío y concordar con SQL independiente antes de contrastar HTTP; no se acepta cero filas como prueba positiva.

Por cada origen: ambas fachadas × IncludeConfig true/false × consulta normal/filtro de relación malicioso. Verificar HTTP200, IDs y total por SQL independiente, Id/RowId, Values/Cells, contexto/origen con CanDelete=false, cinco opciones operacionales y solo versiones en Consulta v2, sin DocumentActions/capacidades nuevas. Verificar también 400/Code/requestId por versión inválida, 401 sin JWT y OpenAPI con campos nuevos de entrada y exclusión de los internos JsonIgnore.

El runner solo permite POST a las dos queries del listado, login existente, GET de OpenAPI y SELECT de referencias/IDs. SQL nunca modifica datos; el login puede registrar su sesión mediante el mecanismo normal. Las credenciales se leen del archivo privado y de las conexiones existentes por alias acreditado, sin mostrarlas. El reporte contiene únicamente IDs acordados, conteos, menú, status/Code/requestId y hashes HTTP; no cuerpo documental, SQL del proveedor o token. Publicar una copia sanitizada y SHA256 por escenario al terminar. La falta de un origen produce PARTIAL, no PASS completo.

El caso de MySQL1146 y la sanitización Production ya tienen evidencia 025 en contenedor desechable. No inducir fallos de proveedor en servicios compartidos para repetirlos. Los resultados de tests aislados, API real, navegador y operaciones de módulos se registran por separado.

Preparación ejecutable:

```powershell
node Tools/e2e-agent/run-scrum503-listado-readonly.cjs --plan
```

Solo después de la confirmación de supervisión y de completar los datos aprobados:

```powershell
node Tools/e2e-agent/run-scrum503-listado-readonly.cjs --run --supervised
```

Esta preparación no cambia el catálogo de permisos, almacenamiento, expediente o estado de firma y no reutiliza PASS de los SCRUM anteriores.
