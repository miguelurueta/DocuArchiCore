# Compatibilidad frontend SCRUM-496

No se requieren cambios React ni una variable VITE nueva. La dirección operativa entrante se determina en backend; los requests existentes siguen usando JWT y sus rutas actuales. Esta implementación no modifica IIS ni el proxy Vite.

Se inspeccionó DocuArchiCore.react en el HEAD registrado en [frontend-consumidor.json](Evidencias/frontend-consumidor.json), con hashes de ocho fuentes. usePlantillaRadicacionDefault conserva el normalizador; useCamposPlantilla mantiene la carga de controles; fecha distingue ausencia de error; pendientes utiliza DynamicUiTable y los IDs persistidos. El interceptor Axios rechaza HTTP 400/401/403 y los consumidores mantienen su manejo actual. No se agregó un tipo de dirección al body/query.

Con configuración válida, la comparación real de once pares conserva status/body, normalizando únicamente RequestId y la duración operativa de tomar. Con selector inválido, token, fecha y listado ahora reciben fallo HTTP en vez de un éxito vacío engañoso; la ausencia legítima continúa siendo success=true. El autocomplete real conserva data=null cuando no hay coincidencias; no se convierte artificialmente en una lista.

El diagnóstico seguro queda visible en Network también en Production. Clienteaxios.ts imprime su diagnóstico en Console solo cuando MODE no es production; no se promete Console de producción ni se modificó ese comportamiento. No se ejecutó navegador. La lectura estática y los contratos HTTP no certifican cada pantalla o control dinámico histórico.

Autocomplete token se invoca por metadata dinámica; no se encontró un literal dedicado de esa ruta en src. Se preservó rowTomSelect en los contratos HTTP. Los valores VITE_API_URL y proxy pertenecen al despliegue del frontend y permanecen fuera de este cambio.

| Paso existente | Consumidor/request | Resultado y dependencia | Error o ausencia |
|---|---|---|---|
| Sesión | Axios adjunta JWT del login | El backend resuelve usuario y alias | JWT ausente conserva 401 |
| Predeterminada | usePlantillaRadicacionDefault, GET sin tipo | ID/nombre/tipo entrantes del backend | Rechazo HTTP se conserva como error de consulta |
| Estructura | useCamposPlantilla, GET | Controles/metadatos de la misma plantilla | No cargar una saliente como fallback |
| Token anterior | Autocomplete dinámico, TextoBuscado | rowTomSelect de tabla entrante; máximo 50 | Cero coincidencias conserva success=true/data=null |
| Vencimiento | idTipoTramite y fechaBase opcional | Fecha calculada de trámite perteneciente a la plantilla | Cero días conserva vacío; contradicción es rechazo |
| Alta | Request actual y módulo por query | Consecutivo e identidad nuevos; IdPlantilla JSON se ignora | No tratar fallo de selección como alta vacía |
| Activo | GET de estado propio | Misma identidad confirmada y contexto documental | Sin activo usa TieneActivoEstado0=false |
| Pendientes | Enviar, contador, listado GET/POST | Estado 0→1, contador +1, filas propias | Vacío GET usa null; POST devuelve tabla vacía |
| Retomar | POST tomar con ID persistido | Estado 1→0, contador -1 y activo único | Propietario ajeno conserva 403; repetición se rechaza |


## Corrección incremental REAL-02 — 2026-11-12

Hallazgo de metadatos resuelto en MiApp.Services `44e36128a77e8bb584fcbbaa0aae546ff0f67141`: destinos con nombre diferente al origen conservan su relación. El helper privado `ConstruirMetadataDestinosValidacionDinamicaAsync` tiene XML y sufijo Async; su llamada se actualizó sin cambiar la firma pública. [Resultado real consolidado](Evidencias/Validacion-Datos-Reales/02-Resultado-Consolidado.md): mismo arnés antes/después, HTTP200, 13 controles, 34 comprobaciones, script794 y metadatos completos; configuración, relaciones, consecutivos y conteos sin cambios durante la prueba.

Pendiente FE-REAL-02 en `tasks.md`: navegador del checkout `D:/imagenesda/React/DocuArchiCore.react` para asignación/bloqueo y limpieza/desbloqueo con datos reales. La lectura estática observa que los destinos empiezan editables y el formulario bloquea campos aplicados por asignación; no depende únicamente del flag soloLectura recibido. Las pruebas existentes ejecutadas en ese checkout produjeron 30 PASS y 1 fallo de etiqueta por mayúsculas sin aplicar cambios frontend; no se presenta ese resultado como E2E real. Véase [traspaso y normas](Traspaso-REAL-02.md).


## Cierre visual y revisión técnica local vigentes

FE-REAL-02 aprobada en el ciclo observado mediante grabaciones reales del usuario: selección/asignación/bloqueo y retirada/limpieza/desbloqueo con escritura posterior. Véase [cierre técnico](07-Cierre-Tecnico.md) para evidencias y límites. Las menciones cronológicas anteriores al frontend pendiente describen estados históricos; no se acredita red, despliegue ni todos los scripts. REAL-04 conserva la aprobación expresa del calendario actual.
