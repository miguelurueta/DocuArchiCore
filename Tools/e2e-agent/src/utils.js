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

function sha256Buffer(buffer) {
  return crypto.createHash('sha256').update(buffer).digest('hex');
}

function sha256File(filePath) {
  return sha256Buffer(fs.readFileSync(filePath));
}

function parseDurationSeconds(value, fallback = 0) {
  if (value == null || value === '') return fallback;
  const text = String(value).trim().toLowerCase();
  const match = text.match(/^(\d+)(ms|s|m)?$/);
  if (!match) return fallback;
  const amount = Number(match[1]);
  const unit = match[2] || 's';
  if (unit === 'ms') return Math.max(1, Math.ceil(amount / 1000));
  if (unit === 'm') return amount * 60;
  return amount;
}

function percentile(values, p) {
  if (!values.length) return 0;
  const sorted = [...values].sort((a, b) => a - b);
  const index = Math.ceil((p / 100) * sorted.length) - 1;
  return sorted[Math.max(0, Math.min(sorted.length - 1, index))];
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
  sha256Buffer,
  sha256File,
  parseDurationSeconds,
  percentile,
  getByPath,
  ensureDir,
  repoRelative,
  matchesAny,
  sleep
};
