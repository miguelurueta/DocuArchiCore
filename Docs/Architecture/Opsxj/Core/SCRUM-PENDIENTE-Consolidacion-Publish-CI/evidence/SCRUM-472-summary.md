# Consolidated publish / CI report

Issue: SCRUM-472; sessions: 19; CI collection: complete_for_discovered_runs.

| Metric | Value |
|---|---|
| Observed window | 5622.36 s |
| Publish active (union) | 253.21 s |
| CI outside publish (union) | 2443.99 s |
| Unclassified time | 2925.16 s |
| CI queue (union) | 147.00 s |
| CI execution (union) | 2460.00 s |

Observed failed attempts in window: 12; rerun attempts in window: 7; invocation errors: 4; collection errors: 0.

| Repository | Run | Attempt | Conclusion | In window | Failed job / step / category |
|---|---|---|---|---|---|
| MiApp.DTOs | 40251403888 | 1 | failure | true |  |
| MiApp.DTOs | 40251403888 | 2 | success | true |  |
| MiApp.Models | 40251409628 | 1 | failure | true |  |
| MiApp.Models | 40251409628 | 2 | success | true |  |
| DocuArchiCore | 40251417260 | 1 | failure | true |  |
| MiApp.Repository | 40252672640 | 1 | success | true |  |
| MiApp.Repository | 40252672640 | 2 | success | true |  |
| DocuArchiCore | 40252684377 | 1 | failure | true | 121347840476/12/validation, 121348708268/6/validation |
| DocuArchiCore | 40253092354 | 1 | failure | true |  |
| DocuArchiCore | 40253248815 | 1 | failure | true | 121349599113/12/validation, 121350460635/6/validation |
| MiApp.Services | 40253674519 | 1 | success | true |  |
| MiApp.Services | 40253674519 | 2 | success | true |  |
| DocuArchiCore | 40253682369 | 1 | failure | true | 121350883014/12/validation, 121351553125/6/validation |
| DocuArchiCore | 40254063671 | 1 | failure | true | 121352067149/12/validation, 121353021132/6/validation |
| DocuArchi.Api | 40256425387 | 1 | success | true |  |
| DocuArchi.Api | 40256425387 | 2 | success | true |  |
| DocuArchiCore | 40256437618 | 1 | failure | true | 121359265785/12/validation, 121359999962/6/validation |
| DocuArchiCore | 40256788560 | 1 | cancelled | true |  |
| DocuArchiCore | 40257683757 | 1 | failure | true |  |
| DocuArchiCore | 40257683757 | 2 | success | true |  |
| DocuArchiCore | 40257683757 | 3 | cancelled | true |  |
| DocuArchiCore | 40258272995 | 1 | success | true |  |
| DocuArchiCore | 40258659686 | 1 | cancelled | true |  |
| DocuArchiCore | 40258679872 | 1 | success | true |  |
| DocuArchiCore | 40258784097 | 1 | cancelled | true |  |
| DocuArchiCore | 40258805139 | 1 | success | true |  |
| DocuArchiCore | 40113477872 | 1 | failure | false |  |
| DocuArchiCore | 40257049876 | 1 | failure | true |  |
| DocuArchiCore | 40257653416 | 1 | failure | true |  |

- Window covers available publish sessions, not the entire ticket lifecycle.
- Queue and execution unions may overlap; do not sum.
- Unclassified time is not attributed to CI or human work.
- Failure and rerun counts include only attempts intersecting the observed window; missing history or timestamps is not evidence of zero failures.
- Recovery measures subsequent success of the same run; fixes in other runs remain uncorrelated.
- Step categories identify the failure location, not a proven root cause. Raw names, logs and annotations are not stored.
- Historical jobs or PR commits may be unavailable; collection completeness is limited to discovered runs.
