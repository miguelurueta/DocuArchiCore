# Maqueta React — Administrador OCR de almacenamiento

Archivo para abrir: [administrador-ocr-almacenamiento.html](administrador-ocr-almacenamiento.html). Es autónomo: incluye JavaScript y CSS compilados, se abre directamente y no necesita iniciar Vite ni una API. El navegador debe permitir JavaScript. `connect-src 'none'` bloquea conexiones de la maqueta.

La maqueta corresponde al almacenamiento documental y a los contratos de SCRUM-453. Usa gabinete, documento, intención y operación; no representa extracción de respuestas históricas ni incorpora rangos de respuestas, dryRun o force.

## Ubicación y archivos

Carpeta propia de la implementación:

```text
Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/
  SCRUM-453-politicas-consulta-autorizada/Maqueta/
    administrador-ocr-almacenamiento.html   # HTML navegable, generado
    administrador-ocr-almacenamiento.tsx    # Interfaz React y estados de demostración
    modelo-demostracion.ts                 # Fixtures y tipos del escenario local
    maqueta-ocr.css                        # Apariencia y adaptación responsive
    generar-maqueta.mjs                    # Typecheck estricto y bundle autónomo
    verificar-maqueta.mjs                  # Recorridos locales en Chromium
    Evidencias/                           # Capturas, resultados y procedencia
```

Se guarda junto al backend y su contrato para revisar el diseño. No se instala una ruta del frontend ni se modifica el menú productivo. La fuente importa controles reales del React existente mediante el alias de compilación `@react-ui`; no copia sus implementaciones. El shell visual adapta los colores y organización del dashboard, sin montar hooks de autenticación/menú que ejecutarían APIs reales.

## Componentes reutilizados

Repositorio de componentes: `D:/imagenesda/React/DocuArchiCore.react`. Se puede sustituir mediante `DOCUARCHI_REACT_ROOT`.

| Elemento | Fuente real reutilizada | Uso en la maqueta |
|---|---|---|
| AppButton | src/app/Components/UI/AppButton/ | Acciones, estados disabled/loading, revisión y confirmación |
| AppInputSelect | src/app/Components/UI/AppInputSelect/ | Gabinete, filtros y escenarios de diseño |
| AppModal | src/app/Components/UI/AppModal/ | Confirmación separada, bloqueo mientras se guarda y contención de teclado |
| AppTabs | src/app/Components/UI/AppTabs/ | Navegación entre las cuatro capacidades; opción fullWidth y ajuste local de geometría |
| AppDataTableMui | src/app/Components/UI/AppDataTableMui/ | Tablas de intenciones y operaciones con traducción española |
| Ant Design e iconos existentes | Dependencias del mismo package.json | Drawer, avisos, campos, tags, switches e iconos |

Los componentes se empaquetan desde su código actual. El resultado se distribuye como HTML autónomo sin CDN. Las versiones y hashes usados se registran en Evidencias/procedencia-maqueta.json. No se modifican componentes, dependencias ni package-lock.json del React.

## Recorridos de la interfaz

1. **Políticas de gabinete:** elegir gabinete o nivel general; heredar/habilitar/deshabilitar; revisar valores; confirmar guardado. La configuración vigente permanece separada de la selección todavía sin aplicar.
2. **Pausa operativa:** operación independiente que conserva modo/perfil/límites. La pausa general prevalece. No promete interrumpir trabajos ya iniciados.
3. **Documentos y OCR:** listar intenciones del gabinete, filtrar por estado, abrir detalle y consultar disponibilidad/texto. Un estado failed de intención no garantiza que un retry sea válido.
4. **Procesar existentes:** indicar gabinete/lote1..100, revisar solicitud y observar aceptación. Una política deshabilitada/pausa puede dejar la operación registrada en pausa.
5. **Operaciones de esta sesión:** seguir IDs que el usuario inició o consultó, actualizar y reanudar conservando ID/avance. No simula un endpoint de listado global que el backend no publica.
6. **Consulta documental:** escenario de lector sin permiso administrativo; solo consulta texto/búsqueda, sin política, intenciones administrativas, revisiones ni acciones mutables.

El botón **Escenarios de maqueta** permite revisar conflicto, fallo al confirmar, vacío, presupuesto y falta de acceso documental. Cambiar el perfil de demostración simula administrador, lector o usuario sin acceso. No son permisos reales ni pruebas de autorización del servidor.

Los fixtures son sintéticos. FACTURA y CUENTA_COBRO tienen documentos con IDs locales coincidentes, manteniendo separados gabinete e intentId. CONTRATOS permite explorar un gabinete sin intenciones. Recargar el archivo restablece la demostración; no guarda datos en localStorage ni recibe JWT.

## Correspondencia con los once endpoints

Prefijo `/api/document-processing/storage`. Las llamadas se registran en memoria para verificar decisiones de diseño; no se envían a una API.

| Capacidad | Contrato de referencia |
|---|---|
| Cargar política | GET /policy, gabinete opcional para nivel base |
| Guardar política | PUT /policy, expectedRevision; perfil/límites según elección explícita |
| Pausar/despausar | PUT /pause, paused presente y expectedRevision |
| Listar intenciones | GET /intents, gabinete/filtro/page/pageSize |
| Abrir intención | GET /intents/{intentId} |
| Recuperar fallo | POST /intents/{intentId}/retry, revisión y clave de la acción |
| Recorrer documentos existentes | POST /backfills, gabinete/batchSize/idempotencyKey |
| Seguir operación | GET /operations/{operationId} |
| Reanudar | POST /operations/{operationId}/resume, revisión y nueva clave; mismo recurso público |
| Ver texto | GET /documents/{documentId}/text, gabinete y página |
| Buscar | GET /search, gabinete/literal/page/pageSize |

[Contratos individuales](../Integracion/README.md) y [flujo completo](../06-Documento-Tecnico-Frontend.md). Se reutilizan tipos de [cliente-storage.ts](../Contratos/cliente-storage.ts) mediante imports de tipo; el cliente HTTP no se ejecuta en el bundle.

## Decisiones y límites relevantes del backend

- Configurar modo, pausa y disponer de workers habilitados son condiciones distintas. “Permitido por política” no acredita que un worker esté ejecutándose ni que el motor esté disponible.
- PUT policy define una política completa; no es PATCH. GET policy devuelve perfil/límites efectivos y no publica todos sus overrides crudos. El diseño muestra los efectivos como lectura y permite elegir explícitamente lo que se enviará al guardar. La integración productiva debe resolver esa limitación con el contrato vigente y nunca afirmar que conserva overrides desconocidos. La maqueta usa un modelo privado de fixture; no propone convertirlo en otro DTO público.
- No hay catálogo de perfiles en estas once rutas. La clave de perfil es un dato configurado, no un listado inventado de motores. Su existencia/compatibilidad debe verificarse en backend. Los límites de perfil50MiB/500 páginas usados para resolver fixtures son únicamente datos de demostración.
- No hay GET global de operaciones ni total público del recorrido. Se muestra historial de sesión, consulta por ID, contadores y avance indeterminado; no un porcentaje calculado con un total inexistente.
- Backfill completed indica que terminó el recorrido/preparación, no que todos los documentos tengan OCR terminado. Los resultados se revisan por documento.
-202 solo significa aceptación. Los ticks locales independientes del GET representan trabajo de background; no son un worker, job, lease o checkpoint real. Actualizar estado no vuelve a enviar el comando.
- availability y diagnostics están separados del éxito HTTP. Una búsqueda sin coincidencias puede tener diagnósticos de extracción. La vista obsoleta no muestra texto anterior.
- Los permisos administrativos y documentales se mantienen separados en la presentación. No sustituye validaciones de sesión, ámbito, precedencia de grupo/usuario o existencia documental en servidor.
- No se añaden borrar/purgar resultados, configurar workers, editar motores, cancelar operaciones ni extracción por respuesta histórica: no pertenecen a este contrato.

## Generación reproducible

Desde el coordinador, usando dependencias ya instaladas del frontend:

```powershell
node Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Maqueta/generar-maqueta.mjs
node Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Maqueta/verificar-maqueta.mjs
```

Opciones de entorno: DOCUARCHI_REACT_ROOT para el checkout de componentes, DOCUARCHI_CHROMIUM para un ejecutable Chromium instalado y PLAYWRIGHT_BROWSERS_PATH como raíz de caché local. No instala ni descarga paquetes/navegadores. El generador ejecuta TypeScript estricto antes de empaquetar y sobrescribe solo el HTML generado en esta carpeta.

## Verificación y evidencia

[Resultado local](Evidencias/verificacion-maqueta.json), [procedencia y hashes](Evidencias/procedencia-maqueta.json) y capturas:

- [Política de gabinete en escritorio](Evidencias/01-politica-gabinete-desktop.png).
- [Confirmación de política](Evidencias/02-confirmacion-politica.png).
- [Seguimiento del recorrido](Evidencias/03-seguimiento-recorrido.png).
- [Política en móvil](Evidencias/04-politica-gabinete-mobile.png).

La prueba usa Chromium real sobre el HTML, con fixtures y backend simulado en memoria. Valida navegación/confirmaciones, política/pausa, conflicto, aislamiento de gabinetes, aceptación/reanudación, texto/diagnósticos, presupuesto, permisos de presentación y viewport390px. No ejecuta API/SQL/OCR reales ni reutiliza el resultado para certificar seguridad del servidor. Las pruebas backend/E2E previas de453 se conservan separadas y no se reejecutan por crear esta maqueta.

Se conserva la evidencia inicial de una superposición del drawer sobre el modal, corregida mediante zIndex explícito local; el chequeo de selectores se adaptó a teclado para los controles reutilizados. Los reportes iniciales fallidos no se presentan como PASS. El resultado vigente y la procedencia indican la versión final realmente probada.
