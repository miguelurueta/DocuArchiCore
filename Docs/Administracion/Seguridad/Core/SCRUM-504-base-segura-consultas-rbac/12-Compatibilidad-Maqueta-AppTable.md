# Revisión del contrato RBAC frente a la maqueta y AppTable

## Dictamen histórico de la revisión estática inicial

**Compatibilidad parcial.** Las consultas paginadas se pueden presentar con el componente AppTable existente mediante adaptadores y columnas tipadas. No se pueden conectar directamente a los modelos de la maqueta ni reproducir todas sus funciones con los datos actuales. No es necesario convertir estas APIs a un esquema de tablas dinámicas para utilizar AppTable.

Revisión estática de fuentes reales, sin modificar React ni el contrato HTTP. No constituye una prueba de integración en navegador. Procedencia y SHA256: `openspec/changes/scrum-504-rbac-01-base-segura-y-consultas-administ/evidencias/revision-contrato-maqueta-apptable.json`.

## 1. Tres contratos diferentes

| Contrato | Forma real | Resultado de la comparación |
|---|---|---|
| AppTable de presentación | Props `rows`, `columns`, `loading`, `total`, `getRowId`, `paginationMode`; no invoca HTTP | Compatible con filas derivadas de los DTO. Las columnas pueden declararse en frontend, como en la maqueta. |
| AppTableQueryWrapper | `queryState`, `onQueryChange`, `total`, `onRefresh` | Compatible con Page/PageSize/Total del backend, después de adaptar casing y filtros. El padre/hook ejecuta las consultas. |
| Servicio de tablas dinámicas | `getDynamicTable` hace POST y espera objeto `DynamicUiTableDto` con Columns/Rows/Pagination y acciones | No es el contrato de estas ocho APIs GET, cuya data es un arreglo o el objeto R02. No enchufar useDynamicUiTableQuery/getDynamicTable directamente a RBAC. |

La maqueta importa AppTable directamente y define sus propias ColDef. Utiliza paginación, filtros y colecciones locales; sus modelos Profile/Permission/Person/AuditEvent son ficticios. Que el control exista no implica que el modelo de la maqueta sea un DTO del backend.

## 2. Adaptaciones imprescindibles del control

| Hallazgo | Evidencia de fuente | Ajuste de integración |
|---|---|---|
| Paginación local | `maqueta-rbac.tsx` usa `paginationMode="client"` y tamaño 10 | Usar server, wrapper de paginación y Total global de la consulta. No descargar una página y volver a paginarla localmente. |
| El modo server no conecta una API | useAgGridBaseConfig deshabilita la paginación interna; no crea callbacks HTTP | Hook/service controlan Page/PageSize y los eventos del wrapper. |
| Orden y filtros locales siguen habilitados por defecto | agGridDefaultConfig establece sortable=true y filter=true; useAgGridBaseConfig no los deshabilita en server | Para las columnas RBAC fijar explícitamente sortable=false/filter=false mientras el backend mantenga orden fijo. No aparentar orden global de una página. |
| Casing distinto | ApiMeta declara total/page/pageSize; backend devuelve Total/Page/PageSize | Adaptador wire validado hacia `{items,total,page,pageSize,requestId}`; un cast no modifica propiedades. |
| Serializador genérico distinto | useAppTableQueryState produce search, sortField y structuredFilters | Traducir search→Buscar y enviar únicamente filtros permitidos por ruta. No enviar filtros/orden de tablas dinámicas a RBAC. |
| Cards no usan getRowId para su key | AppTableGridRenderer sí lo consulta; AppTableCardRenderer usa `String(row.id ?? rowIndex)` | Cada RowModel debe contener id estable, igual al valor de getRowId. Configurar solo getRowId no resuelve la identidad en móvil. |
| Campos anidados no coinciden con la maqueta | R04 trae Permiso; R06 trae Perfil; la maqueta usa name/module/active planos | Aplanar a RowModels explícitos o definir valueGetter/columnas adecuados. Mantener separados Id, Codigo y estado del vínculo. |
| Acciones simuladas | Maqueta usa client_event y claim demo-edit | Sustituir por acciones locales de consulta con capacidades canónicas. No usar demo-edit ni conectar comandos R08..R15 inexistentes en SCRUM-504. |

El grid ignora quickFilterText en server, pero eso no desactiva automáticamente los filtros de columna ni el orden local. En tarjetas, usar valueFormatter para texto funcional; un cellRenderer de escritorio no garantiza la misma representación móvil.

El handler de la maqueta también deduce qué operación ejecutar a partir de campos como assigned/otherProfiles. En producción las acciones deben despacharse por vista, actionId e identidad de dominio tipada. No fabricar otherProfiles=0 para activar una rama ni usar el id técnico de fila como código del perfil o permiso.

## 3. Identidad y mapeo por consulta

El id de la maqueta es ambiguo: Profile.id y Permission.id contienen códigos, mientras los DTO Id son claves numéricas. No reutilizar row.id indiscriminadamente como perfilCodigo o permisoCodigo de una ruta/comando.

| API | Respuesta | RowModel.id para grid y cards | Datos/semántica que deben preservarse |
|---|---|---|---|
| R01 | Perfil[] | String(Id) | Codigo separado para navegar a R02; Nombre/Descripcion/Activo. No trae arrays de usuarios/permisos. |
| R02 | Perfil único | No es un listado | Ficha de detalle; no forzar el objeto a rows ni esperar counts implícitos. |
| R03 | Permiso[] | String(Id) | Codigo separado del Id; Nombre/Descripcion/Modulo/Activo. La maqueta usa el código como id del permiso. |
| R04 | PerfilPermiso[] | PerfilCodigo + ':' + Permiso.Id | Aplanar Permiso; PerfilActivo, Permiso.Activo y RelacionActiva son tres estados diferentes. |
| R05 | Miembro[] | PerfilCodigo + ':' + UsuarioId | Login e identidad mínima, estados de persona/perfil/vínculo, asignación/revocación. |
| R06 | UsuarioPerfil[] | UsuarioId + ':' + Perfil.Id | Aplanar Perfil, conservar membresía y estado de la persona. |
| R07 | PermisoEfectivo[] | usuarioId seleccionado + ':' + Codigo | Codigo y PerfilesOrigen son los únicos campos públicos; los orígenes son códigos, no nombres. |
| R16 | Evento[] | Origen + ':' + Id | El Id aislado puede repetirse entre gestion/historico. FechaUtc, Operacion, actor/destino y CorrelacionEvento. |

R16 usa ulong: no generar keys desde un número que JSON.parse haya redondeado. Validar entero seguro y acordar transporte sin pérdida si se necesitan IDs mayores que Number.MAX_SAFE_INTEGER.

## 4. Brechas funcionales de la maqueta

| ID | La maqueta muestra o permite | El contrato actual ofrece | Decisión necesaria |
|---|---|---|---|
| C01 | Conteos de permisos/usuarios de cada perfil y badges de sus pestañas | R01/R02 no traen arrays ni agregados; R04/R05 ofrecen Total filtrado | Para el perfil seleccionado se pueden consultar Totales con PageSize=1 y filtros explícitos. Para todo el directorio, ocultar esos badges o acordar agregados; evitar N+1 por perfil. |
| C02 | Todas/asignados/sin asignar sobre el catálogo de permisos | R04 devuelve solo vínculos existentes. RelacionActiva=false devuelve vínculos inactivos, no permisos nunca relacionados | Si se conserva «Sin asignar» con paginación correcta, hace falta una consulta contextual del catálogo con estado de vínculo/anti-join. No se resuelve restando dos páginas en React. |
| C03 | Usuario con nombre completo, área e iniciales | R05 trae UsuarioId/Login y estados, sin nombre/área | Mostrar Login/ID y avatar derivado de Login, o acordar una fuente de identidad autorizada. No inventar nombre/área ni ampliar exposición solo por copiar la maqueta. |
| C04 | Columna «Otros perfiles activos» por miembro | R05 no tiene ese agregado | Ocultar la columna o acordar proyección agregada. R06 por cada fila sería N+1; Total-1 es incorrecto si el perfil/vínculo actual no está activo. |
| C05 | Columna «Permisos vinculados» en los perfiles del usuario | R06 no devuelve cantidad de permisos por perfil | Ocultar o acordar agregado. No sustituir con longitud de una página R04. |
| C06 | Permiso efectivo y perfiles de origen con nombres descriptivos | R07 devuelve Codigo y PerfilesOrigen:string[] | Mostrar códigos en una primera integración. Para nombres, una fuente completa autorizada o ampliación compatible; no usar solo la página visible de R03/R01 como catálogo completo. |
| C07 | Auditoría con nombre del responsable, motivo y búsqueda por operación/usuario/motivo | R16 tiene ActorId, no nombre; omite motivo deliberadamente; Buscar solo consulta perfil_codigo | Mostrar actor por ID y quitar motivo del detalle/placeholder. Usar filtros reales. Mantener motivo privado fuera del contrato; ampliar otras búsquedas requeriría un cambio explícito. |
| C08 | Selector de personas con cuatro nombres ficticios | Estas ocho consultas no incluyen búsqueda global de personas | Reutilizar un selector/servicio autorizado con contrato y permisos comprobados, o tratarlo como dependencia de implementación. R05 no es un directorio de toda la empresa. |
| C09 | Orden libre por cabeceras y filtros locales | Backend aplica orden fijo y filtros cerrados | Deshabilitar orden/filtro local y usar filtros de servidor. Si el producto exige orden global libre, diseñar campos permitidos y su contrato. |

### «Sin asignar» es una brecha de consulta, no un cambio de formato

Ejemplo: el catálogo contiene A, B y C; el perfil tiene A activo, B revocado y C nunca relacionado. R04 con RelacionActiva=false devuelve B; no devuelve C. La maqueta trata B/C como sin asignar. Una consulta paginada contextual debe distinguir ausente/activo/inactivo para mostrar y preparar correctamente la intención futura. El Total debe contar el conjunto filtrado, no el catálogo antes del anti-join.

R03 no admite hoy PerfilCodigo como filtro: el servicio lo reserva a auditoría. No agregar ese parámetro desde React esperando que exista. Un cambio para contexto de perfil requiere ajustar contrato, validación, consulta y pruebas.

### Conteos y datos enriquecidos

Los Totales de R04/R05 sirven para un recurso seleccionado, pero requieren definir qué cuentan: todos los vínculos o solo vínculos/personas/permisos activos. Un perfil inactivo puede conservar vínculos vigentes sin conceder acceso efectivo. No llamar «usuarios afectados» a un simple count de relaciones para justificar un comando futuro.

Consultar todas las páginas para simular agregados y permisos no relacionados puede ser costoso y mezclar snapshots entre peticiones. No es una sustitución general del contrato de consulta requerido por la UI.

## 5. Configuración de integración viable con el contrato actual

```tsx
// Esquema de composición de la futura implementación; no componente ya creado.
<AppTableQueryWrapper
  queryState={queryState}
  onQueryChange={onQueryChange}
  total={pagina.total}
  loading={isFetching}
  onRefresh={() => { void refetch(); }}
>
  <AppTable
    rows={filasAdaptadas}
    columns={columnas.map(c => ({ ...c, sortable: false, filter: false }))}
    getRowId={fila => fila.id}
    rowSelectionCheckboxes={false}
    rowSelectionHeaderCheckbox={false}
    suppressRowClickSelection
    paginationMode="server"
    total={pagina.total}
    loading={isFetching}
    responsivePresentation={{ enabled: true, cardsBelow: 680 }}
  />
</AppTableQueryWrapper>
```

El RowModel debe declarar id:string y los campos que realmente consumen sus columnas. El service usa clienteApi GET y el adaptador valida DTO/envelope; la query aporta cancelación, filtros, sesión y errores. No pasar el envelope completo a rows ni data al servicio dinámico de POST.

Con este contrato es viable una UI de lectura con datos mínimos, códigos y sin las columnas/funciones no abastecidas. Para reproducir íntegramente la maqueta, primero deben resolverse C01–C09. La prioridad de contrato es C02; los agregados y nombres dependen del alcance UX acordado, mientras motivo privado debe retirarse de la maqueta productiva.

## 6. Pruebas que faltan para aceptar la integración

- Dos páginas reales sin doble paginación y con Total del filtro; cambio de filtros vuelve a Page=1.
- Cards y grid mantienen la misma identidad al cambiar página/usuario; colisiones entre orígenes de auditoría no producen duplicados.
- Datos anidados de R04/R06 se adaptan sin mezclar Id numérico y Codigo de ruta.
- No se ordena/filtra una sola página aparentando hacerlo sobre todo el catálogo.
- «Sin asignar» distingue ausencia de vínculo y vínculo revocado; no se deduce ausencia por no aparecer en una página.
- Datos no disponibles se omiten o identifican como no disponibles, sin ceros/nombres/áreas fabricados.
- Motivo privado no se solicita ni presenta; búsqueda y filtros tienen labels acordes con su alcance real.
- Permisos canónicos y sesión gobiernan las consultas; demo-edit no autoriza acciones reales.

Estas comprobaciones no se ejecutaron sobre React: el módulo productivo está pendiente. Las pruebas backend existentes no prueban por sí solas compatibilidad completa con la maqueta.

## Resolución backend posterior

Las brechas backend C01/C02/C04/C05/C06/C08 e identidad de auditoría se amplían según [13-Ampliacion-Consultas-Backend.md](13-Ampliacion-Consultas-Backend.md). C03 conserva identidad mínima y C07 privacidad; C09 mantiene orden fijo/filtros cerrados. La maqueta y React siguen intactos; no se declara integración visual completa. El reporte estático original conserva sus fuentes/hashes y corresponde al contrato previo.
