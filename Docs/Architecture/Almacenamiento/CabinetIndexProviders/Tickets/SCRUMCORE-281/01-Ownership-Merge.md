# SCRUMCORE-281 - Ownership Merge RADICACION

## Objetivo

Documentar la politica de merge de SCRUM-281 para campos gobernados por RADICACION.

## Matriz

| Campo | Owner |
|---|---|
| `ID_TIPODOCUMENTO` | Frontend |
| `TIPODOCUMENTO` | Frontend |
| `IdTipoDocumento` | Frontend |
| `NombreTipoDocumento` | Frontend |
| `ID_AREA` | Provider cuando trae fuente |
| `ID_SERIE` | Provider cuando trae fuente |
| `ID_SUB_SERIE` | Provider cuando trae fuente |
| `NOMBREAREA` | Provider cuando trae fuente |
| `NOMBRESERIE` | Provider cuando trae fuente |
| `NOMBRESUBSERIE` | Provider cuando trae fuente |

## Diagrama de merge

```mermaid
flowchart TD
    A[StorageCamposIndexacion seed] --> N1[Normalizar seed]
    B[StorageCabinetIndexResolution.Fields] --> N2[Normalizar provider]
    C[FieldOwnership policy] --> M[CabinetIndexEffectiveFieldsService]
    N1 --> M
    N2 --> M
    M -->|FrontendOwned| F[Conserva seed + warning]
    M -->|ProviderOwned| P[Conserva provider]
    M -->|ProviderOwnedWhenSourceExists con valor| PV[Conserva provider]
    M -->|ProviderOwnedWhenSourceExists sin valor| S[Seed fallback]
    M --> V[Validaciones runtime]
    V --> E[StorageContext.StorageEffectiveCamposIndexacion]
```

## Restriccion

El algoritmo generico no debe preguntar por `RADICACION`. La diferencia funcional se expresa en `StorageCabinetIndexProviders:Providers[*].FieldOwnership`.
