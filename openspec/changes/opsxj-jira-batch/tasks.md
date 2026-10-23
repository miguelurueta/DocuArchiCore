## 1. Entry and planning
- [x] 1.1 Integrate isolated CLI entry and shared credential loading without changing existing commands (D1).
- [x] 1.2 Implement file/folder/group discovery, explicit metadata, review and local validation (D2/D8).
- [x] 1.3 Implement read-only remote destination/duplicate/graph preflight and immutable plan generation (D3/D7).
## 2. Publication and recovery
- [x] 2.1 Implement atomic local journal, mapping and exclusive lock (D3/D4).
- [x] 2.2 Implement sprint/issue/link publication with intent-before-write, reconciliation and readback (D5/D7).
- [x] 2.3 Implement managed updates, preservation of outside content and conflict detection (D6).
- [x] 2.4 Implement read-only verify and resume of partially confirmed plans (D3/D5).
## 3. Verification and handoff
- [x] 3.1 Test discovery, metadata, review, size limits, grouping and cycle rejection.
- [x] 3.2 Test ambiguous writes, interruption, duplicate races, locking, updates, unchanged sources and verify drift.
- [x] 3.3 Test CLI wiring and existing opsxj compatibility locally; validate OpenSpec and tooling governance.
- [x] 3.4 Document commands, schema/metadata, operational limits, test evidence and API error applicability.

## 4. Explicit adoption of existing published content
- [x] 4.1 Recognize an exact source paragraph, published hash and contiguous prompt code blocks with --adopt-existing on explicit update KEY file; preserve all outside nodes.
- [x] 4.2 Test ambiguous/mismatched content, size, conflicts, recovery and subsequent normal updates.
- [x] 4.3 Generate a read-only adoption plan for SCRUM-456 and record evidence and limits.
