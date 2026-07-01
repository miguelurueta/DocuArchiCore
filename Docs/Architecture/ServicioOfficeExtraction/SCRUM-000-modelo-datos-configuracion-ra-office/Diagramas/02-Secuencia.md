# Secuencia

```text
Caller -> OfficeConfigurationResolver: CreatePreparedJobAsync
OfficeConfigurationResolver -> OfficeConfigurationRepository: GetActiveProfileAsync
OfficeConfigurationResolver -> OfficeConfigurationRepository: GetActiveEngineAsync
OfficeConfigurationResolver -> OfficeJobRepository: CreatePreparedJobAsync
OfficeJobRepository -> ra_office_job: INSERT status=prepared
OfficeConfigurationResolver -> Caller: OfficeJobId
```
