#!/usr/bin/env node
const { Command } = require('commander');
const { loadConfig, ConfigError } = require('./config');
const { createHttpClient } = require('./httpClient');
const { login, AuthError } = require('./auth');
const { fetchOpenApi, discoverEndpoints, OpenApiError } = require('./openapi');
const { runProbe, summarize } = require('./probeRunner');
const { resolveFlow } = require('./flowRegistry');
const { runFlow } = require('./flowRunner');
const { runConcurrency } = require('./concurrencyRunner');
const { loadBusinessRules } = require('./businessRules');
const { parseDurationSeconds } = require('./utils');
const { buildReport, buildFlowReport, writeReports, writeFlowReports } = require('./reporter');
const { mask } = require('./masking');

function buildAuth(loginResult) {
  return {
    loginStatus: 'passed',
    tokenPresent: true,
    tokenPreview: loginResult.token,
    statusCode: loginResult.statusCode,
    durationMs: loginResult.durationMs
  };
}

async function runProbeCommand(options) {
  const startedAt = new Date().toISOString();
  let config;
  let auth = { loginStatus: 'skipped', tokenPresent: false };

  try {
    config = loadConfig(options.config);
    const httpClient = createHttpClient(config);

    const loginResult = await login(config, httpClient);
    auth = buildAuth(loginResult);

    const openApi = await fetchOpenApi(config, httpClient);
    const discovered = discoverEndpoints(openApi, config);
    const results = await runProbe({
      endpoints: discovered,
      openApi,
      config,
      httpClient,
      token: loginResult.token,
      dryRun: options.dryRun === true
    });
    const summary = summarize(results);
    results.summary = summary;

    const hasCritical = summary.unexpected500 > 0 || summary.authFailed > 0;
    const report = buildReport({
      config,
      auth,
      endpoints: results,
      startedAt,
      finishedAt: new Date().toISOString(),
      status: hasCritical ? 'failed' : 'passed'
    });
    const paths = writeReports(report);

    console.log(`Report JSON: ${paths.jsonPath}`);
    console.log(`Report HTML: ${paths.htmlPath}`);
    process.exitCode = hasCritical ? 1 : 0;
  } catch (error) {
    const configForReport = config || { environment: 'unknown', baseUrl: 'unknown' };
    const classification = error instanceof ConfigError || error instanceof AuthError || error instanceof OpenApiError
      ? 'failed'
      : 'failed';
    const report = buildReport({
      config: configForReport,
      auth,
      endpoints: [],
      startedAt,
      finishedAt: new Date().toISOString(),
      status: classification
    });
    report.failures = [{ message: mask(error.message), type: error.name }];
    try {
      const paths = writeReports(report);
      console.error(`Report JSON: ${paths.jsonPath}`);
      console.error(`Report HTML: ${paths.htmlPath}`);
    } catch {
      // Avoid hiding the original error if report writing also fails.
    }
    console.error(mask(error.message));
    process.exitCode = 2;
  }
}

async function runFlowCommand(options) {
  const startedAt = new Date().toISOString();
  let config;
  let auth = { loginStatus: 'skipped', tokenPresent: false };

  try {
    config = loadConfig(options.config);
    if (options.env) config.environment = options.env;
    const httpClient = createHttpClient(config);
    const loginResult = await login(config, httpClient);
    auth = buildAuth(loginResult);
    const openApi = await fetchOpenApi(config, httpClient);
    const discovered = discoverEndpoints(openApi, config);
    const plan = resolveFlow({
      flowName: options.flow || config.flow.defaultMode || 'auto',
      endpoints: discovered,
      openApi,
      config
    });

    let flowResult = {
      status: plan.status,
      context: {},
      executedSteps: [],
      missingInputs: plan.missingInputs || [],
      createdResources: [],
      failures: [],
      warnings: []
    };
    let concurrency = null;

    if (!options.dryRun) {
      const runOptions = {
        env: config.environment,
        allowMutations: options.allowMutations === true,
        allowDestructive: options.allowDestructive === true
      };
      const concurrencyCount = Number(options.concurrency || 1);
      if (concurrencyCount > 1) {
        concurrency = await runConcurrency({
          plan,
          openApi,
          config,
          httpClient,
          token: loginResult.token,
          options: {
            ...runOptions,
            concurrency: concurrencyCount,
            durationSeconds: parseDurationSeconds(options.duration, 1)
          }
        });
        flowResult = {
          ...flowResult,
          status: Object.values(concurrency.thresholds).every((item) => item.passed) ? 'passed' : 'failed'
        };
      } else {
        flowResult = await runFlow({
          plan,
          openApi,
          config,
          httpClient,
          token: loginResult.token,
          options: runOptions
        });
      }
    }

    const businessRuleValidations = loadBusinessRules(config, plan.flow);
    const status = options.dryRun
      ? (plan.status === 'needs_input' ? 'needs_input' : 'passed')
      : flowResult.status;
    const report = buildFlowReport({
      config,
      auth,
      plan,
      flowResult,
      businessRuleValidations,
      concurrency,
      startedAt,
      finishedAt: new Date().toISOString(),
      status
    });
    const paths = writeFlowReports(report);

    console.log(`Report JSON: ${paths.jsonPath}`);
    console.log(`Report HTML: ${paths.htmlPath}`);
    if (status === 'needs_input' && options.interactive === false) process.exitCode = 3;
    else process.exitCode = status === 'failed' ? 1 : 0;
  } catch (error) {
    const configForReport = config || { environment: 'unknown', baseUrl: 'unknown' };
    const report = buildFlowReport({
      config: configForReport,
      auth,
      plan: { flow: options.flow || 'auto', mode: 'unknown', steps: [], missingInputs: [] },
      flowResult: { status: 'failed', failures: [{ message: mask(error.message), type: error.name }] },
      startedAt,
      finishedAt: new Date().toISOString(),
      status: 'failed'
    });
    report.failures = [{ message: mask(error.message), type: error.name }];
    try {
      const paths = writeFlowReports(report);
      console.error(`Report JSON: ${paths.jsonPath}`);
      console.error(`Report HTML: ${paths.htmlPath}`);
    } catch {
      // Avoid hiding the original error if report writing also fails.
    }
    console.error(mask(error.message));
    process.exitCode = 2;
  }
}

const program = new Command();
program
  .name('e2e-agent')
  .description('DocuArchi.Api technical E2E probe agent');

program
  .command('probe')
  .requiredOption('--config <path>', 'Path to local config JSON')
  .option('--dry-run', 'Discover and classify endpoints without executing discovered APIs')
  .action(runProbeCommand);

program
  .command('e2e-agent')
  .requiredOption('--config <path>', 'Path to local config JSON')
  .option('--flow <name>', 'Flow name or auto', 'auto')
  .option('--env <environment>', 'Override environment from config')
  .option('--dry-run', 'Plan flow without executing business endpoints')
  .option('--no-interactive', 'Do not ask for input; fail with needs_input when required')
  .option('--allow-mutations', 'Allow POST/PUT/PATCH flow steps')
  .option('--allow-destructive', 'Allow DELETE flow steps when config also allows it')
  .option('--concurrency <number>', 'Parallel workers for the selected flow')
  .option('--duration <value>', 'Concurrency duration, e.g. 30s or 1m')
  .action(runFlowCommand);

program.parseAsync(process.argv);
