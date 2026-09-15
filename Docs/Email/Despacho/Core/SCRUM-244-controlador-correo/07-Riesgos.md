# Riesgos y compatibilidad

El Controller depende de la implementacion de `IServiceDespachoCorreo` y de la infraestructura de cola de EMAIL-05. No se habilita ningun publicador nuevo. Los errores de cola se conservan como resultado del servicio y se traducen a 503 cuando el codigo lo indica.
