const fs = require('node:fs');
const path = require('node:path');
const { repoRelative, sha256Buffer } = require('./utils');

const CONTENT_TYPES = {
  '.pdf': 'application/pdf',
  '.txt': 'text/plain',
  '.json': 'application/json',
  '.jpg': 'image/jpeg',
  '.jpeg': 'image/jpeg',
  '.png': 'image/png'
};

function resolveFixture(config, nameOrPath) {
  const configured = config.fixtures?.files?.[nameOrPath] || nameOrPath;
  const absolutePath = path.isAbsolute(configured)
    ? configured
    : repoRelative(configured);
  if (!fs.existsSync(absolutePath)) {
    return { ok: false, classification: 'fixture_missing', path: absolutePath };
  }

  const bytes = fs.readFileSync(absolutePath);
  const extension = path.extname(absolutePath);
  return {
    ok: true,
    path: absolutePath,
    fileName: path.basename(absolutePath),
    extension,
    sizeBytes: bytes.length,
    sha256: sha256Buffer(bytes),
    contentType: CONTENT_TYPES[extension.toLowerCase()] || 'application/octet-stream',
    bytes
  };
}

function metadataOnly(fixture) {
  if (!fixture || !fixture.ok) return fixture;
  const { bytes, ...metadata } = fixture;
  return metadata;
}

module.exports = {
  resolveFixture,
  metadataOnly
};
