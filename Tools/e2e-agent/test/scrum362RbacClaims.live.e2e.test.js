const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const test = require('node:test');
const { login } = require('../src/auth');
const { loadConfig } = require('../src/config');
const { createHttpClient } = require('../src/httpClient');

const RUN_LIVE = process.env.RUN_SCRUM362_RBAC_CLAIMS_LIVE_E2E === '1';
const EXPECT_NO_ADMIN_PERMISSIONS = process.env.SCRUM362_EXPECT_NO_ADM_PERMISSIONS === '1';
const EXPECTED_ADMIN_PERMISSIONS = String(process.env.SCRUM362_EXPECTED_ADM_PERMISSIONS || '')
  .split(',')
  .map((value) => value.trim())
  .filter(Boolean);

function loadLiveConfig() {
  const configPath = process.env.E2E_CONFIG || path.resolve(__dirname, '..', 'config.local.json');
  const config = loadConfig(configPath);
  config.baseUrl = process.env.E2E_BASE_URL || config.baseUrl;
  config.environment = process.env.E2E_ENVIRONMENT || config.environment || 'local';
  config.probe = {
    ...(config.probe || {}),
    timeoutMs: Number(process.env.E2E_TIMEOUT_MS || config.probe?.timeoutMs || 30000)
  };
  return config;
}

function decodeJwtPayload(token) {
  const parts = String(token || '').split('.');
  assert.ok(parts.length >= 2, 'el token debe tener payload JWT');
  const encodedPayload = parts[1].replace(/-/g, '+').replace(/_/g, '/');
  return JSON.parse(Buffer.from(encodedPayload, 'base64').toString('utf8'));
}

function extractPermissions(payload) {
  const value = payload.perm;
  if (Array.isArray(value)) return value.map(String);
  return value == null ? [] : [String(value)];
}

function summarize(payload, permissions) {
  const adminPermissions = permissions.filter((value) => value.startsWith('ADM_'));
  return {
    hasCanonicalPermClaim: Object.prototype.hasOwnProperty.call(payload, 'perm'),
    totalPermissionCount: permissions.length,
    administrativePermissionCount: adminPermissions.length,
    administrativePermissionsDistinctOrdinal: new Set(adminPermissions).size === adminPermissions.length,
    hasOnlyExpectedAdminPermissions: EXPECTED_ADMIN_PERMISSIONS.length === 0
      || EXPECTED_ADMIN_PERMISSIONS.every((permission) => adminPermissions.includes(permission)),
    expectedAdministrativePermissionCount: EXPECTED_ADMIN_PERMISSIONS.length,
    expectsNoAdministrativePermissions: EXPECT_NO_ADMIN_PERMISSIONS
  };
}

function writeEvidence(evidence) {
  const outputDirectory = path.resolve(__dirname, '..', 'reports', 'scrum-362-rbac-claims-live');
  fs.mkdirSync(outputDirectory, { recursive: true });
  const outputPath = path.join(outputDirectory, 'summary.json');
  fs.writeFileSync(outputPath, JSON.stringify(evidence, null, 2));
  return outputPath;
}

test(
  'SCRUM-362 E2E live: login emite claims administrativos canonicos',
  { skip: RUN_LIVE ? false : 'set RUN_SCRUM362_RBAC_CLAIMS_LIVE_E2E=1 para ejecutar contra API y DB reales' },
  async () => {
    assert.equal(
      EXPECT_NO_ADMIN_PERMISSIONS && EXPECTED_ADMIN_PERMISSIONS.length > 0,
      false,
      'la prueba no puede exigir permisos administrativos y ausencia de ellos simultaneamente'
    );

    const config = loadLiveConfig();
    const httpClient = createHttpClient(config);
    const loginResult = await login(config, httpClient);
    const payload = decodeJwtPayload(loginResult.token);
    const permissions = extractPermissions(payload);
    const evidence = {
      issueKey: 'SCRUM-362',
      generatedAtUtc: new Date().toISOString(),
      scenario: 'login-real-jwt-permisos-administrativos-canonicos',
      login: {
        statusCode: loginResult.statusCode,
        durationMs: loginResult.durationMs
      },
      checks: summarize(payload, permissions)
    };

    const evidencePath = writeEvidence(evidence);
    assert.ok(fs.existsSync(evidencePath), 'debe escribir evidencia E2E sanitizada');
    assert.equal(evidence.checks.hasCanonicalPermClaim, true, 'el JWT debe usar la claim canonica perm');
    assert.equal(
      evidence.checks.administrativePermissionsDistinctOrdinal,
      true,
      'los permisos administrativos no deben repetirse de forma exacta'
    );

    if (EXPECT_NO_ADMIN_PERMISSIONS) {
      assert.equal(evidence.checks.administrativePermissionCount, 0, 'el usuario sin perfil no debe recibir ADM_*');
    }

    if (EXPECTED_ADMIN_PERMISSIONS.length > 0) {
      assert.equal(
        evidence.checks.hasOnlyExpectedAdminPermissions,
        true,
        'el JWT debe contener los permisos administrativos configurados para el usuario E2E'
      );
    }
  }
);
