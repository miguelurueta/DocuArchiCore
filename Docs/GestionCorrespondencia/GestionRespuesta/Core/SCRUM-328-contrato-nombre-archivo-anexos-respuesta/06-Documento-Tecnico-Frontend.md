# Documento tecnico frontend

## Cambio requerido

La pantalla que lista anexos de respuesta radicada debe usar el campo `NombreArchivo` retornado por backend.

## API

```txt
GET /api/GestionCorrespondencia/solicita-documentos-adjuntos-respuesta-radicado?idRespuestaRadicado={idRespuestaRadicado}
```

## Contrato relevante

```ts
type DocumentoAdjuntoRespuestaRadicadoDto = {
  IdAnexoRespuesta: number;
  IdRespuestaRadicado: number;
  Radicado?: string;
  Asunto?: string;
  TipoAdjunto: string;
  IdImagen: number;
  Gabinete: string;
  NombreArchivo: string;
};
```

## Ejemplo de consumo

```ts
const response = await api.get<AppResponses<DocumentoAdjuntoRespuestaRadicadoDto[]>>(
  "/api/GestionCorrespondencia/solicita-documentos-adjuntos-respuesta-radicado",
  { params: { idRespuestaRadicado } }
);

const documentos = response.data.data.map((item) => ({
  id: item.IdAnexoRespuesta,
  nombre: item.NombreArchivo || "Documento sin nombre",
  idImagen: item.IdImagen,
  gabinete: item.Gabinete,
  tipo: item.TipoAdjunto
}));
```

## Reglas UI

- Mostrar `NombreArchivo` como nombre visible del documento.
- No derivar el nombre desde `IdImagen`.
- No derivar el nombre desde `Gabinete`.
- No mostrar rutas fisicas.
- Si `NombreArchivo` llega vacio, mostrar fallback visual local: `Documento sin nombre`.
- Mantener acciones de ver/descargar usando los identificadores existentes.

## Compatibilidad

El backend retorna PascalCase. No consumir `nombreArchivo` salvo que una capa frontend ya normalice propiedades de forma centralizada.

