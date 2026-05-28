const crypto = require('node:crypto');
const fs = require('node:fs');
const path = require('node:path');

function trimSlashes(value) {
  return String(value || '').replace(/^\/+|\/+$/g, '');
}

function joinUrl(baseUrl, relativeUrl) {
  const base = String(baseUrl || '').replace(/\/+$/g, '');
  const rel = String(relativeUrl || '').replace(/^\/+/g, '');
  return `${base}/${rel}`;
}

function timestamp() {
  return new Date().toISOString().replace(/[-:]/g, '').replace(/\.\d{3}Z$/, 'Z');
}

function guid() {
  return crypto.randomUUID();
}

function getByPath(source, dotPath) {
  if (!dotPath) return undefined;
  return String(dotPath)
    .split('.')
    .filter(Boolean)
    .reduce((acc, key) => (acc == null ? undefined : acc[key]), source);
}

function ensureDir(dirPath) {
  fs.mkdirSync(dirPath, { recursive: true });
}

function repoRelative(...parts) {
  return path.resolve(__dirname, '..', ...parts);
}

function wildcardToRegExp(pattern) {
  const escaped = String(pattern)
    .replace(/[.+^${}()|[\]\\]/g, '\\$&')
    .replace(/\*/g, '.*');
  return new RegExp(`^${escaped}$`, 'i');
}

function matchesAny(value, patterns = []) {
  return patterns.some((pattern) => wildcardToRegExp(pattern).test(value));
}

function sleep(ms) {
  return new Promise((resolve) => setTimeout(resolve, ms));
}

module.exports = {
  trimSlashes,
  joinUrl,
  timestamp,
  guid,
  getByPath,
  ensureDir,
  repoRelative,
  matchesAny,
  sleep
};
