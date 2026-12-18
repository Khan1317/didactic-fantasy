# ADR 0002 — La presentación pilota: resultados y snapshots

- **Estado:** Aceptada
- **Fecha:** 2026-12-17
- **Etapa:** 1 — Fundamentos (iteración 1.1). Se concretará en la Etapa 2 (combate).

## Contexto

La lógica del juego debe ser la misma para la consola y para Godot. En Godot, mostrar el resultado de una acción suele implicar animaciones que tardan tiempo (un golpe, una barra de vida que baja, un mensaje que espera una tecla). Si la lógica del juego llama directamente a la interfaz, el flujo del juego queda atado al ritmo y a la tecnología de esa interfaz.

Además, queremos poder probar un combate completo en un test, sin ninguna interfaz real.

## Decisión

**Application no conoce ni llama a la presentación.** La presentación "pilota" el flujo:

1. Consulta un **snapshot** (una vista de solo lectura del estado actual) para dibujar la situación.
2. Obtiene la acción a ejecutar (del jugador o de la IA de un enemigo).
3. Llama a un método del caso de uso, por ejemplo `combatSession.Execute(command)`.
4. Recibe un **resultado** con los eventos ocurridos y el nuevo estado.
5. Representa ese resultado a su propio ritmo.

Reglas asociadas:

- Los casos de uso son **síncronos y deterministas**: no usan `async`/`await`, temporizadores reales ni callbacks hacia la interfaz. El azar entra por una interfaz inyectada.
- La presentación **no modifica entidades del dominio directamente** (nada de `hero.Health -= 10`); todo cambio pasa por un caso de uso.
- Para mostrar, la presentación lee snapshots o DTO, nunca entidades mutables del dominio.
- Los resultados serán objetos sencillos (por ejemplo, records con una lista de eventos: `DamageDealt`, `Healed`, `EnemyDefeated`, `TurnStarted`). No habrá un bus de eventos ni infraestructura de mensajería.

## Alternativas consideradas

### La aplicación llama a una interfaz `IGameUI`

La aplicación recibiría algo como `IGameUI.ShowMessage(...)` o `AskAction()`, y la implementación sería distinta en consola y en Godot.

- **Ventajas:** parece intuitiva al principio y para consola es directa.
- **Inconvenientes:** en Godot los mensajes implican animaciones y esperas; la lógica tendría que volverse asíncrona o llenarse de callbacks. Probar un combate obligaría a simular una interfaz falsa. El flujo del juego quedaría acoplado al ritmo de la presentación.

Descartada.

### Eventos de C# o bus de eventos

Application expondría eventos a los que la presentación se suscribiría.

- **Inconvenientes:** la presentación pierde el control fino del ritmo (por ejemplo, pausar entre dos eventos para animarlos en secuencia), aparecen suscripciones que hay que gestionar y se complica saber en qué orden ocurrieron las cosas. Para nuestro tamaño es infraestructura innecesaria.

Descartada.

## Consecuencias

**Positivas**

- El mismo caso de uso sirve para consola y para Godot sin cambios.
- Los tests llaman directamente a los casos de uso y comprueban resultados y snapshots; no necesitan interfaz.
- Godot puede animar los eventos con `await` en su lado sin que el núcleo se entere.
- El estado del juego vive en objetos de Application/Domain, no en nodos de Godot ni en variables globales.

**Costes y riesgos**

- Hay que diseñar bien los resultados (qué eventos, qué datos) y los snapshots; se hará con calma en la Etapa 2.
- Existe el riesgo de crear snapshots demasiado grandes o de duplicar lógica de cálculo en la presentación; lo vigilaremos.

## Referencias

- [ADR 0001 — Arquitectura en capas para un RPG por turnos sin motor gráfico](0001-arquitectura-general.md)
