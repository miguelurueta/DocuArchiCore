export type TipoNodoProduccion = 'nivel' | 'expediente';

export type EstadoExpediente = 'abierto' | 'cerrado' | 'desconocido';

export interface PermisosNodoProduccionDto {
  consultar: boolean;
  crearNivel: boolean;
  crearExpediente: boolean;
  cargarDocumento: boolean;
  editar: boolean;
  eliminar: boolean;
  mover: boolean;
}

export interface PropietarioNivelDto {
  id: number;
  nombre: string;
  cargo: string | null;
}

export interface NivelProduccionDto {
  idNivel: number;
  esCompartido: boolean;
  propietario: PropietarioNivelDto | null;
}

export interface ExpedienteProduccionDto {
  idExpediente: number;
  idRelacionNivel: number;
  codigo: string | null;
  serie: string | null;
  subserie: string | null;
  estado: EstadoExpediente;
}

export interface NodoProduccionDocumentalDto {
  id: string;
  tipo: TipoNodoProduccion;
  padreId: string | null;
  nombre: string;
  orden: number;
  profundidad: number;
  nivel: NivelProduccionDto | null;
  expediente: ExpedienteProduccionDto | null;
  permisos: PermisosNodoProduccionDto;
}

export interface EstructuraProduccionDocumentalDto {
  nodos: NodoProduccionDocumentalDto[];
  totalNiveles: number;
  totalExpedientes: number;
}

export interface EstructuraProduccionDocumentalResponse {
  success: boolean;
  data: EstructuraProduccionDocumentalDto;
  errors: string[];
}

export interface TreeNodeProduccion {
  id: string;
  label: string;
  kind: TipoNodoProduccion;
  children: TreeNodeProduccion[];
  source: NodoProduccionDocumentalDto;
}

export function construirArbolProduccion(
  registros: NodoProduccionDocumentalDto[],
): TreeNodeProduccion[] {
  const nodos = new Map<string, TreeNodeProduccion>();

  for (const registro of registros) {
    if (nodos.has(registro.id)) {
      throw new Error(`Nodo de produccion duplicado: ${registro.id}`);
    }

    nodos.set(registro.id, {
      id: registro.id,
      label: registro.nombre,
      kind: registro.tipo,
      children: [],
      source: registro,
    });
  }

  const raices: TreeNodeProduccion[] = [];

  for (const registro of registros) {
    const nodo = nodos.get(registro.id)!;

    if (registro.padreId === null) {
      raices.push(nodo);
      continue;
    }

    const padre = nodos.get(registro.padreId);
    if (!padre) {
      throw new Error(
        `Padre ${registro.padreId} no encontrado para ${registro.id}`,
      );
    }

    padre.children.push(nodo);
  }

  const ordenar = (items: TreeNodeProduccion[]): void => {
    items.sort((a, b) => a.source.orden - b.source.orden);
    items.forEach((item) => ordenar(item.children));
  };

  ordenar(raices);
  return raices;
}

