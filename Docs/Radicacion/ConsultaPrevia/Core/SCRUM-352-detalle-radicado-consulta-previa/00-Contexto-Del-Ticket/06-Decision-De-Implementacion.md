# Decision De Implementacion

Se implementa en las rutas canonicas existentes del modulo Consulta Previa.

Decision: mantener un controller unico `ConsultaPreviaRadicadoController` porque el componente ya agrupa estructura y query, y el nuevo endpoint pertenece al mismo recurso HTTP.

Decision: `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Query/ConsultaPreviaRadicadoRepository.cs` conserva interfaz e implementacion juntas porque ese es el patron real mergeado por SCRUM-351.

Decision: `idTarea` no se proyecta desde `rad_gestion` porque no se confirmo columna estable en la tabla. El campo queda modelado como opcional interno y no afecta el contrato publico.

