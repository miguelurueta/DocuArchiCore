# Produccion Documental - TreeView de expedientes

## Estado

Documento de exploracion arquitectonica y contrato preliminar. Su objetivo es
entrenar y validar el componente React antes de conectar la API definitiva.

## Alcance

La primera capacidad migra la estructura jerarquica de Produccion Documental:

- niveles de organizacion propios;
- niveles compartidos con el usuario;
- expedientes relacionados con cada nivel;
- permisos efectivos para representar y habilitar acciones en React.

No incluye todavia CRUD de niveles, CRUD de expedientes, carga de documentos,
movimiento de nodos ni persistencia del estado expandido del arbol.

## Archivos

1. `01-exploracion-legacy-y-diseno-api.md`: trazabilidad quirurgica del flujo
   WebForms y decisiones del nuevo contrato.
2. `02-analisis-rendimiento-y-reglas-legacy.md`: diagnostico de rendimiento,
   reglas funcionales adicionales y alternativa de carga diferida.
3. `produccion-documental.types.ts`: tipos que puede consumir el frontend.
4. `estructura-produccion-documental.mock.json`: respuesta HTTP mockeada con
   niveles propios, compartidos, vacios y expedientes con permisos diferentes.

## Endpoint propuesto

```http
GET /api/v1/produccion-documental/estructura
Authorization: Bearer <token>
```

El usuario y su alcance deben resolverse desde el token. React no envia un
`idUsuarioGestion` para decidir que estructura puede consultar.

## Uso del mock

El componente recibe `data.nodos`, construye un indice por `id` y relaciona cada
nodo mediante `padreId`. La lista plana es deliberada: permite profundidad
arbitraria, simplifica pruebas y evita acoplar la API a una libreria TreeView.

## Convenciones

- Los contratos publicos usan nombres normalizados.
- No se expone la cadena legacy `idRegistro|idNivel|idExpediente|`.
- Los IDs del arbol incluyen el tipo: `nivel:100`, `expediente:8501`.
- Los permisos llegan calculados por el servidor; no constituyen autorizacion por
  si solos y cada operacion mutable debe validarse nuevamente en la API.
- Los niveles inactivos y relaciones no autorizadas no se incluyen en la respuesta.
