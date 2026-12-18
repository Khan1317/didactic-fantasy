# AGENTS.md

Proyecto didáctico: RPG por turnos en C#/.NET sin motor gráfico (Godot 4 .NET llegará en la Etapa 7). El usuario está aprendiendo arquitectura y desarrollo de videojuegos. Fuentes de verdad: `README.md` (estado, comandos, hoja de ruta) y `docs/adr/` (decisiones y alternativas); léelos antes de cambiar la arquitectura.

## Cómo trabajar con el usuario

- Responde y documenta en español. Identificadores de código (clases, métodos, variables, carpetas) en inglés; comentarios/XML docs y textos del jugador en español.
- Trabaja por iteraciones pequeñas: explica problema, conceptos, diseño y decisiones antes de tocar código; después implementa, explica lo hecho, añade tests, ejecuta y propón ejercicios.
- No adelantes trabajo de iteraciones o etapas no pedidas ni cambies mucho código sin explicarlo antes. No avances de etapa sin explicar lo construido y esperar aprobación.
- No hagas `git commit` ni `git push`: al terminar una iteración deja los cambios en el árbol de trabajo y sugiere al usuario un mensaje de commit para que lo ejecute él.
- No copies personajes, historia, música, gráficos ni recursos de Final Fantasy; solo conceptos generales de JRPG.

## Arquitectura (no romper)

Referencias actuales entre proyectos:

- `RpgGame.Domain` → ninguna (sin `ProjectReference` ni `PackageReference`; no añadir).
- `RpgGame.Application` → Domain; sin paquetes NuGet.
- `RpgGame.Infrastructure` → Application, Domain.
- `RpgGame.Presentation.Console` → las tres; su composition root es `Program.cs`.
- `RpgGame.Domain.Tests` → solo Domain. Cada proyecto de tests referencia solo la capa que prueba.

Reglas:

- Las dependencias apuntan hacia dentro. Application define puertos (interfaces); Infrastructure los implementa. Nunca `using Godot` ni tipos de Presentation en capas internas.
- ADR 0002: Application no llama a la presentación. La presentación pilota: lee snapshots de solo lectura, ejecuta casos de uso y representa los resultados/eventos devueltos a su ritmo. Los casos de uso son síncronos y deterministas: sin `async`, timers reales, callbacks a UI ni `Random` directo (el azar entra por interfaz inyectada).
- La presentación nunca modifica entidades del dominio directamente; todo cambio pasa por un caso de uso.
- Sin estado estático mutable ni singletons. Inyección manual por constructor desde el composition root; no añadir contenedor DI, MediatR, AutoMapper, buses de eventos ni paquetes sin justificarlo.
- El compilador bloquea referencias entre proyectos, pero no `System.Console` ni `System.IO` dentro de Domain/Application: evítalos por disciplina.
- Godot se añade en la Etapa 7; si su integración no acepta `net10.0`, se reasignará el TFM de las bibliotecas, así que evita APIs exclusivas de .NET 10 sin necesidad.
- `src/RpgGame.Presentation.Godot/` no existe aún. No crees carpetas ni clases de relleno (`Class1.cs`): aparecen cuando la iteración las necesita.

## Comandos y configuración

- Compilar: `dotnet build`. `TreatWarningsAsErrors=true` en `Directory.Build.props`: los avisos del compilador rompen el build.
- Tests: `dotnet test` · uno solo: `dotnet test --filter "FullyQualifiedName~NombreDeLaClase"`.
- Consola: `dotnet run --project src/RpgGame.Presentation.Console`.
- Añadir un proyecto a la solución: `dotnet sln RpgGame.sln add <ruta.csproj>`. Mantén el `.sln` clásico; el SDK 10 genera `.slnx` por defecto y se descartó por compatibilidad.
- `Nullable`, `ImplicitUsings` y `TreatWarningsAsErrors` viven solo en `Directory.Build.props`; cada `.csproj` lleva `TargetFramework` (`net10.0`) y sus referencias.

## Estado y convenciones

- Estado actual: Etapa 1 (Fundamentos), iteración 1.3 completada. Domain tiene `StatBlock` y `Health` en `src/RpgGame.Domain/Common/` (records inmutables; `Health.TakeDamage` y `Health.Heal` devuelven instancias nuevas y limitan el resultado a `0..Max`) y `DamageCalculator` en `src/RpgGame.Domain/Combat/` (daño físico y mágico con mínimo 1). Tests en `tests/RpgGame.Domain.Tests/Common/` y `.../Combat/`. `Program.cs` todavía solo imprime un mensaje; la primera demo jugable llega en la 1.5 y aún no existen personajes, enemigos ni combate.
- Tests con xUnit en `tests/RpgGame.<Capa>.Tests`, en espejo de la carpeta que prueban. Un tipo por archivo; namespace = carpeta.
- Al cerrar una iteración: actualiza `README.md` (Estado actual y hoja de ruta), añade un ADR numerado en `docs/adr/` si hubo decisión arquitectónica, y ejecuta `dotnet build` y `dotnet test`.
