## ADDED Requirements

### Requirement: Archive reconciles managed local state after remote completion
Cuando el archive del cambio esté confirmado en la rama base remota, el sistema SHALL reconciliar los recursos locales administrados exclusivamente para ese archive, tanto en la ejecución inicial como al reanudar una ejecución ya completada en remoto.

#### Scenario: Clean coordinator state after a completed archive
- **WHEN** el archive remoto está presente, el worktree dedicado y el checkout coordinador están limpios, y la referencia local de la rama base puede avanzar sin sobrescribir historia local
- **THEN** el sistema elimina el worktree dedicado y su metadato, cambia el checkout coordinador a la rama base actualizada y el cambio archivado deja de aparecer como activo en OpenSpec local

#### Scenario: Resume finds an archive already completed remotely
- **WHEN** una reanudación confirma que el archive ya existe en la rama base remota
- **THEN** el sistema ejecuta la misma reconciliación local antes de informar el resultado completado

### Requirement: Archive preserves unsafe local state and reports reconciliation status
El sistema SHALL preservar los recursos locales cuando no pueda reconciliarlos sin riesgo de perder cambios o sobrescribir referencias, y SHALL informar de manera explícita el estado y la causa de la reconciliación pendiente.

#### Scenario: Managed archive worktree contains local changes
- **WHEN** el worktree dedicado contiene cambios sin confirmar
- **THEN** el sistema no lo elimina ni elimina su metadato, informa que la limpieza local está pendiente y conserva el archive remoto como completado

#### Scenario: Coordinator checkout cannot be switched safely
- **WHEN** el checkout coordinador contiene cambios locales o la rama base local ha divergido de la referencia remota
- **THEN** el sistema no cambia de rama ni fuerza referencias, informa que la normalización del checkout está pendiente y conserva el estado local para recuperación manual

### Requirement: Archive reconciliation is scoped to its own managed resources
El sistema SHALL limitar la reconciliación a la ruta y al metadato identificados para el cambio archivado y SHALL dejar intactos los worktrees y ramas de otros cambios.

#### Scenario: Other archive worktrees are present
- **WHEN** existen worktrees temporales pertenecientes a otros cambios
- **THEN** el sistema únicamente inspecciona y, si corresponde, limpia el worktree identificado para el archive actual
