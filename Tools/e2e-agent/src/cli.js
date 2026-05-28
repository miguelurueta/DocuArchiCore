#!/usr/bin/env node
const { Command } = require('commander');
const { loadConfig, ConfigError } = require('./config');
const { createHttpClient } = require('./httpClient');
const { login, AuthError } = require('./auth');
const { fetchOpenApi, discoverEndpoints, OpenApiError } = require('./openapi');
const { runProbe, summarize } = require('./probeRunner');
const { buildReport, writeReports } = require('./reporter');
const { mask } = require('./masking');

async function run(options) {
  const startedAt = new Date().toISOString();
  let config;
  let auth = { loginStatus: 'skipped', tokenPresent: false };

  try {
    config = loadConfig(options.config);
    const httpClient = createHttpClient(config);

    const loginResult = await login(config, httpClient);
    auth = {
      loginStatus: 'passed',
      tokenPresent: true,
      tokenPreview: loginResult.token,
      statusCode: loginResult.statusCode,
      durationMs: loginResult.durationMs
    };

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

const program = new Command();
program
  .name('e2e-agent')
  .description('DocuArchi.Api technical E2E probe agent');

program
  .command('probe')
  .requiredOption('--config <path>', 'Path to local config JSON')
  .option('--dry-run', 'Discover and classify endpoints without executing discovered APIs')
  .action(run);

program.parseAsync(process.argv);
