## 1. Contrato y alcance

- [x] 1.1 Alinear propuesta, diseño, spec y matriz de impacto con el Prompt 12 y el contexto multi-repo regenerado.
- [x] 1.2 Definir el perfil integrado versionado y su fixture sin duplicar el plan de pruebas de Prompts 13/14.
- [x] 1.3 Documentar fuentes finales admisibles, digest y límites frente al Prompt 9.

## 2. Manifiesto inmutable

- [x] 2.1 Consumir los contratos SCRUM-382 y validar versión, catálogo, solución, `functional_commit`, cardinalidad y digest.
- [x] 2.2 Verificar SHA alcanzable desde el remote autorizado en scratch temporal y rechazar fuentes transitorias o mutables.
- [x] 2.3 Añadir modo de planificación no mutante y materialización de los siete repositorios únicamente bajo el destino indicado.

## 3. Reconstrucción dedicada

- [x] 3.1 Validar que el destino de integración sea explícito, dedicado, limpio o gestionado y distinto del workspace de desarrollo.
- [x] 3.2 Integrar el manifiesto al comando existente sin ejecutar bootstrap/sync sobre el checkout de desarrollo.
- [x] 3.3 Ejecutar perfil de restore/build Release y proyectar el plan de pruebas recibido sin duplicar scripts.
- [x] 3.4 Emitir reporte sanitizado con digest, SHAs, SDK, perfil, comandos y duración.

## 4. Pruebas y documentación

- [x] 4.1 Añadir fixtures y pruebas Git bare locales para siete repositorios, remotes/SHAs inválidos y avance posterior de `main`.
- [x] 4.2 Cubrir destino no dedicado, caller dirty, DryRun no mutante, perfil y reporte sanitizado.
- [x] 4.3 Ejecutar regresiones de contratos, manifiesto, reconstrucción y resolución de dependencias.
- [x] 4.4 Documentar el comando oficial, seguridad del workspace y consumidores posteriores.

## 5. Revisión y publicación

- [x] 5.1 Validar OpenSpec, el contexto cross-repo y el diff; registrar los comandos y resultados.
- [ ] 5.2 Registrar revisión arquitectónica vigente ligada al HEAD. <!-- opsxj:post-publish -->
- [ ] 5.3 Publicar/actualizar el PR coordinador solamente tras la revisión aprobada. <!-- opsxj:post-publish -->
- [ ] 5.4 Fusionar el PR coordinador mediante visibilidad temporal y restaurar el repositorio a privado. <!-- opsxj:post-publish -->
