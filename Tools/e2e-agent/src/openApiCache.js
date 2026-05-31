const fs = require('node:fs');
const path = require('node:path');
const { createHash } = require('node:crypto');
const { ensureDir, repoRelative } = require('./utils');

function cacheSettings(config = {}) {
  return {
    enabled: config.openApiCache?.enabled === true,
    ttlMinutes: Number(config.openApiCache?.ttlMinutes ?? 5)
  };
}

function cacheKey(config = {}) {
  return createHash('sha256')
    .update(`${config.baseUrl || ''}|${config.openApiUrl || ''}`)
    .digest('hex')
    .slice(0, 24);
}

function cachePath(config = {}) {
  return path.join(repoRelative('.tmp', 'openapi-cache'), `${cacheKey(config)}.json`);
}

function readOpenApiCache(config = {}) {
  const settings = cacheSettings(config);
  if (!settings.enabled) return { hit: false, status: 'disabled', data: null };
  if (!Number.isFinite(settings.ttlMinutes) || settings.ttlMinutes <= 0) {
    return { hit: false, status: 'invalid_ttl', data: null };
  }

  const filePath = cachePath(config);
  if (!fs.existsSync(filePath)) return { hit: false, status: 'miss', data: null };

  try {
    const parsed = JSON.parse(fs.readFileSync(filePath, 'utf8'));
    const ageMs = Date.now() - Date.parse(parsed.cachedAt || 0);
    if (!Number.isFinite(ageMs) || ageMs > settings.ttlMinutes * 60 * 1000) {
      return { hit: false, status: 'expired', data: null, path: filePath };
    }
    return { hit: true, status: 'hit', data: parsed.data, path: filePath, cachedAt: parsed.cachedAt };
  } catch {
    return { hit: false, status: 'corrupt', data: null, path: filePath };
  }
}

function writeOpenApiCache(config = {}, data) {
  const settings = cacheSettings(config);
  if (!settings.enabled) return { written: false, status: 'disabled' };
  try {
    const dir = repoRelative('.tmp', 'openapi-cache');
    ensureDir(dir);
    const filePath = cachePath(config);
    fs.writeFileSync(filePath, JSON.stringify({ cachedAt: new Date().toISOString(), data }, null, 2), 'utf8');
    return { written: true, status: 'written', path: filePath };
  } catch (error) {
    return { written: false, status: 'write_failed', error: error.message };
  }
}

module.exports = {
  cacheSettings,
  cachePath,
  readOpenApiCache,
  writeOpenApiCache
};
