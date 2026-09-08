#!/usr/bin/env node
const fs = require('node:fs');
const path = require('node:path');
const { Command } = require('commander');
const { loadConfig, ConfigError, configForAuthProfile } = require('./config');
const { createHttpClient } = require('./httpClient');
const { login, AuthError } = require('./auth');
const { fetchOpenApi, discoverEndpoints, OpenApiError } = require('./openapi');
const { runProbe, summarize } = require('./probeRunner');
const { resolveFlow } = require('./flowRegistry');
const { runFlow } = require('./flowRunner');
const { runConcurrency } = require('./concurrencyRunner');
const { loadBusinessRules } = require('./businessRules');
const { parseDurationSeconds } = require('./utils');
const { buildReport, buildFlowReport, writeReports, writeFlowReports, writeFlowInputCsv, writeFlowInputExcel, writeFlowInputTemplate } = require('./reporter');
const { mask } = require('./masking');
const { createRateLimiter } = require('./rateLimiter');
const { createCircuitBreaker } = require('./circuitBreaker');
const { filterEndpoints, hasEndpointFilters } = require('./endpointFilter');
const { buildRequestDefaults } = require('./flowConfigurator');
const { applyCsvToInputTemplate, applyExcelToInputTemplate, buildFlowInputCsv, buildFlowInputExcel, buildFlowInputTemplate, mergeInputDefaults } = require('./flowInputFile');
const { runNegativeCases } = require('./negativeRunner');
const { resolveFixture } = require('./fixtureManager');
const { normalizeLoadOptions, validateLoadGuards } = require('./loadGuards');
const { runFlowLoad, runProbeLoad } = require('./loadRunner');
const { buildLoadReport, writeLoadReports } = require('./loadReporter');
const { buildE2eInventory, renderE2eInventory } = require('./e2eInventory');
const { loadScenario, ScenarioError } = require('./scenarioSchema');
const { runScenario, buildScenarioDryRun } = require('./scenarioRunner');
const { runScenarioLoad } = require('./scenarioLoadRunner');
const { buildScenarioReport, writeScenarioReports } = require('./reporter');

function buildAuth(loginResult) {
  return {
    loginStatus: 'passed',
    tokenPresent: true,
    tokenPreview: loginResult.token,
    statusCode: loginResult.statusCode,
    durationMs: loginResult.durationMs
  };
}

function resolveReadablePath(filePath) {
  const candidates = [
    path.resolve(process.cwd(), filePath),
    path.resolve(__dirname, '..', filePath),
    path.resolve(__dirname, '..', '..', '..', filePath)
  ];
  return candidates.find((candidate) => fs.existsSync(candidate)) || candidates[0];
}

function loadInputFile(inputFile) {
  if (!inputFile) return null;
  const absolutePath = resolveReadablePath(inputFile);
  const parsed = JSON.parse(fs.readFileSync(absolutePath, 'utf8'));
  return { absolutePath, data: parsed };
}

function applyFixtureRuntimeOptions(config, options = {}) {
  if (!options.fixture && !options.chunkSize) return {};
  const fixtureName = options.fixture || 'smallPdf';
  const fixture = resolveFixture(config, fixtureName);
  if (!fixture.ok) throw new ConfigError(`Fixture not found: ${fixture.path}`);
  const chunkSizeBytes = Number(options.chunkSize || 0);
  const numeroChunks = chunkSizeBytes > 0 ? Math.ceil(fixture.sizeBytes / chunkSizeBytes) : 1;
  config.requestDefaults = {
    ...(config.requestDefaults || {}),
    NombreOriginal: fixture.fileName,
    TamanoBytes: fixture.sizeBytes,
    Extension: fixture.extension,
    HashSha256Esperado: fixture.sha256,
    NumeroChunks: numeroChunks
  };
  return {
    fixtureName,
    chunkSizeBytes,
    numeroChunks,
    fixture: {
      fileName: fixture.fileName,
      extension: fixture.extension,
      sizeBytes: fixture.sizeBytes,
      sha256: fixture.sha256,
      contentType: fixture.contentType
    }
  };
}

function parseValue(rawValue) {
  const value = String(rawValue);
  if (value === 'true') return true;
  if (value === 'false') return false;
  if (value === 'null') return null;
  if (/^-?\d+(\.\d+)?$/.test(value)) return Number(value);
  try {
    return JSON.parse(value);
  } catch {
    return value;
  }
}

function collectOptionValues(value) {
  if (value == null) return [];
  return Array.isArray(value) ? value : [value];
}

function appendOptionValue(value, previous) {
  return [...(previous || []), value];
}

function parseAssignments(values) {
  const result = {};
  for (const assignment of collectOptionValues(values)) {
    const [key, ...rest] = String(assignment).split('=');
    if (!key || rest.length === 0) {
      throw new ConfigError(`Invalid assignment "${assignment}". Expected key=value`);
    }
    result[key] = parseValue(rest.join('='));
  }
  return result;
}

async function runInputAddCommand(options) {
  try {
    const input = loadInputFile(options.file);
    const data = input.data;
    data.payloadOverrides = data.payloadOverrides || {};
    data.optionalRequestDefaults = data.optionalRequestDefaults || {};
    data.requestDefaults = data.requestDefaults || {};

    const values = parseAssignments(options.field || options.set);
    if (options.section) {
      const current = data.payloadOverrides[options.section];
      if (options.mode === 'object') {
        data.payloadOverrides[options.section] = {
          ...(current && typeof current === 'object' && !Array.isArray(current) ? current : {}),
          ...values
        };
      } else {
        const items = Array.isArray(current) ? current : [];
        items.push(values);
        data.payloadOverrides[options.section] = items;
      }
    } else {
      Object.assign(data.requestDefaults, values);
    }

    fs.writeFileSync(input.absolutePath, `${JSON.stringify(data, null, 2)}\n`, 'utf8');
    console.log(`Updated input file: ${input.absolutePath}`);
    if (options.section) {
      console.log(`Section: payloadOverrides.${options.section}`);
    } else {
      console.log('Section: requestDefaults');
    }
    process.exitCode = 0;
  } catch (error) {
    console.error(mask(error.message));
    process.exitCode = 2;
  }
}

async function runInputImportCsvCommand(options) {
  try {
    const input = loadInputFile(options.file);
    const csvPath = resolveReadablePath(options.csv);
    const csvText = fs.readFileSync(csvPath, 'utf8');
    const updated = applyCsvToInputTemplate(input.data, csvText);
    fs.writeFileSync(input.absolutePath, `${JSON.stringify(updated, null, 2)}\n`, 'utf8');
    console.log(`Updated input file: ${input.absolutePath}`);
    console.log(`Imported CSV: ${csvPath}`);
    process.exitCode = 0;
  } catch (error) {
    console.error(mask(error.message));
    process.exitCode = 2;
  }
}

async function runInputImportExcelCommand(options) {
  try {
    const input = loadInputFile(options.file);
    const excelPath = resolveReadablePath(options.excel);
    const excelText = fs.readFileSync(excelPath, 'utf8');
    const updated = applyExcelToInputTemplate(input.data, excelText);
    fs.writeFileSync(input.absolutePath, `${JSON.stringify(updated, null, 2)}\n`, 'utf8');
    console.log(`Updated input file: ${input.absolutePath}`);
    console.log(`Imported Excel: ${excelPath}`);
    process.exitCode = 0;
  } catch (error) {
    console.error(mask(error.message));
    process.exitCode = 2;
  }
}

function printFlowGuidance({ status, plan, flowResult, reportPaths }) {
  const missingInputs = flowResult?.missingInputs || plan?.missingInputs || [];
  const recommendations = [
    ...new Set(missingInputs.map((item) => item.recommendation).filter(Boolean))
  ];
  const steps = plan?.steps || [];

  console.log(`Flow status: ${status}`);
  console.log(`Planned steps: ${(plan?.steps || []).length}`);
  console.log(`Auto mappings: ${(plan?.autoMappings || []).length}`);
  console.log(`Missing inputs: ${missingInputs.length}`);
  if (reportPaths) {
    console.log(`Open report: ${reportPaths.htmlPath}`);
    if (reportPaths.inputPath) console.log(`Flow inputs: ${reportPaths.inputPath}`);
  }

  if (steps.length) {
    console.log('Candidate APIs in this flow:');
    for (const step of steps.slice(0, 10)) {
      console.log(`- ${step.method} ${step.path}`);
    }
    if (steps.length > 10) {
      console.log(`- ... ${steps.length - 10} more in the HTML/JSON report`);
    }
    console.log('Useful filters:');
    console.log('- npm.cmd --prefix Tools/e2e-agent run list:apis -- --target <texto>');
    console.log('- npm.cmd --prefix Tools/e2e-agent run flow:dry -- --target <texto>');
  }

  if ((plan?.autoMappings || []).length) {
    console.log('Auto mappings detected:');
    for (const mapping of plan.autoMappings.slice(0, 10)) {
      console.log(`- ${mapping.field}: ${mapping.producerStep} -> ${mapping.consumerStep}`);
    }
    if (plan.autoMappings.length > 10) {
      console.log(`- ... ${plan.autoMappings.length - 10} more in the HTML/JSON report`);
    }
  }

  if (!missingInputs.length) {
    const target = plan?.filters?.target ? ` -- --target ${plan.filters.target}` : '';
    const inputFile = reportPaths?.inputPath ? ` --input-file "${reportPaths.inputPath}"` : '';
    console.log(`Next: npm.cmd --prefix Tools/e2e-agent run flow:auto${target}${inputFile} --allow-mutations`);
    return;
  }

  console.log('Next required data:');
  for (const item of missingInputs.slice(0, 10)) {
    const field = item.field || item.name || 'unknown';
    const step = item.step ? ` | step=${item.step}` : '';
    console.log(`- ${field}${step}`);
  }
  if (missingInputs.length > 10) {
    console.log(`- ... ${missingInputs.length - 10} more in the HTML/JSON report`);
  }

  console.log('How to continue:');
  for (const recommendation of recommendations.slice(0, 5)) {
    console.log(`- ${recommendation}`);
  }
  if (reportPaths?.inputPath) {
    console.log(`- Edit ${reportPaths.inputPath} > requestDefaults / optionalRequestDefaults`);
  } else {
    console.log('- Edit Tools/e2e-agent/config.local.json > defaults or config.flows');
  }
  console.log('- Re-run: npm.cmd --prefix Tools/e2e-agent run flow:dry');
}

async function runProbeCommand(options) {
  const startedAt = new Date().toISOString();
  let config;
  let auth = { loginStatus: 'skipped', tokenPresent: false };

  try {
    config = loadConfig(options.config);
    const httpClient = createHttpClient(config);
    const rateLimiter = createRateLimiter(config);
    const circuitBreaker = createCircuitBreaker(config);

    const loginResult = await login(config, httpClient);
    auth = buildAuth(loginResult);

    const swaggerStarted = Date.now();
    const openApi = await fetchOpenApi(config, httpClient);
    const discovered = discoverEndpoints(openApi, config);
    const swaggerDurationMs = Date.now() - swaggerStarted;
    const results = await runProbe({
      endpoints: discovered,
      openApi,
      config,
      httpClient,
      token: loginResult.token,
      dryRun: options.dryRun === true,
      runtime: { rateLimiter, circuitBreaker }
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
      status: hasCritical ? 'failed' : 'passed',
      runtime: {
        openApiCache: openApi.__cache || { status: 'unknown' },
        rateLimit: rateLimiter.metrics(),
        circuitBreaker: circuitBreaker.metrics(),
        durations: {
          authMs: loginResult.durationMs,
          swaggerDiscoveryMs: swaggerDurationMs
        }
      }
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

function endpointFiltersFromOptions(options = {}) {
  return {
    target: options.target,
    tag: options.tag,
    dependency: options.dependency,
    method: options.method,
    path: options.path,
    operationId: options.operationId
  };
}

function printEndpointList(endpoints) {
  console.log(`Endpoints discovered: ${endpoints.length}`);
  for (const endpoint of endpoints) {
    const tags = (endpoint.tags || []).join(',');
    console.log(`${endpoint.method.padEnd(6)} ${endpoint.path} | dependency=${endpoint.dependencyType || 'unknown'} | tags=${tags || '-'}`);
  }
}

async function runListApisCommand(options) {
  let config;
  try {
    config = loadConfig(options.config);
    const httpClient = createHttpClient(config);
    const openApi = await fetchOpenApi(config, httpClient);
    const discovered = discoverEndpoints(openApi, config);
    const filters = endpointFiltersFromOptions(options);
    const endpoints = hasEndpointFilters(filters) ? filterEndpoints(discovered, filters) : discovered;
    printEndpointList(endpoints);
    process.exitCode = 0;
  } catch (error) {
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
    const inputFile = loadInputFile(options.inputFile);
    if (inputFile) mergeInputDefaults(config, inputFile.data);
    const fixtureRuntime = applyFixtureRuntimeOptions(config, options);
    if (options.env) config.environment = options.env;
    const httpClient = createHttpClient(config);
    const rateLimiter = createRateLimiter(config);
    const circuitBreaker = createCircuitBreaker(config);
    const loginResult = await login(config, httpClient);
    auth = buildAuth(loginResult);
    const swaggerStarted = Date.now();
    const openApi = await fetchOpenApi(config, httpClient);
    const discovered = discoverEndpoints(openApi, config);
    const swaggerDurationMs = Date.now() - swaggerStarted;
    const plannerStarted = Date.now();
    const plan = resolveFlow({
      flowName: options.flow || config.flow.defaultMode || 'auto',
      endpoints: discovered,
      openApi,
      config,
      filters: endpointFiltersFromOptions(options)
    });
    const plannerDurationMs = Date.now() - plannerStarted;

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
      const flowStarted = Date.now();
      const runOptions = {
        env: config.environment,
        allowMutations: options.allowMutations === true,
        allowDestructive: options.allowDestructive === true,
        fixture: fixtureRuntime.fixtureName,
        chunkSizeBytes: fixtureRuntime.chunkSizeBytes || 0,
        rateLimiter,
        circuitBreaker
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
      flowResult.runtimeDurationMs = Date.now() - flowStarted;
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
      status,
          runtime: {
        openApiCache: openApi.__cache || { status: 'unknown' },
        fixtureRuntime,
        rateLimit: rateLimiter.metrics(),
        circuitBreaker: circuitBreaker.metrics(),
        durations: {
          authMs: loginResult.durationMs,
          swaggerDiscoveryMs: swaggerDurationMs,
          plannerMs: plannerDurationMs,
          flowExecutionMs: flowResult.runtimeDurationMs || 0
        }
      }
    });
    const paths = writeFlowReports(report);
    if (options.dryRun) {
      const generated = buildRequestDefaults({ plan, openApi, config });
      const template = buildFlowInputTemplate({ report, plan, config, generated });
      paths.inputPath = writeFlowInputTemplate(report, template);
      paths.inputCsvPath = writeFlowInputCsv(report, buildFlowInputCsv(template));
      paths.inputExcelPath = writeFlowInputExcel(report, buildFlowInputExcel(template));
    }

    console.log(`Report JSON: ${paths.jsonPath}`);
    console.log(`Report HTML: ${paths.htmlPath}`);
    if (paths.inputPath) console.log(`Flow inputs JSON: ${paths.inputPath}`);
    if (paths.inputCsvPath) console.log(`Flow inputs CSV: ${paths.inputCsvPath}`);
    if (paths.inputExcelPath) console.log(`Flow inputs Excel: ${paths.inputExcelPath}`);
    printFlowGuidance({ status, plan, flowResult, reportPaths: paths });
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

async function runNegativeCommand(options) {
  const startedAt = new Date().toISOString();
  let config;
  let auth = { loginStatus: 'skipped', tokenPresent: false };

  try {
    config = loadConfig(options.config);
    const inputFile = loadInputFile(options.inputFile);
    if (!inputFile) throw new ConfigError('flow:negative requires --input-file generated by flow:dry');
    if (options.env) config.environment = options.env;
    const httpClient = createHttpClient(config);
    const rateLimiter = createRateLimiter(config);
    const circuitBreaker = createCircuitBreaker(config);
    const loginResult = await login(config, httpClient);
    auth = buildAuth(loginResult);
    const openApi = await fetchOpenApi(config, httpClient);
    const discovered = discoverEndpoints(openApi, config);
    const plan = resolveFlow({
      flowName: options.flow || config.flow.defaultMode || 'auto',
      endpoints: discovered,
      openApi,
      config,
      filters: endpointFiltersFromOptions(options)
    });
    const negative = await runNegativeCases({
      plan,
      openApi,
      config,
      httpClient,
      token: loginResult.token,
      input: inputFile.data,
      options: {
        env: config.environment,
        allowMutations: options.allowMutations === true,
        allowDestructive: false,
        rateLimiter,
        circuitBreaker
      }
    });
    const executedSteps = negative.cases.flatMap((item) =>
      (item.executedSteps || []).map((step) => ({
        ...step,
        negativeCase: item.name,
        negativeClassification: item.classification
      }))
    );
    const status = negative.failed > 0 ? 'failed' : (negative.warnings > 0 ? 'warning' : 'passed');
    const report = buildFlowReport({
      config,
      auth,
      plan: { ...plan, flow: 'negative', filters: { ...(plan.filters || {}), target: options.target || plan.filters?.target, mode: 'negative' } },
      flowResult: {
        status,
        context: {},
        executedSteps,
        missingInputs: [],
        createdResources: [],
        failures: negative.cases.filter((item) => item.classification.startsWith('failed_negative')),
        warnings: negative.cases.filter((item) => item.classification === 'warning_negative_not_rejected')
      },
      businessRuleValidations: [],
      concurrency: null,
      startedAt,
      finishedAt: new Date().toISOString(),
      status,
      runtime: {
        negative,
        rateLimit: rateLimiter.metrics(),
        circuitBreaker: circuitBreaker.metrics()
      }
    });
    report.negative = negative;
    const paths = writeFlowReports(report);
    console.log(`Report JSON: ${paths.jsonPath}`);
    console.log(`Report HTML: ${paths.htmlPath}`);
    console.log(`Negative cases: ${negative.total}, passed=${negative.passed}, warnings=${negative.warnings}, failed=${negative.failed}`);
    process.exitCode = status === 'failed' ? 1 : 0;
  } catch (error) {
    console.error(mask(error.message));
    process.exitCode = 2;
  }
}

function loadModeTarget(options = {}) {
  return options.target || options.tag || options.path || options.operationId || options.dependency || options.method || 'all';
}

function runInventoryCommand(options) {
  try {
    const format = String(options.format || 'human').toLowerCase();
    if (!['human', 'json'].includes(format)) throw new ConfigError('--format must be human or json');
    const inventory = buildE2eInventory({ scope: options.scope || '' });
    console.log(format === 'json' ? JSON.stringify(inventory, null, 2) : renderE2eInventory(inventory));
    process.exitCode = 0;
  } catch (error) {
    console.error(mask(error.message));
    process.exitCode = 2;
  }
}

function virtualUserIndex(virtualUserId) {
  const match = /-(\d+)$/.exec(String(virtualUserId));
  return match ? Number(match[1]) - 1 : -1;
}

function createVirtualUserTokenResolver({ config, httpClient, loadOptions, loginFn = login }) {
  const tokenByVirtualUser = new Map();
  return async ({ virtualUserId }) => {
    if (tokenByVirtualUser.has(virtualUserId)) return tokenByVirtualUser.get(virtualUserId);
    const index = virtualUserIndex(virtualUserId);
    const authProfile = loadOptions.authProfiles[index];
    if (!authProfile) throw new ConfigError(`No auth profile configured for ${virtualUserId}`);
    const profileConfig = configForAuthProfile(config, authProfile);
    const loginResult = await loginFn(profileConfig, httpClient);
    const resolved = { token: loginResult.token, authProfile };
    tokenByVirtualUser.set(virtualUserId, resolved);
    return resolved;
  };
}

async function runScenarioCommand(options, dryRun) {
  try {
    const loaded = loadScenario(options.scenario);
    if (dryRun) {
      console.log(JSON.stringify(buildScenarioDryRun(loaded.scenario), null, 2));
      process.exitCode = 0;
      return;
    }
    const config = configForAuthProfile(loadConfig(options.config), loaded.scenario.authProfile);
    const evidence = await runScenario({
      scenario: loaded.scenario,
      config,
      httpClient: createHttpClient(config),
      options: {
        allowMutations: options.allowMutations === true,
        allowDestructive: options.allowDestructive === true
      }
    });
    const report = buildScenarioReport({
      config,
      scenario: loaded.scenario,
      evidence,
      scenarioPath: loaded.absolutePath
    });
    const paths = writeScenarioReports(report);
    console.log(`Scenario status: ${evidence.outcome}`);
    console.log(`Report JSON: ${paths.jsonPath}`);
    console.log(`Report HTML: ${paths.htmlPath}`);
    process.exitCode = evidence.outcome === 'passed' ? 0 : (evidence.outcome.startsWith('blocked') ? 3 : 1);
  } catch (error) {
    console.error(mask(error.message));
    process.exitCode = error instanceof ConfigError || error instanceof ScenarioError ? 2 : 4;
  }
}

async function runScenarioLoadCommand(options) {
  let config;
  try {
    const startedAt = new Date().toISOString();
    const loaded = loadScenario(options.scenario);
    config = loadConfig(options.config);
    const loadOptions = normalizeLoadOptions(config, {
      ...options,
      durationSeconds: options.duration ? parseDurationSeconds(options.duration, 0) : null
    });
    const guard = validateLoadGuards(loadOptions);
    const plan = {
      flow: loaded.scenario.id,
      mode: 'declared_scenario',
      filters: { scenario: loaded.scenario.id },
      steps: loaded.scenario.steps.map((step) => ({
        name: step.id,
        method: step.method,
        path: step.path,
        mutating: ['POST', 'PUT', 'PATCH'].includes(step.method),
        destructive: step.method === 'DELETE'
      })),
      missingInputs: []
    };
    const auth = loadOptions.authPerUser
      ? { loginStatus: 'per_virtual_user', tokenPresent: false, authProfiles: loadOptions.authProfiles }
      : { loginStatus: 'scenario_profile', tokenPresent: false, authProfile: loaded.scenario.authProfile };
    let schedule = { items: [], errors: [], virtualUsers: [], startedAtMs: Date.now(), finishedAtMs: Date.now() };
    if (guard.ok && !options.dryRun) {
      config.probe.timeoutMs = loadOptions.timeoutMs;
      schedule = await runScenarioLoad({
        scenario: loaded.scenario,
        config,
        httpClient: createHttpClient(config),
        loadOptions,
        runtime: { runId: `scenario-load-${Date.now()}` }
      });
    }
    const report = buildLoadReport({
      config,
      auth,
      mode: 'scenario:load',
      target: loaded.scenario.id,
      plan,
      loadOptions,
      schedule,
      startedAt,
      finishedAt: new Date().toISOString(),
      dryRun: options.dryRun === true,
      guard
    });
    const paths = writeLoadReports(report);
    console.log(`Scenario load status: ${report.status}`);
    console.log(`Report JSON: ${paths.jsonPath}`);
    console.log(`Report HTML: ${paths.htmlPath}`);
    process.exitCode = guard.ok ? (report.status === 'failed' ? 1 : 0) : 3;
  } catch (error) {
    console.error(mask(error.message));
    process.exitCode = error instanceof ConfigError || error instanceof ScenarioError ? 2 : 4;
  }
}

function writeLoadDryInputs(paths, report, plan, openApi, config) {
  if (!plan) return {};
  const generated = buildRequestDefaults({ plan, openApi, config });
  const template = buildFlowInputTemplate({ report, plan, config, generated });
  const inputPath = path.join(paths.reportsDir, `${report.runId}.inputs.json`);
  const inputCsvPath = path.join(paths.reportsDir, `${report.runId}.inputs.csv`);
  const inputExcelPath = path.join(paths.reportsDir, `${report.runId}.inputs.xls`);
  const planPath = path.join(paths.reportsDir, `${report.runId}.plan.json`);
  fs.writeFileSync(inputPath, `${JSON.stringify(template, null, 2)}\n`, 'utf8');
  fs.writeFileSync(inputCsvPath, buildFlowInputCsv(template), 'utf8');
  fs.writeFileSync(inputExcelPath, buildFlowInputExcel(template), 'utf8');
  fs.writeFileSync(planPath, `${JSON.stringify(report.plan || {}, null, 2)}\n`, 'utf8');
  return { inputPath, inputCsvPath, inputExcelPath, planPath };
}

async function runLoadCommand(mode, options) {
  const startedAt = new Date().toISOString();
  let config;
  let auth = { loginStatus: 'skipped', tokenPresent: false };

  try {
    config = loadConfig(options.config);
    if (options.env) config.environment = options.env;
    const loadOptions = normalizeLoadOptions(config, {
      ...options,
      durationSeconds: options.duration ? parseDurationSeconds(options.duration, 0) : null
    });
    config.probe.timeoutMs = loadOptions.timeoutMs;
    const guard = validateLoadGuards(loadOptions);
    const target = loadModeTarget(options);
    const inputFile = loadInputFile(options.inputFile);
    if (inputFile && mode === 'flow:load') mergeInputDefaults(config, inputFile.data);
    const httpClient = createHttpClient(config);
    const rateLimiter = createRateLimiter(config);
    const circuitBreaker = createCircuitBreaker(config);

    if (!guard.ok) {
      const report = buildLoadReport({
        config,
        auth,
        mode,
        target,
        loadOptions,
        schedule: { items: [], errors: [], virtualUsers: [], startedAtMs: Date.now(), finishedAtMs: Date.now() },
        startedAt,
        finishedAt: new Date().toISOString(),
        guard
      });
      const paths = writeLoadReports(report);
      console.error(`Load guard blocked: ${guard.failures.map((item) => item.reason).join(', ')}`);
      console.error(`Report JSON: ${paths.jsonPath}`);
      console.error(`Report HTML: ${paths.htmlPath}`);
      process.exitCode = 3;
      return;
    }

    let token = null;
    let tokenResolver = null;
    if (loadOptions.authPerUser) {
      tokenResolver = createVirtualUserTokenResolver({ config, httpClient, loadOptions });
      auth = {
        loginStatus: 'per_virtual_user',
        tokenPresent: false,
        authProfiles: loadOptions.authProfiles
      };
    } else {
      const loginResult = await login(config, httpClient);
      token = loginResult.token;
      auth = buildAuth(loginResult);
    }
    const openApi = await fetchOpenApi(config, httpClient);
    const discovered = discoverEndpoints(openApi, config);
    const filters = endpointFiltersFromOptions(options);
    const endpoints = hasEndpointFilters(filters) ? filterEndpoints(discovered, filters) : discovered;
    let plan = null;
    let schedule = { items: [], errors: [], virtualUsers: [], startedAtMs: Date.now(), finishedAtMs: Date.now() };

    if (mode === 'flow:load') {
      plan = resolveFlow({
        flowName: options.flow || config.flow.defaultMode || 'auto',
        endpoints,
        openApi,
        config,
        filters
      });
      if (!options.dryRun) {
        schedule = await runFlowLoad({
          plan,
          openApi,
          config,
          httpClient,
          token,
          tokenResolver,
          inputData: inputFile?.data,
          loadOptions,
          runtime: {
            runId: `load-${Date.now()}`,
            rateLimiter,
            circuitBreaker
          }
        });
      }
    } else {
      if (!options.dryRun) {
        schedule = await runProbeLoad({
          endpoints,
          openApi,
          config,
          httpClient,
          token,
          tokenResolver,
          loadOptions,
          runtime: { rateLimiter, circuitBreaker }
        });
      }
    }

    const report = buildLoadReport({
      config,
      auth,
      mode,
      target,
      plan,
      loadOptions,
      schedule,
      startedAt,
      finishedAt: new Date().toISOString(),
      dryRun: options.dryRun === true,
      inputCopy: inputFile?.data || null
    });
    const paths = writeLoadReports(report);
    const dryPaths = options.dryRun && mode === 'flow:load'
      ? writeLoadDryInputs(paths, report, plan, openApi, config)
      : {};

    console.log(`Load status: ${report.status}`);
    console.log(`Report JSON: ${paths.jsonPath}`);
    console.log(`Report HTML: ${paths.htmlPath}`);
    console.log(`Metrics JSON: ${paths.metricsPath}`);
    console.log(`Errors JSON: ${paths.errorsPath}`);
    if (dryPaths.inputPath) console.log(`Load inputs JSON: ${dryPaths.inputPath}`);
    if (dryPaths.inputCsvPath) console.log(`Load inputs CSV: ${dryPaths.inputCsvPath}`);
    if (dryPaths.inputExcelPath) console.log(`Load inputs Excel: ${dryPaths.inputExcelPath}`);
    process.exitCode = report.status === 'failed' ? 1 : 0;
  } catch (error) {
    console.error(mask(error.message));
    process.exitCode = error instanceof ConfigError || error instanceof AuthError || error instanceof OpenApiError ? 2 : 4;
  }
}

async function runFlowConfigureCommand(options) {
  try {
    const config = loadConfig(options.config);
    const httpClient = createHttpClient(config);
    const openApi = await fetchOpenApi(config, httpClient);
    const discovered = discoverEndpoints(openApi, config);
    const plan = resolveFlow({
      flowName: options.flow || config.flow.defaultMode || 'auto',
      endpoints: discovered,
      openApi,
      config,
      filters: endpointFiltersFromOptions(options)
    });
    const generated = buildRequestDefaults({ plan, openApi, config });

    console.log(`Flow: ${plan.flow}`);
    console.log(`Planned steps: ${(plan.steps || []).length}`);
    console.log(`Detected request fields: ${generated.fields.length}`);
    if (generated.fixture) {
      console.log(`Fixture: ${generated.fixture.fileName} (${generated.fixture.sizeBytes} bytes)`);
    }
    console.log('Generated requestDefaults:');
    console.log(JSON.stringify(generated.defaults, null, 2));

    if (options.dryRun) {
      process.exitCode = 0;
      return;
    }

    const absolutePath = path.resolve(process.cwd(), options.config);
    const raw = JSON.parse(fs.readFileSync(absolutePath, 'utf8'));
    raw.requestDefaults = { ...(raw.requestDefaults || {}), ...generated.defaults };
    fs.writeFileSync(absolutePath, `${JSON.stringify(raw, null, 2)}\n`, 'utf8');
    console.log(`Updated: ${absolutePath}`);
    console.log(`Next: npm.cmd --prefix Tools/e2e-agent run flow:dry -- --target ${options.target || '<texto>'}`);
    process.exitCode = 0;
  } catch (error) {
    console.error(mask(error.message));
    process.exitCode = 2;
  }
}

const program = new Command();
program
  .name('e2e-agent')
  .description('DocuArchi.Api technical E2E probe agent');

program
  .command('e2e:inventory')
  .option('--scope <text>', 'Functional scope or ticket to discover')
  .option('--format <format>', 'human or json', 'human')
  .action(runInventoryCommand);

program
  .command('scenario:dry')
  .requiredOption('--scenario <id-or-path>', 'Versioned scenario id or JSON path')
  .action((options) => runScenarioCommand(options, true));

program
  .command('scenario:run')
  .requiredOption('--scenario <id-or-path>', 'Versioned scenario id or JSON path')
  .requiredOption('--config <path>', 'Path to local config JSON')
  .option('--allow-mutations', 'Allow explicitly safe negative or mutating scenario steps')
  .option('--allow-destructive', 'Allow reviewed DELETE only when configuration also permits it')
  .action((options) => runScenarioCommand(options, false));

program
  .command('list:apis')
  .requiredOption('--config <path>', 'Path to local config JSON')
  .option('--target <text>', 'Filter endpoints by route or operationId text')
  .option('--tag <name>', 'Filter endpoints by OpenAPI tag')
  .option('--dependency <type>', 'Filter endpoints by dependency type')
  .option('--method <method>', 'Filter endpoints by HTTP method')
  .action(runListApisCommand);

program
  .command('probe')
  .requiredOption('--config <path>', 'Path to local config JSON')
  .option('--dry-run', 'Discover and classify endpoints without executing discovered APIs')
  .action(runProbeCommand);

program
  .command('e2e-agent')
  .requiredOption('--config <path>', 'Path to local config JSON')
  .option('--flow <name>', 'Flow name or auto', 'auto')
  .option('--target <text>', 'Filter auto flow endpoints by route or operationId text')
  .option('--tag <name>', 'Filter auto flow endpoints by OpenAPI tag')
  .option('--dependency <type>', 'Filter auto flow endpoints by dependency type')
  .option('--method <method>', 'Filter auto flow endpoints by HTTP method')
  .option('--env <environment>', 'Override environment from config')
  .option('--dry-run', 'Plan flow without executing business endpoints')
  .option('--input-file <path>', 'Editable flow inputs JSON generated by flow:dry')
  .option('--fixture <name>', 'Fixture key or path to use for binary upload steps')
  .option('--chunk-size <bytes>', 'Split binary fixture into chunks of this size when step has chunkIndex')
  .option('--no-interactive', 'Do not ask for input; fail with needs_input when required')
  .option('--allow-mutations', 'Allow POST/PUT/PATCH flow steps')
  .option('--allow-destructive', 'Allow DELETE flow steps when config also allows it')
  .option('--concurrency <number>', 'Parallel workers for the selected flow')
  .option('--duration <value>', 'Concurrency duration, e.g. 30s or 1m')
  .action(runFlowCommand);

program
  .command('flow:configure')
  .requiredOption('--config <path>', 'Path to local config JSON')
  .option('--flow <name>', 'Flow name or auto', 'auto')
  .option('--target <text>', 'Filter auto flow endpoints by route or operationId text')
  .option('--tag <name>', 'Filter auto flow endpoints by OpenAPI tag')
  .option('--dependency <type>', 'Filter auto flow endpoints by dependency type')
  .option('--method <method>', 'Filter auto flow endpoints by HTTP method')
  .option('--dry-run', 'Print generated defaults without writing config')
  .action(runFlowConfigureCommand);

program
  .command('flow:negative')
  .requiredOption('--config <path>', 'Path to local config JSON')
  .requiredOption('--input-file <path>', 'Editable flow inputs JSON generated by flow:dry')
  .option('--flow <name>', 'Flow name or auto', 'auto')
  .option('--target <text>', 'Filter auto flow endpoints by route or operationId text')
  .option('--tag <name>', 'Filter auto flow endpoints by OpenAPI tag')
  .option('--dependency <type>', 'Filter auto flow endpoints by dependency type')
  .option('--method <method>', 'Filter auto flow endpoints by HTTP method')
  .option('--env <environment>', 'Override environment from config')
  .option('--allow-mutations', 'Allow POST/PUT/PATCH flow steps for negative cases')
  .action(runNegativeCommand);

function addLoadOptions(command) {
  return command
    .requiredOption('--config <path>', 'Path to local config JSON')
    .option('--target <text>', 'Filter endpoints by route or operationId text')
    .option('--tag <name>', 'Filter endpoints by OpenAPI tag')
    .option('--dependency <type>', 'Filter endpoints by dependency type')
    .option('--method <method>', 'Filter endpoints by HTTP method')
    .option('--path <path>', 'Filter endpoints by path text')
    .option('--operation-id <id>', 'Filter endpoints by operationId text')
    .option('--users <number>', 'Virtual users')
    .option('--iterations <number>', 'Iterations per virtual user')
    .option('--duration <value>', 'Optional duration, e.g. 60s or 1m')
    .option('--ramp-up <seconds>', 'Ramp-up seconds')
    .option('--request-delay-ms <number>', 'Delay after each virtual user iteration')
    .option('--timeout-ms <number>', 'HTTP timeout override')
    .option('--max-failures <number>', 'Stop after this many critical failures')
    .option('--stop-on-error', 'Stop on first critical error')
    .option('--auth-per-user', 'Use one configured local auth profile and isolated login per virtual user')
    .option('--allow-mutations', 'Allow POST/PUT/PATCH flow steps')
    .option('--allow-destructive-methods', 'Allow destructive methods when flow policy also permits it')
    .option('--force', 'Allow exceeding local load limits')
    .option('--dry-run', 'Plan load without executing business requests')
    .option('--env <environment>', 'Override environment from config');
}

addLoadOptions(
  program
    .command('flow:load')
    .option('--flow <name>', 'Flow name or auto', 'auto')
    .option('--input-file <path>', 'Editable flow inputs JSON generated by flow:dry')
).action((options) => runLoadCommand('flow:load', options));

addLoadOptions(
  program
    .command('probe:load')
).action((options) => runLoadCommand('probe:load', options));

addLoadOptions(
  program
    .command('scenario:load')
    .requiredOption('--scenario <id-or-path>', 'Versioned scenario id or JSON path')
).action(runScenarioLoadCommand);

program
  .command('input:add')
  .requiredOption('--file <path>', 'Flow inputs JSON generated by flow:dry')
  .option('--section <name>', 'payloadOverrides section to update, e.g. CamposIndexacion')
  .option('--mode <mode>', 'How to write section: array or object', 'array')
  .option('--field <key=value>', 'Field assignment. Repeat for multiple values', appendOptionValue, [])
  .option('--set <key=value>', 'Alias for --field', appendOptionValue, [])
  .action(runInputAddCommand);

program
  .command('input:import-csv')
  .requiredOption('--file <path>', 'Flow inputs JSON generated by flow:dry')
  .requiredOption('--csv <path>', 'CSV edited in Excel')
  .action(runInputImportCsvCommand);

program
  .command('input:import-excel')
  .requiredOption('--file <path>', 'Flow inputs JSON generated by flow:dry')
  .requiredOption('--excel <path>', 'Excel .xls generated by flow:dry')
  .action(runInputImportExcelCommand);

if (require.main === module) {
  program.parseAsync(process.argv);
}

module.exports = {
  createVirtualUserTokenResolver,
  virtualUserIndex
};
