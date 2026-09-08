# Analisis de rendimiento y reglas legacy - Produccion Documental

## Estado

Exploracion arquitectonica basada en inspeccion estatica del repositorio legacy.
Los defectos estructurales estan comprobados en codigo. Los indices definitivos,
el tamano de pagina y el presupuesto de latencia requieren estadisticas y planes
de ejecucion del ambiente productivo.

## Dictamen

La demora principal no esta en el icono ni exclusivamente en el control WebForms.
El flujo carga anticipadamente el arbol completo, ejecuta consultas N+1, reconstruye
arreglos repetidamente y renderiza todos los nodos aunque el arbol aparezca
colapsado.

La alternativa recomendada para DocuArchiCore es un TreeView React con carga
diferida por rama, paginacion por cursor, busqueda remota y cache cliente. La API
debe resolver permisos desde el usuario autenticado y consultar cada expansion en
una operacion acotada y parametrizada.

## Fuentes legacy relevantes

| Archivo | Funcion o bloque | Hallazgo |
|---|---|---|
| `Gestion/WebFormProducionDocumental.aspx.vb` | `Page_Load` | Inicializa estructura, niveles propios y compartidos |
| `Gestion/Class_niveles_organizacion.vb` | `Lista_niveles_de_organizacion` | Construye todos los nodos y consulta expedientes dentro del ciclo |
| `Gestion/Class_ra_pro_niveles.vb` | `Solicita_niveles_organizacion` | Recupera todos los niveles propios activos |
| `Gestion/Class_ra_pro_niveles.vb` | `Solicita_niveles_organizacion_compartidos` | Recupera niveles compartidos |
| `Gestion/Class_ra_pro_niveles_has_expediente_archivo.vb` | `Solicita_expedientes_relacion_nivel` | Ejecuta una consulta por nivel con expedientes |
| `radicador/Class_remit_dest_interno.vb` | `Retorna_nombre_cargo_destinatario_interno` | Ejecuta una consulta adicional por nivel compartido |
| `Defaul/conect.vb` | `SELECTION_SELECT_FIELD` | Crea, usa y cierra una conexion por consulta |
| `Gestion/ClassGaProducionDocumental.vb` | `Lista_documentos_relacionados_expediente_producion` | Carga documentos al seleccionar expediente |
| `js/gestion/WebFormProducionDocumental.js` | `CargarDatos` | Construye la busqueda recorriendo el DOM completo |

## Causas de la demora

### Consultas N+1

El costo aproximado del arbol es:

```text
2 consultas base
+ niveles propios que contienen expedientes
+ niveles compartidos que contienen expedientes
+ niveles compartidos para obtener propietario
```

Con 500 niveles propios y 100 compartidos, todos con expedientes, el arbol puede
producir aproximadamente 702 consultas. Cada consulta pasa por
`SELECTION_SELECT_FIELD`; aunque el proveedor use pooling, permanecen cientos de
comandos y viajes a la base de datos.

### Crecimiento cuadratico de arreglos

Los niveles y expedientes se agregan mediante `ReDim Preserve`. Cada ampliacion
puede copiar el contenido anterior, por lo que el costo acumulado puede acercarse
a `O(n^2)`.

### Busqueda repetitiva de padres

Por cada nivel hijo, `Solicita_valor_path` recorre nuevamente el arreglo de niveles.
El armado tambien puede acercarse a `O(n^2)` y depende de que los padres aparezcan
antes que los hijos, aunque la consulta de niveles propios no define un orden
jerarquico estable.

### Renderizado anticipado

`TreeViewArchivo` usa `ExpandDepth="0"`, `PopulateNodesFromClient="False"` y
`EnableViewState="false"`. Desactivar ViewState evita serializar su estado, pero no
evita consultar, construir, enviar y parsear todos los nodos del arbol.

### Listado de documentos sin paginacion efectiva

Al seleccionar un expediente se consulta y enlaza el conjunto completo de
documentos. El `GridView` declara `PageSize="14"`, pero no habilita
`AllowPaging="true"`; por tanto, corregir solo el TreeView deja un segundo cuello
de botella en expedientes grandes.

### Busqueda dependiente del DOM completo

`CargarDatos()` recorre todos los enlaces del arbol y alimenta el autocompletado
local. Este comportamiento no es compatible con carga diferida y empeora en
tiempo y memoria al aumentar los nodos.

## API recomendada

### Raices

```http
GET /api/v1/produccion-documental/estructura/raices?take=100
```

### Hijos de un nivel

```http
GET /api/v1/produccion-documental/niveles/{idNivel}/hijos?take=100&cursor=<cursor>
```

### Busqueda remota

```http
GET /api/v1/produccion-documental/estructura/buscar?q=<texto>&take=20
```

Cada coincidencia debe incluir sus ancestros para que React cargue y expanda la
ruta sin descargar el arbol completo.

### Documentos de un expediente

```http
GET /api/v1/produccion-documental/expedientes/{idExpediente}/documentos
    ?take=25
    &cursor=<cursor>
    &sort=fechaDocumento
    &direction=desc
```

La paginacion debe ser real en SQL. Para conjuntos grandes se prefiere cursor
sobre `OFFSET`, con orden unico y estable.

## Respuesta de una rama

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "items": [
      {
        "id": "nivel:111",
        "tipo": "nivel",
        "padreId": "nivel:110",
        "nombre": "Contratos 2026",
        "orden": 1,
        "tieneHijos": true,
        "esCompartido": false,
        "permisos": {}
      }
    ],
    "nextCursor": null,
    "hasMore": false
  },
  "errors": []
}
```

El envelope final debe ajustarse al `AppResponses<T>` canonico del proyecto. El
usuario, tenant/default alias y permisos se resuelven desde contexto autenticado;
React no envia un identificador de usuario para determinar el alcance.

## Consulta por expansion

La expansion de un nivel debe recuperar sus subniveles y expedientes en una sola
operacion logica, mediante dos result sets en un viaje o un `UNION ALL`. Los
valores se parametrizan y las columnas/direcciones de orden se eligen desde una
lista permitida.

La consulta no debe depender de `conta_expediente` para decidir si existen hojas.
Ese contador puede utilizarse como optimizacion solamente despues de reconciliarlo
y corregir todas sus mutaciones.

## Indices candidatos

Estos indices son candidatos, no scripts aprobados. Antes de crearlos se deben
consultar `SHOW INDEX`, cardinalidad y `EXPLAIN`:

```sql
CREATE INDEX ix_ra_pro_niveles_propietario_estado_padre
ON ra_pro_niveles (
    remit_dest_interno_id_Remit_Dest_Int,
    estado_nivel,
    id_nivel_padre,
    id_nivel
);

CREATE INDEX ix_ra_pro_niveles_estado_padre
ON ra_pro_niveles (estado_nivel, id_nivel_padre, id_nivel);

CREATE INDEX ix_ra_pro_permisos_usuario_nivel
ON ra_pro_permisos_niveles (
    remit_dest_interno_id_Remit_Dest_Int,
    ra_pro_niveles_id_nivel
);

CREATE INDEX ix_ra_pro_relacion_nivel_registro_expediente
ON ra_pro_niveles_has_expediente_archivo (
    ra_pro_niveles_id_nivel,
    id_registro,
    expediente_archivo_ID_EXPEDIENTE
);
```

El orden definitivo de columnas depende de las consultas reales y su selectividad.
No deben crearse indices duplicados sin inspeccionar el esquema de cada ambiente.

## Reglas funcionales encontradas

### Permisos granulares

`stru_permiso_nivel` define:

```text
carga_archivo
descarga_archivo
compartir_archivo
cambiar_nombre_archivo
elimiminar_archivo
radicar_archivo
visualizar_archivo
editar_expediente
eliminar_expediente
agregar_expediente
mover_expediente
copiar_archivo
crear_nivel_orgnizacion
```

El mock inicial simplifica estos permisos y debe ampliarse antes de fijar el
contrato. El servidor calcula el permiso efectivo sobre el nivel y valida de nuevo
cada operacion mutable; los booleanos enviados a React solo controlan presentacion.

### Compartir

El legado permite compartir niveles, no expedientes individuales. Falta confirmar
con negocio y datos si compartir un nivel existente concede acceso implicito a
todos sus descendientes o solo al nodo relacionado expresamente.

### Ocultar y restaurar

Ocultar no elimina. `Cambia_estado_nivel_organizacion_usuario_gestion` actualiza
`estado_nivel` y `estado_nivel_oculto_padre`, recorriendo descendientes. La API
debe separar ocultar, restaurar y eliminar.

Si el origen continua en MySQL 5.1, la cascada puede recorrerse iterativamente por
lotes con `WHERE id_nivel_padre IN (...)`, `HashSet` para detectar ciclos y limites
de profundidad/nodos. En SQL Server moderno puede evaluarse un CTE recursivo,
manteniendo las mismas protecciones.

### Mover expedientes

El legado implementa cortar/pegar mediante estado global de `Session`. La API
nueva debe recibir explicitamente expediente, relacion origen, nivel origen, nivel
destino y una version de concurrencia.

`Traslado_carpeta_nivel` incrementa `conta_expediente` del destino, inserta la nueva
relacion y elimina la anterior, pero no se encontro decremento del contador origen.
Esto puede dejar contadores inflados.

Las comprobaciones de propiedad y duplicado ocurren antes de iniciar la transaccion
y algunos `Rollback` del manejador de excepcion estan comentados. La implementacion
nueva debe revalidar origen y destino dentro de la operacion, bloquear la relacion
origen, actualizar ambos contadores y garantizar unicidad de nivel-expediente.

### Estado cliente

El JavaScript legacy modifica directamente el DOM despues de crear, editar,
eliminar, compartir o mover. React debe invalidar y recargar las ramas afectadas
despues de una mutacion. Una actualizacion optimista requiere rollback cliente si
la API falla.

### Estado de sesion

La seleccion y cortar/pegar dependen de variables `PG_*` en `Session`, lo que crea
conflictos entre pestanas y selecciones obsoletas. Los endpoints nuevos deben ser
stateless y expresar toda la intencion en cada request.

### Bootstrap implicito

Si un usuario no tiene estructura, `Page_Load` crea `Expedientes` y ejecuta
`Registra_expedientes_version_old`. Un `GET` nuevo no debe crear ni migrar datos.
Debe existir una migracion previa o un comando de bootstrap explicito, idempotente
y auditable.

## Comportamiento React esperado

1. Cargar solamente raices al abrir.
2. Cargar hijos al expandir y cachear por `idNivel`.
3. Ordenar hermanos por campo estable; no confiar en el orden HTTP.
4. Cancelar solicitudes abandonadas.
5. Mostrar error y reintento por rama.
6. Virtualizar solamente nodos visibles cuando el arbol expandido sea grande.
7. Buscar en servidor y abrir los ancestros devueltos.
8. Invalidar origen y destino despues de mover.
9. Detectar en desarrollo IDs duplicados, ciclos y padres inexistentes.
10. No renderizar HTML recibido dentro de nombres.

## Endpoints minimos

Primera entrega de consulta:

```text
GET /estructura/raices
GET /niveles/{id}/hijos
GET /estructura/buscar
GET /expedientes/{id}/documentos
```

Capacidades posteriores:

```text
POST /niveles
PUT  /niveles/{id}
POST /niveles/{id}/ocultar
POST /niveles/{id}/restaurar
POST /niveles/{id}/compartir
POST /expedientes
PUT  /expedientes/{id}
POST /expedientes/{id}/mover
```

## Evidencia pendiente

Para cerrar indices, cursores y SLO se necesita:

1. Conteos totales y distribucion por usuario, nivel y expediente.
2. `SHOW INDEX` de las cuatro tablas principales.
3. `EXPLAIN` de niveles propios, compartidos, expedientes por nivel, documentos por
   expediente y busqueda.
4. Latencia observada p50, p95 y peor caso de usuarios representativos.
5. Ruta del frontend React real para confirmar cliente HTTP, cache, libreria visual
   y convenciones de pruebas.

Tablas principales:

```text
ra_pro_niveles
ra_pro_niveles_has_expediente_archivo
ra_pro_permisos_niveles
registro_producion_documental
```

## Criterios de aceptacion de rendimiento

Los valores numericos deben fijarse despues de obtener evidencia productiva. Como
contrato estructural inicial:

- abrir la pantalla no consulta expedientes ni documentos de ramas cerradas;
- expandir un nivel ejecuta una operacion de lectura acotada;
- ningun endpoint retorna colecciones ilimitadas;
- seleccionar un expediente pagina documentos en SQL;
- el numero de consultas no crece linealmente con todos los niveles del usuario;
- las mutaciones invalidan solamente las ramas afectadas;
- los logs registran duracion, filas retornadas, usuario/tenant sanitizado y codigo
  de operacion, sin SQL crudo ni datos sensibles;
- pruebas de carga cubren estructura pequena, usuario con muchas raices, nivel con
  muchos expedientes, expediente con muchos documentos y acceso compartido.
