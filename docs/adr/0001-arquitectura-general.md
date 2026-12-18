# ADR 0001 — Arquitectura en capas para un RPG por turnos sin motor gráfico

- **Estado:** Aceptada
- **Fecha:** 2026-12-17
- **Etapa:** 1 — Fundamentos (iteración 1.1)

## Contexto

Estamos construyendo un RPG por turnos inspirado en los JRPG clásicos de 8 y 16 bits. El objetivo del proyecto es doble: tener un videojuego funcional y aprender a diseñarlo y programarlo con buenas prácticas.

Restricciones y necesidades:

- Empezamos **sin motor gráfico**, con .NET y C#.
- Las reglas del juego deben poder probarse con tests rápidos, sin abrir una ventana ni simular una interfaz.
- Más adelante queremos una interfaz 2D con **Godot y C#** reutilizando las mismas reglas, sin reescribirlas.
- El proyecto crecerá durante meses; conviene que las fronteras entre responsabilidades no dependan solo de la disciplina.

## Decisión

Organizamos el código en una solución con proyectos separados por capas. Las dependencias **siempre apuntan hacia dentro**:

```
Presentation.Console ──┐
                       ├──► Application ──► Domain
Presentation.Godot ────┘         ▲
                                 │ (implementa puertos)
                            Infrastructure
```

| Proyecto | Responsabilidad | Referencias |
|---|---|---|
| `RpgGame.Domain` | Entidades, objetos de valor, reglas e invariantes del juego. | Ninguna. Sin paquetes NuGet. |
| `RpgGame.Application` | Casos de uso y orquestación: combate, turnos, progresión, exploración, etc. Define los puertos (interfaces) que necesita del exterior. | `Domain`. Sin paquetes NuGet. |
| `RpgGame.Infrastructure` | Adaptadores de entrada/salida: contenido JSON, guardado y carga de partidas, generador de aleatoriedad real. | `Application`, `Domain`. |
| `RpgGame.Presentation.Console` | Interfaz de terminal: entrada, salida y *composition root*. | `Application`, `Infrastructure`, `Domain`. |
| `RpgGame.Presentation.Godot` | Interfaz gráfica 2D (se crea en la Etapa 7) con su propio *composition root*. | `Application`, `Infrastructure`, `Domain`. |

Decisiones complementarias:

- **Cada presentación tiene su propio composition root** (en consola, `Program.cs`), donde se construyen las implementaciones concretas y se inyectan por constructor. No hay contenedor de inyección de dependencias ni librerías de terceros en el núcleo.
- **Domain no contiene** `Console.WriteLine`, `Console.ReadLine`, `using Godot`, acceso a archivos, `DateTime.Now` ni `Random` directo.
- **La comunicación entre Application y Presentation** se detalla en el [ADR 0002](0002-comunicacion-aplicacion-presentacion.md).
- Cuando el volumen de datos lo justifique, el contenido del juego (trabajos, enemigos, objetos, habilidades) se describirá en JSON y será interpretado por reglas de Domain.
- La aleatoriedad se usará a través de una interfaz inyectada, para que los tests sean deterministas.

## Alternativas consideradas

### Un único proyecto con carpetas

Es más rápido de crear y tiene menos fricción al principio. Sin embargo, el compilador no impide que Domain use `Console` ni que llame a Infrastructure; la separación queda a merced de la disciplina. Descartada porque la frontera entre capas es precisamente lo que queremos aprender y proteger.

### Arquitectura centrada en el motor o ECS

Adecuada para juegos de acción con muchas entidades y simulación en tiempo real. Para un RPG por turnos, donde el estado es pequeño y lo importante son las reglas, añade complejidad y acopla la lógica al motor. Descartada.

### La aplicación llama a interfaces de la interfaz gráfica

Opción estudiada para conectar lógica y presentación; se descarta en el ADR 0002 por las dificultades que crea con animaciones y tests.

## Consecuencias

**Positivas**

- El compilador hace cumplir la regla de dependencia: Domain no puede acoplarse a Console, Godot ni Infrastructure.
- Las reglas y los casos de uso se prueban con tests rápidos y sin interfaz.
- Godot podrá añadirse como una capa de presentación que consume Application.
- Cambiar de formato de guardado o de origen de datos queda encapsulado en Infrastructure.

**Costes y riesgos**

- Hay más proyectos y referencias que gestionar que en un único `.csproj`.
- Obliga a pensar dónde va cada tipo y a no filtrar tipos de una capa a otra.
- El cableado del composition root se duplicará (en pequeño) entre consola y Godot; si crece demasiado, se valorará extraerlo.
- En persistencia habrá que mapear entre datos serializados (DTO) y entidades, en lugar de serializar el dominio directamente.

## Referencias

- [ADR 0002 — Comunicación entre Application y Presentation](0002-comunicacion-aplicacion-presentacion.md)
