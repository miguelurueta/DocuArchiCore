const path = require('node:path');
const { Command } = require('commander');
const { loadConfig } = require('./src/config');
const { writeScenarioReports } = require('./src/reporter');
const { planificarMatrizConsultasRbac, ejecutarMatrizConsultasRbac, crearInformeMatrizConsultasRbac } = require('./src/scrum504RbacE2e');

async function ejecutarYReportarConsultasRbac(configPath) {
  let config;
  try { config = loadConfig(configPath); }
  catch { throw new Error('RBAC_E2E_CONFIGURACION_LOCAL_NO_DISPONIBLE'); }
  const evidence = await ejecutarMatrizConsultasRbac(config);
  let paths;
  try { paths = writeScenarioReports(crearInformeMatrizConsultasRbac(config, evidence)); }
  catch { throw new Error('RBAC_E2E_NO_SE_PUDO_ESCRIBIR_INFORME'); }
  return { evidence, paths };
}

if (require.main === module) {
  const command = new Command().option('--dry-run', 'Validar y mostrar los tres escenarios sin configuración ni red')
    .option('--live', 'Ejecutar login real y consultas con el fixture local configurado')
    .option('--config <path>', 'Configuración local del agente', path.join(__dirname, 'config.local.json')).parse();
  const options = command.opts();
  (async () => {
    if (options.live && options.dryRun) throw new Error('RBAC_E2E_MODOS_INCOMPATIBLES');
    if (!options.live) {
      console.log(JSON.stringify({ issueKey: 'SCRUM-504', mode: 'dry_run_local', scenarios: planificarMatrizConsultasRbac(),
        additionalLiveChecks: ['401 sin token e inválido en ocho rutas', 'identidades y permisos ADM exactos', 'paginación y unión de perfiles de origen'] }, null, 2));
      return;
    }
    const { evidence, paths } = await ejecutarYReportarConsultasRbac(options.config);
    console.log(JSON.stringify({ outcome: evidence.outcome, verifiedSteps: evidence.steps.length, failures: evidence.failures, reports: paths }, null, 2));
    process.exitCode = evidence.outcome === 'passed' ? 0 : 1;
  })().catch(() => { console.error('RBAC_E2E_EJECUCION_O_CONFIGURACION_FALLIDA'); process.exitCode = 2; });
}

module.exports = { ejecutarYReportarConsultasRbac };
