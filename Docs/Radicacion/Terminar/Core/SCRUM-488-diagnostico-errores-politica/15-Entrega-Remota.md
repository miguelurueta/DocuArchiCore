# SCRUM-488: entrega con github.token

La continuación solicitada usa el token automático de GitHub Actions para el checkout de Core y acceso anónimo a las dependencias públicas durante la ventana final autorizada de siete repositorios. No cambia secretos ni utiliza la credencial local de gh dentro de Actions. La [revisión de configuración](14-CI-Github-Token.md) conserva los fallos anteriores y las pruebas que justifican el cambio.

## Verificaciones remotas observadas

| Repositorio | PR | HEAD de implementación | CI observado | Merge |
|---|---|---|---|---|
| Models | [150](https://github.com/miguelurueta/MiApp.Models/pull/150) | b2e13eec0598d3da7bd078335d872e31da66f094 | [46095705857: success](https://github.com/miguelurueta/MiApp.Models/actions/runs/46095705857) | 2f98bdd1560cd75017df8b7b0257db8b2836458c |
| Repository | [234](https://github.com/miguelurueta/MiApp.Repository/pull/234) | c959f777b799cf99df7658d0392f762b91a18e5f | [46162230894: success](https://github.com/miguelurueta/MiApp.Repository/actions/runs/46162230894) | e5c33bf78e5bc71c4a93005fe5f7a93b62e25d3b |
| Services | [344](https://github.com/miguelurueta/MiApp.Services/pull/344) | 0a18dc1704df6d42b8be18be020368208c81f3cc | [46163767976: success](https://github.com/miguelurueta/MiApp.Services/actions/runs/46163767976) | d57fee667ea8b75ae0473b0c098c834f396729a1 |
| API | [270](https://github.com/miguelurueta/DocuArchi.Api/pull/270) | da3a08ef5f3f0285bdb2c4971c6c5645f45d7ca0 | [46165260374: success](https://github.com/miguelurueta/DocuArchi.Api/actions/runs/46165260374) | 7d974af32c2d2b0ef6d9161fdf1964f758b6588e |
| Core | [798](https://github.com/miguelurueta/DocuArchiCore/pull/798) | 719e55f627eb30774690695f70f9d10ea07d36b3 | [46167909192: success](https://github.com/miguelurueta/DocuArchiCore/actions/runs/46167909192), HEAD final 6e8c0cba25595536f91347f5dacacd04d60ea48c | f96a5e747519236779e3a0e5ed2e647085c5c253 |

Los workflows satélite omiten el paso de tests de solución en eventos pull_request: ese paso exige workflow_dispatch con run_tests activado. También ocurrió en API; sus checks acreditan checkout, reconstrucción, restore y build de solución. No se contabiliza ningún skip como pruebas ejecutadas. El CI de Core sí ejecutó reconstrucción, preflight, build, perfiles E2E/estructura y gate de atestación inmutable. Los perfiles no seleccionados mantienen su clasificación skipped.

Las pruebas de aplicación anteriores conservan su alcance: 173 .NET en Docker, incluidas 24 integraciones con Kestrel Production/JwtBearer/MySQL y datos sintéticos, y 182 React. No acreditan todas las modalidades con datos productivos ni despliegue en IIS. Esta continuación no cambia C#.

## Entrega local y privacidad

El intento posterior de metadatos [46166113774](https://github.com/miguelurueta/DocuArchiCore/actions/runs/46166113774) pasó la revisión documental, pero su gate rechazó la reutilización: se habían actualizado design.md/tasks.md después del snapshot aprobado y esos archivos no están en la lista permitida. Se restauran ambos al snapshot 6338547691ca88072f6a043bc8de91b0fa33391b; el avance comprobado queda en estado/evidencias y las casillas finales se completan tras la entrega. No se modifica el gate, la lista permitida, los tests ni el código. [Rechazo conservado](evidencias/ci-github-token/gate-metadata-rejected.json).

Los checkouts principales se conservan; no se crean worktrees. Se mantienen fuera del commit el prompt editado por el usuario, sus seis informes locales de exploración y su configuración personal de API. El checkpoint final requiere que los siete SHAs estén contenidos en origin/main y se ejecuta después de todos los merges. La ventana pública se mantuvo durante esa etapa; su restauración PRIVATE y el resultado del checkpoint se confirman en la sección final.

La reproducción con el plan real y la atestación descargada del run aprobado pasó sin modificar controles: [plan](evidencias/ci-github-token/gate-fixed-plan.json), [gate](evidencias/ci-github-token/gate-fixed-result.json). La revisión remota debe confirmar el nuevo HEAD antes del merge.

## Resultado final observado

Los cinco PRs están integrados con CI aprobado. Los siete repositorios volvieron a PRIVATE y se verificaron remotamente: [consulta](evidencias/ci-github-token/private-window.json). El [checkpoint final](evidencias/ci-github-token/final-delivery.json) verificó los siete checkouts principales en sus ramas main y compiló Debug con salida aislada; no se cerró la API de Visual Studio. Los diez archivos personales y locales conservan sus bytes. No se creó ningún worktree ni se desplegó a producción. El archivo OpenSpec y cierre administrativo permanecen como siguiente etapa; no se declaran realizados.

Los CI posteriores al merge también finalizaron success en los cinco repositorios de implementación: [consultas de main](evidencias/ci-github-token/post-merge-main-ci.json). La restitución privada ocurrió después de esos resultados.
