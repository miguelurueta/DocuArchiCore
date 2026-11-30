import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { spawnSync } from 'node:child_process';
import { createRequire } from 'node:module';
import { createHash } from 'node:crypto';
import vm from 'node:vm';
import assert from 'node:assert/strict';

// Provisionamiento externo y visible de un contenedor desechable. No usa
// cadenas de conexion, puertos publicados, volumenes ni bases de la aplicacion.
const folder = path.dirname(fileURLToPath(import.meta.url));
const root = path.resolve(folder, '../../../../../../..');
const sqlFolder = path.join(root, 'Docs/Architecture/Administracion/Sql');
const frontend = process.env.DOCUARCHI_REACT_ROOT ?? 'D:/imagenesda/React/DocuArchiCore.react';
const image = 'mysql:5.7'; // Imagen local; nunca descarga automaticamente.
const database = 'menu_sql_prueba';
const read = name => fs.readFileSync(path.join(sqlFolder, name), 'utf8');
const base = read('01-admin-rbac-menu-base.sql');
const hierarchy = read('02-admin-menu-procesamiento-documental-ocr.sql');
const assignment = read('03-admin-menu-asignacion-usuario.sql');
const report = {
  generatedAtUtc: new Date().toISOString(), status: 'running',
  scope: 'SQL incremental, asignacion individual y arbol con buildMenuTree real',
  fixture: 'Sintetico, provisionado externamente en MySQL Docker aislado',
  image, database, applicationDatabaseTouched: false, portsPublished: false,
  limits: ['No acredita MySQL 5.1 ejecutado', 'No inspecciona DDL/datos reales',
    'No es E2E de login, HTTP, autorizacion backend ni rutas React'],
  cases: [], sources: [], cleanup: 'pending',
};
let container;
const docker = (args, input) => {
  const result = spawnSync('docker', args, {
    input, encoding: 'utf8', timeout: 45000, maxBuffer: 8 * 1024 * 1024,
  });
  if (result.status !== 0 || result.error) {
    throw new Error(`Docker ${args[0]} fallo: ${result.error?.message ?? result.stderr}`);
  }
  return result.stdout.trim();
};
const sql = text => docker(['exec', '-i', container, 'mysql', '-uroot',
  '--batch', '--skip-column-names', '--default-character-set=utf8'], text);
const query = text => sql(`USE ${database};\n${text}`);
const count = table => Number(query(`SELECT COUNT(*) FROM ${table};`));
const reset = () => sql(`DROP DATABASE IF EXISTS ${database};
CREATE DATABASE ${database} CHARACTER SET latin1;
USE ${database};
CREATE TABLE remit_dest_interno (
 id_Remit_Dest_Int INT(10) UNSIGNED NOT NULL PRIMARY KEY
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
INSERT INTO remit_dest_interno VALUES (1),(2),(3);
CREATE TABLE ra_menu_principal (
 IdMenuPrincipal INT(11) NOT NULL PRIMARY KEY,
 NombreModulo VARCHAR(70) NOT NULL, ValueNode VARCHAR(70) NOT NULL,
 ToltipNode TEXT NOT NULL, UrlNode VARCHAR(300) NOT NULL, PageName VARCHAR(60) NOT NULL,
 VisibleNode INT NOT NULL, NodoPlantillaRadicado VARCHAR(60) NOT NULL,
 TipoPlantilla VARCHAR(20) NOT NULL, IdPlantilla INT NOT NULL,
 UrlExterna TEXT NOT NULL, UrlContent TEXT NOT NULL, ValueContent VARCHAR(40) NOT NULL,
 ValueCard VARCHAR(60) NOT NULL, ValueCardConten VARCHAR(120) NOT NULL,
 TIpoModulo VARCHAR(20) NOT NULL, AcesoDirecto INT NOT NULL, IdPadre INT,
 Orden INT NOT NULL, Icono VARCHAR(120) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=latin1;
${base}`);
const prepared = (text, commit = true) => {
  let result = text.replace("SET @menu_bd_esperada := 'REEMPLAZAR_BASE';",
    `SET @menu_bd_esperada := '${database}';`)
    .replace('SET @menu_id_operador_gestion := NULL;', 'SET @menu_id_operador_gestion := 1;');
  if (commit) result = result.replace(/ROLLBACK;\s*$/, 'COMMIT;\n');
  return result;
};
const applyHierarchy = (text = prepared(hierarchy)) => query(text);
const applyAssignment = (text = prepared(assignment).replace(
  'SET @menu_id_usuario_gestion := NULL;', 'SET @menu_id_usuario_gestion := 2;')) => query(text);
const profileAssignment = () => query(`SELECT CONCAT(up.activo, '|', COALESCE(up.motivo,''), '|',
 COALESCE(up.revocado_por,0)) FROM adm_usuario_perfil up
 JOIN adm_perfil p ON p.id_perfil=up.id_perfil WHERE p.codigo='ADMIN_MENU_CONSULTA'
 AND up.id_Remit_Dest_Int=2;`);
const addCase = (name, run) => {
  reset();
  run();
  report.cases.push({ name, status: 'passed' });
  process.stdout.write(`PASS ${report.cases.length}: ${name}\n`);
};

try {
  docker(['image', 'inspect', image, '--format', '{{.Id}}']);
  container = docker(['run', '--detach', '--name', `docuarchi-menu-sql-${process.pid}`,
    '--label', 'docuarchi.purpose=scrum453-menu-sql-review', '--network', 'none',
    '--env', 'MYSQL_ALLOW_EMPTY_PASSWORD=yes', '--tmpfs', '/var/lib/mysql:rw,nosuid', image]);
  assert.match(container, /^[a-f0-9]{64}$/);
  const deadline = Date.now() + 60000;
  let ready = false;
  while (Date.now() < deadline) {
    try {
      // El entrypoint abre primero un servidor temporal para inicializar y
      // luego lo reinicia. SELECT 1 solo no acredita el arranque definitivo.
      if (docker(['logs', container]).includes('MySQL init process done. Ready for start up.')) {
        sql('SELECT 1;'); ready = true; break;
      }
    } catch { /* Esperar arranque local. */ }
    Atomics.wait(new Int32Array(new SharedArrayBuffer(4)), 0, 0, 1000);
  }
  assert.ok(ready, 'MySQL no arranco dentro del plazo');
  report.serverVersion = sql('SELECT VERSION();');
  report.imageId = docker(['inspect', container, '--format', '{{.Image}}']);

  addCase('Parametros sin completar: ninguna escritura', () => {
    applyHierarchy(hierarchy.replace(/ROLLBACK;\s*$/, 'COMMIT;'));
    assert.equal(count('ra_menu_principal'), 4);
    assert.equal(count('adm_perfil'), 1);
  });
  addCase('Ensayo con ROLLBACK conserva la base', () => {
    applyHierarchy(prepared(hierarchy, false));
    assert.equal(count('ra_menu_principal'), 4);
    assert.equal(count('adm_permiso'), 7);
    assert.equal(count('adm_perfil'), 1);
  });
  addCase('Commit: seis nodos y cuatro permisos sin ampliar ADMINISTRADOR', () => {
    applyHierarchy();
    assert.equal(count('ra_menu_principal'), 6);
    assert.equal(count('adm_menu_permiso'), 6);
    assert.equal(count('adm_perfil'), 2);
    assert.equal(count('adm_permiso'), 8);
    assert.equal(count('adm_usuario_perfil'), 0);
    assert.equal(Number(query(`SELECT COUNT(*) FROM adm_perfil_permiso pp JOIN adm_perfil p
      ON p.id_perfil=pp.id_perfil WHERE p.codigo='ADMINISTRADOR';`)), 7);
    assert.equal(Number(query(`SELECT COUNT(*) FROM adm_perfil_permiso pp JOIN adm_perfil p
      ON p.id_perfil=pp.id_perfil WHERE p.codigo='ADMIN_MENU_CONSULTA';`)), 4);
  });
  addCase('Segunda ejecucion no duplica nodos, perfiles ni relaciones', () => {
    applyHierarchy();
    const before = ['ra_menu_principal','adm_perfil','adm_permiso','adm_menu_permiso',
      'adm_perfil_permiso'].map(count);
    applyHierarchy();
    assert.deepEqual(['ra_menu_principal','adm_perfil','adm_permiso','adm_menu_permiso',
      'adm_perfil_permiso'].map(count), before);
  });
  addCase('Colision de ID bloquea todas las escrituras', () => {
    const candidate = prepared(hierarchy).replace('SET @menu_nuevo_id_proceso := 900004;',
      'SET @menu_nuevo_id_proceso := 900001;');
    applyHierarchy(candidate);
    assert.equal(count('ra_menu_principal'), 4);
    assert.equal(count('adm_perfil'), 1);
    assert.equal(count('adm_permiso'), 7);
  });
  addCase('ValueNode duplicado bloquea sin alterar el registro original', () => {
    query(`INSERT INTO ra_menu_principal SELECT 999999, NombreModulo, ValueNode,
      ToltipNode, UrlNode, PageName, VisibleNode, NodoPlantillaRadicado, TipoPlantilla,
      IdPlantilla, UrlExterna, UrlContent, ValueContent, ValueCard, ValueCardConten,
      TIpoModulo, AcesoDirecto, IdPadre, Orden, Icono FROM ra_menu_principal
      WHERE ValueNode='ADM-CTX-HIST-01';`);
    applyHierarchy();
    assert.equal(count('ra_menu_principal'), 5);
    assert.equal(count('adm_perfil'), 1);
  });
  addCase('Se conservan los IDs OCR existentes fuera del rango propuesto', () => {
    applyHierarchy(prepared(hierarchy)
      .replace('SET @menu_nuevo_id_proceso := 900004;', 'SET @menu_nuevo_id_proceso := 910004;')
      .replace('SET @menu_nuevo_id_ocr := 900005;', 'SET @menu_nuevo_id_ocr := 910005;'));
    applyHierarchy();
    assert.equal(query(`SELECT GROUP_CONCAT(IdMenuPrincipal ORDER BY IdMenuPrincipal)
      FROM ra_menu_principal WHERE ValueNode IN ('ADM-PDOC-01','ADM-PDOC-OCR-01');`), '910004,910005');
    assert.equal(count('ra_menu_principal'), 6);
  });
  addCase('Jerarquia base inconsistente bloquea sin mover nodos', () => {
    query("UPDATE ra_menu_principal SET IdPadre=0 WHERE ValueNode='ADM-CTX-HIST-01';");
    applyHierarchy();
    assert.equal(count('ra_menu_principal'), 4);
    assert.equal(count('adm_perfil'), 1);
  });
  addCase('Permiso base inactivo bloquea y no reactiva la concesion', () => {
    query("UPDATE adm_permiso SET activo=0 WHERE codigo='ADM_CTX_HIST_CONSULTA';");
    applyHierarchy();
    assert.equal(count('adm_perfil'), 1);
    assert.equal(query("SELECT activo FROM adm_permiso WHERE codigo='ADM_CTX_HIST_CONSULTA';"), '0');
  });
  addCase('Perfil reutilizado con mas privilegios se rechaza', () => {
    applyHierarchy();
    query(`INSERT INTO adm_perfil_permiso (id_perfil,id_permiso,activo,asignado_en)
      SELECT perfil.id_perfil, permiso.id_permiso, 1, NOW() FROM adm_perfil perfil
      JOIN adm_permiso permiso ON permiso.codigo='ADM_CTX_HIST_OPERAR'
      WHERE perfil.codigo='ADMIN_MENU_CONSULTA';
      UPDATE ra_menu_principal SET Orden=77 WHERE ValueNode='ADM-CTX-HIST-01';`);
    assert.match(query(prepared(hierarchy) + '\nSELECT @menu_precondiciones_ok;'), /(?:^|\n)0$/);
    assert.equal(query("SELECT Orden FROM ra_menu_principal WHERE ValueNode='ADM-CTX-HIST-01';"), '77');
  });
  addCase('Asociacion OCR revocada permanece revocada', () => {
    applyHierarchy();
    query(`UPDATE adm_menu_permiso mp JOIN ra_menu_principal m
      ON m.IdMenuPrincipal=mp.id_menu_principal SET mp.activo=0
      WHERE m.ValueNode='ADM-PDOC-OCR-01';`);
    assert.match(query(prepared(hierarchy) + '\nSELECT @menu_precondiciones_ok;'), /(?:^|\n)0$/);
    assert.equal(query(`SELECT mp.activo FROM adm_menu_permiso mp JOIN ra_menu_principal m
      ON m.IdMenuPrincipal=mp.id_menu_principal WHERE m.ValueNode='ADM-PDOC-OCR-01';`), '0');
  });
  addCase('Asignacion con parametros sin completar no concede acceso', () => {
    applyHierarchy();
    applyAssignment(assignment.replace(/ROLLBACK;\s*$/, 'COMMIT;'));
    assert.equal(count('adm_usuario_perfil'), 0);
  });
  addCase('Asignacion individual e idempotente conserva auditoria y otros usuarios', () => {
    applyHierarchy();
    query(`INSERT INTO adm_usuario_perfil (id_Remit_Dest_Int,id_perfil,activo,asignado_en)
      SELECT 3,id_perfil,1,'2010-01-01' FROM adm_perfil WHERE codigo='ADMINISTRADOR';`);
    applyAssignment();
    query("UPDATE adm_usuario_perfil SET asignado_en='2011-01-01' WHERE id_Remit_Dest_Int=2;");
    applyAssignment();
    assert.equal(count('adm_usuario_perfil'), 2);
    assert.equal(query("SELECT YEAR(asignado_en) FROM adm_usuario_perfil WHERE id_Remit_Dest_Int=2;"), '2011');
    assert.equal(query("SELECT YEAR(asignado_en) FROM adm_usuario_perfil WHERE id_Remit_Dest_Int=3;"), '2010');
    assert.equal(query(`SELECT GROUP_CONCAT(DISTINCT permiso.codigo ORDER BY permiso.codigo)
      FROM adm_usuario_perfil up JOIN adm_perfil_permiso pp ON pp.id_perfil=up.id_perfil
      JOIN adm_permiso permiso ON permiso.id_permiso=pp.id_permiso WHERE up.id_Remit_Dest_Int=2;`),
    'ADM_CTX_HIST_CONSULTA,ADM_MENU_VER,ADM_OCR_ALMACENAMIENTO_CONSULTA,ADM_TERCEROS_HOMONIMIA_CONSULTA');
  });
  addCase('Asignacion revocada solo se reactiva mediante opcion explicita', () => {
    applyHierarchy(); applyAssignment();
    query(`UPDATE adm_usuario_perfil SET activo=0,revocado_en='2015-01-01',revocado_por=1,
      motivo='Revocacion sintetica' WHERE id_Remit_Dest_Int=2;`);
    applyAssignment();
    assert.equal(profileAssignment(), '0|Revocacion sintetica|1');
    applyAssignment(prepared(assignment)
      .replace('SET @menu_id_usuario_gestion := NULL;', 'SET @menu_id_usuario_gestion := 2;')
      .replace('SET @menu_reactivar_asignacion := 0;', 'SET @menu_reactivar_asignacion := 1;'));
    assert.match(profileAssignment(), /^1\|Habilitacion individual.*\|1$/);
    assert.equal(query("SELECT YEAR(revocado_en) FROM adm_usuario_perfil WHERE id_Remit_Dest_Int=2;"), '2015');
  });
  addCase('Operador inexistente bloquea la asignacion', () => {
    applyHierarchy();
    applyAssignment(prepared(assignment)
      .replace('SET @menu_id_usuario_gestion := NULL;', 'SET @menu_id_usuario_gestion := 2;')
      .replace('SET @menu_id_operador_gestion := 1;', 'SET @menu_id_operador_gestion := 999;'));
    assert.equal(count('adm_usuario_perfil'), 0);
  });
  addCase('Ensayo de asignacion con ROLLBACK no persiste accesos', () => {
    applyHierarchy();
    applyAssignment(prepared(assignment, false)
      .replace('SET @menu_id_usuario_gestion := NULL;', 'SET @menu_id_usuario_gestion := 2;'));
    assert.equal(count('adm_usuario_perfil'), 0);
  });
  addCase('Perfil administrativo inactivo no se asigna ni se reactiva', () => {
    applyHierarchy();
    query("UPDATE adm_perfil SET activo=0 WHERE codigo='ADMIN_MENU_CONSULTA';");
    applyAssignment();
    assert.equal(count('adm_usuario_perfil'), 0);
  });
  addCase('Funcion React existente construye y ordena la jerarquia de tres niveles', () => {
    applyHierarchy();
    const raw = query(`SELECT JSON_OBJECT('IdMenuPrincipal',IdMenuPrincipal,
      'NombreModulo',NombreModulo,'ValueNode',ValueNode,'UrlNode',UrlNode,
      'VisibleNode',VisibleNode,'IdPadre',IdPadre,'Orden',Orden,'Icono',Icono)
      FROM ra_menu_principal;`).split('\n').map(line => JSON.parse(line));
    const requireFrontend = createRequire(path.join(frontend, 'package.json'));
    const ts = requireFrontend('typescript');
    const filename = path.join(frontend, 'src/modules/dashboard/utils/buildMenuTree.ts');
    const code = ts.transpileModule(fs.readFileSync(filename, 'utf8'), {
      compilerOptions: { module: ts.ModuleKind.CommonJS, target: ts.ScriptTarget.ES2022 },
    }).outputText;
    const sandbox = { exports: {} };
    vm.runInNewContext(code, sandbox);
    const tree = JSON.parse(JSON.stringify(sandbox.exports.buildMenuTree(raw)));
    assert.equal(tree.length, 1);
    assert.equal(tree[0].ValueNode, 'ADM-PR-00');
    assert.deepEqual(tree[0].children.map(node => node.ValueNode),
      ['ADM-PDOC-01','ADM-CTX-HIST-01','ADM-TER-01']);
    assert.equal(tree[0].children[0].children[0].ValueNode, 'ADM-PDOC-OCR-01');
    assert.equal(tree[0].children[2].children[0].ValueNode, 'ADM-TER-HOM-01');
  });
  addCase('Referencias locales del procedimiento resuelven a archivos existentes', () => {
    for (const link of fs.readFileSync(path.join(folder, 'README.md'), 'utf8')
      .matchAll(/\]\(([^)]+)\)/g)) {
      assert.ok(fs.existsSync(path.resolve(folder, link[1])), `No existe ${link[1]}`);
    }
  });
} catch (error) {
  report.status = 'failed';
  report.error = error.message;
} finally {
  if (container) {
    try { docker(['rm', '--force', container]); report.cleanup = 'removed'; }
    catch (error) { report.cleanup = 'failed'; report.cleanupError = error.message; }
  }
  if (report.status === 'running') report.status = 'passed';
  if (report.cleanup === 'failed') report.status = 'failed';
  const contexts = [
    ...['01-admin-rbac-menu-base.sql','02-admin-menu-procesamiento-documental-ocr.sql',
      '03-admin-menu-asignacion-usuario.sql'].map(name => path.join(sqlFolder, name)),
    path.join(root, '../MiApp.Services/Service/Home/Menu/MenuL.cs'),
    path.join(root, '../MiApp.Repository/Repositorio/Home/Menu/MenuR.cs'),
    path.join(root, '../MiApp.Repository/Repositorio/Administracion/Seguridad/Rbac/IRbacPermissionRepository.cs'),
    path.join(root, '../MiApp.Services/Service/Seguridad/Autorizacion/Constructoras/AdministracionClaimsProvider.cs'),
    path.join(root, '../MiApp.Services/Service/GestorDocumental/Inicio/InicioModuloGestorL.cs'),
    path.join(root, '../MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs'),
    path.join(root, '../MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillService.cs'),
    ...['utils/buildMenuTree.ts','components/Sidebar.tsx','hooks/useMenuItems.ts'].map(name =>
      path.join(frontend, 'src/modules/dashboard', name)),
    path.join(frontend, 'src/app/routes/routes.tsx'), path.join(folder, 'README.md'),
    fileURLToPath(import.meta.url),
  ];
  report.sources = contexts.map(filename => ({
    path: path.relative(root, filename).replaceAll('\\', '/'),
    sha256: createHash('sha256').update(fs.readFileSync(filename)).digest('hex'),
  }));
  fs.mkdirSync(path.join(folder, 'Evidencias'), { recursive: true });
  fs.writeFileSync(path.join(folder, 'Evidencias/verificacion-sql-menu.json'),
    JSON.stringify(report, null, 2) + '\n');
}
process.stdout.write(`Resultado: ${report.status}; ${report.cases.length} casos.\n`);
if (report.status !== 'passed') {
  process.stderr.write(`${report.error ?? report.cleanupError}\n`);
  process.exitCode = 1;
}
