# Estados

```mermaid
stateDiagram-v2
  [*] --> PdfNormal: output_pdf_mode=pdf
  PdfNormal --> ready
  [*] --> PdfaRequested: output_pdf_mode=pdfa
  PdfaRequested --> pdfa_ready: pdfa_pdf valido
  PdfaRequested --> failed: fail_job
  PdfaRequested --> ready_with_alert: deliver_pdf_with_alert
  PdfaRequested --> text_only: keep_text_only
```
