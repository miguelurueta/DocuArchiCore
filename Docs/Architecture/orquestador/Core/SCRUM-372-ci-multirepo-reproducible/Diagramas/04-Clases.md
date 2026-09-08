# Componentes

```mermaid
classDiagram
  class Manifest { schemaVersion; solution; coordinator; repositories }
  class Classifier { Get-IncomingChangeDecision() }
  class Resume { Invoke-OrchestratePublishResume() }
  class Archive { Invoke-PreparedArchiveResume() }
  Manifest --> Classifier
  Resume --> Archive
```
