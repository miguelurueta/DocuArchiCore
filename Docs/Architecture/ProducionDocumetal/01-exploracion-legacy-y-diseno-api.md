# Exploracion legacy y diseno de API - Produccion Documental

## Fuentes inspeccionadas

Repositorio legacy:

```text
D:\imagenesda\DocuachiNet\DocuArchiNet\
```

Flujo principal:

| Archivo | Funcion | Responsabilidad |
|---|---|---|
| `Gestion/WebFormProducionDocumental.aspx.vb` | `Page_Load` | Inicializa `TreeViewArchivo` y solicita estructuras propias y compartidas |
| `Gestion/Class_ra_pro_niveles.vb` | `Solicita_niveles_organizacion` | Consulta niveles activos cuyo propietario es el usuario |
| `Gestion/Class_ra_pro_niveles.vb` | `Solicita_niveles_organizacion_compartidos` | Consulta niveles accesibles mediante permisos compartidos |
| `Gestion/Class_niveles_organizacion.vb` | `Lista_niveles_de_organizacion` | Construye nodos de nivel y agrega sus expedientes al `TreeView` WebForms |
| `Gestion/Class_ra_pro_niveles_has_expediente_archivo.vb` | `Solicita_expedientes_relacion_nivel` | Consulta expedientes relacionados con un nivel |

Existe una implementacion anterior, `ClassGaProducionDocumental.Lista_estructura_carpeta`,
que arma directamente un arbol `Expedientes-Carpetas`. No se encontraron llamadas
activas desde la pagina actual; no debe tomarse como contrato de migracion.

## Modelo de datos legacy relevante

```text
ra_pro_niveles
    id_nivel
    remit_dest_interno_id_Remit_Dest_Int
    nivel
    nombre_nivel
    id_nivel_padre
    conta_expediente
    estado_nivel
    estado_nivel_compartido
           |
           v
ra_pro_niveles_has_expediente_archivo
    id_registro
    ra_pro_niveles_id_nivel
    expediente_archivo_ID_EXPEDIENTE
           |
           v
expediente_archivo
    ID_EXPEDIENTE
    ALEAS_EXPEDIENTE

ra_pro_permisos_niveles
    relaciona usuarios autorizados con niveles compartidos
```

## Hallazgos

1. La jerarquia real pertenece a `ra_pro_niveles`; los expedientes son hojas
   relacionadas con un nivel.
2. El legado mezcla consulta, autorizacion, transformacion y controles WebForms en
   `Lista_niveles_de_organizacion`.
3. El valor de seleccion concatena `idRegistro|idNivel|idExpediente|`. Ese formato
   es una convencion de interfaz legacy, no una entidad de dominio.
4. La consulta de niveles propios no declara un orden jerarquico. El builder asume
   que el padre ya fue agregado; si no lo encuentra, agrega temporalmente el hijo
   como raiz.
5. `conta_expediente` funciona como optimizacion previa. La API nueva no debe
   depender de que ese contador este sincronizado para garantizar exactitud.
6. El arbol diferencia visualmente niveles propios, compartidos y expedientes. Esa
   informacion debe llegar como datos semanticos, no como rutas de iconos.

## Decision de contrato

La API devuelve una lista plana normalizada. Cada nodo declara `id`, `tipo` y
`padreId`; React transforma la lista al modelo de la libreria visual elegida.

Ventajas:

- profundidad ilimitada sin DTO recursivo;
- busqueda, seleccion y actualizacion por ID en tiempo constante mediante `Map`;
- fixtures pequenos y faciles de comparar;
- ausencia de acoplamiento a MUI, PrimeReact, Ant Design u otra libreria;
- tolerancia controlada ante un padre ausente: el frontend puede reportarlo en
  desarrollo, pero la API debe evitar entregar jerarquias huerfanas.

## Mapeo de campos

| Contrato API | Origen legacy |
|---|---|
| `nivel.idNivel` | `ra_pro_niveles.id_nivel` |
| `padreId` | `ra_pro_niveles.id_nivel_padre`, normalizado como `nivel:<id>` |
| `profundidad` | `ra_pro_niveles.nivel` |
| `nombre` del nivel | `ra_pro_niveles.nombre_nivel` |
| `nivel.esCompartido` | acceso proveniente de `ra_pro_permisos_niveles` |
| `expediente.idRelacionNivel` | `ra_pro_niveles_has_expediente_archivo.id_registro` |
| `expediente.idExpediente` | `expediente_archivo.ID_EXPEDIENTE` |
| `nombre` del expediente | `expediente_archivo.ALEAS_EXPEDIENTE` |

Los campos `codigo`, `serie`, `subserie` y `estado` son extensiones utiles para la
experiencia React. La implementacion backend debe confirmar su fuente y costo antes
de incorporarlos al primer endpoint. Mientras tanto pueden ser `null` o
`desconocido`.

## Contrato HTTP propuesto

```http
GET /api/v1/produccion-documental/estructura
```

Respuesta exitosa:

```json
{
  "success": true,
  "data": {
    "nodos": [],
    "totalNiveles": 0,
    "totalExpedientes": 0
  },
  "errors": []
}
```

Comportamientos:

| Caso | Resultado |
|---|---|
| Usuario autenticado sin estructura | `200`, `nodos: []` |
| Token ausente o invalido | `401` |
| Usuario sin permiso de consulta | `403` |
| Inconsistencia de datos o almacenamiento | error estandar del API, sin SQL ni detalles internos |

## Reglas para el componente React

1. Construir el arbol a partir de `id` y `padreId`.
2. Ordenar hermanos mediante `orden`; no depender del orden del arreglo HTTP.
3. Permitir seleccionar niveles y expedientes, pero emitir el nodo tipado completo.
4. Habilitar acciones desde `permisos`, conservando la validacion definitiva en API.
5. Mostrar indicador semantico de nivel compartido y, si existe, su propietario.
6. Soportar nodos vacios, multiples raices y mas de dos niveles de profundidad.
7. Tratar IDs duplicados, referencias circulares y padres inexistentes como errores
   de contrato durante desarrollo y pruebas.
8. No renderizar HTML recibido dentro de `nombre`.

## Criterios de aceptacion iniciales

- El mock se transforma en seis niveles y cuatro expedientes sin perder nodos.
- `nivel:121` queda bajo `nivel:120` y el expediente `9104` queda bajo `nivel:121`.
- `nivel:130` se muestra aunque no tenga expedientes.
- `nivel:300` se identifica como compartido y sus acciones mutables estan bloqueadas.
- El expediente cerrado `8502` no habilita carga, edicion, eliminacion ni movimiento.
- El estado vacio se representa con `200` y arreglo vacio, no como error.

## Brechas antes de implementar backend

- Confirmar el envelope oficial de respuestas del API y adaptar `success/data/errors`.
- Definir el permiso canonico para consultar Produccion Documental.
- Confirmar alcance por tenant/default alias y resolver la conexion desde contexto
  autenticado.
- Definir orden estable de niveles y expedientes en persistencia.
- Determinar las fuentes definitivas de codigo, serie, subserie y estado.
- Evitar consultas N+1: recuperar niveles, permisos y expedientes en consultas
  parametrizadas y ensamblar el resultado en memoria.
- Agregar pruebas de aislamiento entre usuarios, niveles compartidos, jerarquias
  huerfanas, ciclos y contadores legacy desactualizados.
