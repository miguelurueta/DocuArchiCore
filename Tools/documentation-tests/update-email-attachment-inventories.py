"""Refresh compiled signatures after the SCRUM-246 additive change.

Run the existing SCRUM244/245_EXPORT_SYMBOLS modes first. This is generation,
not validation; rerun contract tests without export flags afterwards.
"""
import json
from pathlib import Path

root = Path(__file__).resolve().parents[2]
for number, folder in [(244, 'SCRUM-244-controlador-correo'), (245, 'SCRUM-245-mensaje-cola')]:
    docs = root / 'Docs/Email/Despacho/Core' / folder
    path = docs / 'diagram-contract.json'
    contract = json.loads(path.read_text(encoding='utf-8-sig'))
    actual = json.loads((root / f'.tmp/scrum{number}-compiled-symbols.json').read_text(encoding='utf-8-sig'))
    original = {s['id']: s for s in contract['symbols']}
    replacement = {}
    inventory = (docs / '07-Inventario-Tecnico.md').read_text(encoding='utf-8-sig')
    for old in contract['symbols']:
        if old['id'] not in {s['id'] for s in actual}:
            matches = [s for s in actual if (s['type'], s['kind'], s['name']) == (old['type'], old['kind'], old['name'])]
            if len(matches) > 1:
                matches = [s for s in matches if s['signature'].replace(' = default', '') == old['signature'].replace(' = default', '')]
            if len(matches) != 1:
                raise RuntimeError(f"Cannot map signature {old['id']}")
            new = matches[0]
            replacement[old['id']] = new['id']
            inventory = inventory.replace(old['signature'].replace('|', '&#124;'), new['signature'].replace('|', '&#124;'))
    additions = [s for s in actual if s['signature'].replace('|', '&#124;') not in inventory]
    marker = '\n## Ampliación de firmas por SCRUM-246\n'
    if additions:
        inventory += marker + '\nEl comportamiento nuevo se documenta en [SCRUM-246](../SCRUM-246-worker-procesamiento-asincrono/01-Adjuntos.md). Este bloque mantiene la correspondencia de los componentes compartidos; no reescribe las evidencias históricas.\n\n'
        inventory += '| Repositorio | Archivo | Propietario | Firma |\n|---|---|---|---|\n'
        inventory += '\n'.join('| ' + ' | '.join(str(s[k]).replace('|', '&#124;') for k in ['repo', 'file', 'type', 'signature']) + ' |' for s in additions) + '\n'
    def update(value):
        if isinstance(value, str): return replacement.get(value, value)
        if isinstance(value, list): return [update(x) for x in value]
        if isinstance(value, dict): return {k: update(v) for k, v in value.items()}
        return value
    contract = update(contract)
    contract['symbols'] = actual
    path.write_text(json.dumps(contract, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
    (docs / '07-Inventario-Tecnico.md').write_text(inventory, encoding='utf-8')
    print(f'SCRUM-{number}: signatures refreshed, {len(additions)} additive symbols; validation still required')
