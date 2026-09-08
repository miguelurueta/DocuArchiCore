# Clases

```mermaid
classDiagram
    class OpsxjCli {
      +Invoke-OrchestrateStatus()
      +Invoke-OrchestratePublish()
      +Invoke-OrchestrateArchive()
    }
    class OpenSpecChangeLocation {
      +string changeRoot
      +string lifecycle
      +string archivePath
    }
    class TimingContext {
      +datetime startedUtc
      +map phases
    }
    OpsxjCli --> OpenSpecChangeLocation
    OpsxjCli --> TimingContext
```
