# Estados

```mermaid
stateDiagram-v2
    [*] --> received
    received --> ready: docproc ready
    received --> pending_ocr: pending_dependency / pending_ocr
    received --> low_quality: warning / low_quality
    received --> unsupported: unsupported
    received --> failed: failed / cancelled
    received --> skipped_duplicate: skipped_duplicate

    ready --> fragments_persisted: quality accepted
    ready --> low_quality: quality rejected
    pending_ocr --> no_fragments
    low_quality --> no_fragments
    unsupported --> no_fragments
    failed --> no_fragments
    skipped_duplicate --> no_new_fragments

    fragments_persisted --> [*]
    no_fragments --> [*]
    no_new_fragments --> [*]
```
