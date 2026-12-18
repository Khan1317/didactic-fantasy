# RpgGame

RPG por turnos para un grupo de cuatro personajes, inspirado en la filosofía de diseño de los JRPG clásicos de 8 y 16 bits. Se desarrolla en C# y .NET empezando por la lógica del juego, sin motor gráfico; más adelante se añadirá una interfaz 2D con Godot. No se utilizan personajes, historia, música, gráficos ni recursos protegidos de otros juegos: solo conceptos generales de diseño.

El proyecto tiene también un objetivo didáctico: aprender arquitectura de software, diseño orientado a objetos y desarrollo de videojuegos paso a paso.

## Estado actual

- **Etapa 1 — Fundamentos**, iteración **1.3** completada: esqueleto de la solución (1.1); objetos de valor `StatBlock` y `Health` (1.2); y reglas de daño y curación: `Health.TakeDamage`, `Health.Heal` y `DamageCalculator` para ataques físicos y mágicos, con pruebas de límites (1.3).
- La consola sigue mostrando solo un mensaje de arranque; la primera demo jugable (crear el grupo y atacar una vez) llegará en la iteración 1.5, cuando existan personajes y enemigos (1.4).

## Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/) (probado con 10.0.404). No se necesita nada más para las etapas 1 a 6.
- Godot 4.x con soporte para C# (.NET) se instalará únicamente en la Etapa 7.

## Estructura del repositorio

```
rpg-game/
├── RpgGame.sln                 # solución que agrupa todos los proyectos
├── Directory.Build.props       # ajustes comunes del compilador
├── src/
│   ├── RpgGame.Domain/         # reglas del juego (sin dependencias externas)
│   ├── RpgGame.Application/    # casos de uso y puertos
│   ├── RpgGame.Infrastructure/ # JSON, archivos, azar real (adaptadores)
│   └── RpgGame.Presentation.Console/  # interfaz de consola y composition root
├── tests/
│   └── RpgGame.Domain.Tests/   # pruebas unitarias de Domain (xUnit)
└── docs/
    └── adr/                    # registro de decisiones de arquitectura (ADR)
```

Las carpetas de contenido (`Characters/`, `Combat/`, etc.) se irán creando dentro de cada proyecto a medida que las iteraciones las necesiten. `src/RpgGame.Presentation.Godot/` se creará en la Etapa 7.

## Cómo compilar, probar y ejecutar

```bash
dotnet build                                                     # compila la solución
dotnet test                                                      # ejecuta las pruebas
dotnet run --project src/RpgGame.Presentation.Console            # arranca la consola
```

## Arquitectura en breve

El código se organiza en capas con una regla de oro: **las dependencias siempre apuntan hacia dentro**.

- **Domain** contiene las reglas puras del juego y no conoce a nadie más (ni consola, ni Godot, ni archivos).
- **Application** orquesta esas reglas en casos de uso y define los puertos (interfaces) que necesita del exterior.
- **Infrastructure** implementa esos puertos con tecnologías concretas (JSON, archivos, azar).
- **Presentation.\*** traduce la entrada del jugador a llamadas a Application y muestra los resultados; no contiene reglas de negocio.

Detalles y alternativas consideradas en el registro de decisiones:

- [ADR 0001 — Arquitectura en capas para un RPG por turnos sin motor gráfico](docs/adr/0001-arquitectura-general.md)
- [ADR 0002 — La presentación pilota: resultados y snapshots](docs/adr/0002-comunicacion-aplicacion-presentacion.md)

## Hoja de ruta

| Etapa | Foco | Estado |
|---|---|---|
| 1. Fundamentos | Solución, capas, atributos, salud, daño, curación, personajes, enemigos, tests | En curso (1.3 completada) |
| 2. Combate | Turnos, acciones, ataque físico, magia, habilidades, estados, IA, recompensas | Pendiente |
| 3. Progresión | Experiencia, niveles, atributos derivados, trabajos, habilidades | Pendiente |
| 4. Inventario y equipo | Objetos, armas, armaduras, accesorios, consumibles, tiendas | Pendiente |
| 5. Exploración | Mapas, movimiento, NPC, diálogos, cofres, misiones, encuentros | Pendiente |
| 6. Persistencia | Guardar y cargar partidas, serialización, contenido JSON | Pendiente |
| 7. Interfaz gráfica | Godot con C#, escenas, sprites, UI, animaciones | Pendiente |

## Convenciones

- **Identificadores en inglés** (clases, métodos, variables, carpetas) y **documentación, explicaciones y textos para el jugador en español**.
- Un tipo público por archivo; el namespace coincide con la carpeta.
- Los tests se organizan en espejo de la carpeta que prueban.
- Sin estado estático mutable ni singletons caseros.
- No se añaden dependencias externas sin justificar su utilidad. Domain y Application no usan paquetes NuGet.
- Cada cambio relevante actualiza README, ADR (si hubo una decisión arquitectónica) y se acompaña de sus tests.
