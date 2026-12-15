# 🍣 Sushi Lab

Videojuego 2D de simulación y gestión de
tiempo, ambientado en un universo de gatos.

El jugador administra un restaurante de sushi,
atiende pedidos, gestiona recursos y desbloquea
mejoras y minijuegos.

## Tecnologías
- Unity 6.3 LTS (6000.3.21f1)
- Universal 2D (URP)
- C#
- TextMeshPro
- Unity Input System
- Git y Git LFS

## Plataformas
- Windows
- Android
- Orientación horizontal

## Arquitectura
`Assets/_SushiLab/` separa sistemas centrales (`Core`) de funcionalidades
(`Features`): restaurante, menú, arcade y minijuegos. Las recetas e
ingredientes se definen como `ScriptableObject`; los pedidos pasan entre
escenas mediante `CustomerOrderSession`.

La economía se gestiona con `EconomyManager`, que conserva el saldo entre
escenas y puede sincronizarlo con PlayFab mediante `IBalanceBackend`.
`InventoryManager` conserva el stock porcentual por ingrediente entre
sesiones; la tienda usa el saldo para rellenar cada ingrediente hasta 100%.

## Flujo actual del restaurante
1. `SC_Bootstrap` inicia sesión con PlayFab y abre `SC_MainMenu`.
2. El botón de jugar abre `SC_Customers_Test`, que genera el pedido.
3. El pedido se guarda en `CustomerOrderSession` y abre
   `SC_CustomerPreparation_Test`.
4. `PrepStation` reconoce las recetas y las porciones se agregan a
   `WaitingTray`; `TestOrderValidator` verifica el pedido.
5. Al entregarlo correctamente se acredita el `basePrice` de cada porción.
   Cada ingrediente agregado a la mesa cuesta 2 Sushi Dolares. El saldo se
   refleja en la UI de clientes y cocina; si vence la paciencia, se descarta
   la preparación y aparece otro cliente sin acreditar recompensa.
6. Cada uso consume 5% del ingrediente; la alerta aparece cuando uno de los
   ingredientes de las recetas disponibles llega a 80% o menos.

## Minijuegos
1. Memory
2. Sushi Flappy
3. Sushi Tower
4. Tic Tac Toe

## Colaboración
Ramas por funcionalidad y Pull Requests.
Responsable de integración rotativo.

## Cómo abrir el proyecto
1. Clonar el repositorio.
2. Abrir la carpeta raíz desde Unity Hub.
3. Utilizar Unity 6000.3.21f1.
4. Esperar la importación de recursos.

## Estado
El flujo de prueba del restaurante y cuatro minijuegos están implementados.
Las escenas `SC_Customers_Test` y `SC_CustomerPreparation_Test` conforman el
ciclo de pedido y preparación; la escena principal de restaurante sigue siendo
una ruta aparte.
