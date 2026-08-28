
## 1. Declaración del Problema
La instanciación de objetos complejos que representan configuraciones de hardware físico requiere la gestión de múltiples dependencias y restricciones de compatibilidad. El acoplamiento directo entre la lógica de presentación (UI) y la validación de dominio genera código rígido y propenso a errores (anti-patrón God Object). Se requiere una arquitectura que desacople la creación de estos agregados complejos, garantice el cumplimiento de invariantes de dominio (compatibilidad técnica) antes de la instanciación final, y soporte la extensión de nuevas configuraciones sin violar el principio de abierto/cerrado (Open/Closed Principle - OCP).

## 2. Requisitos del Sistema
### 2.1. Requisitos Funcionales
* **RF1:** El sistema debe exponer un mecanismo para la inyección atómica de entidades de hardware (`CPU`, `Motherboard`, `RAM`, `GPU`, `PSU`, `Storage`, `Chassis`).
* **RF2:** El motor de reglas de negocio debe evaluar de manera síncrona que la propiedad `Socket` de la entidad `CPU` posea una correspondencia exacta (evaluación de strings, case-insensitive) con la propiedad `Socket` de la entidad `Motherboard`.
* **RF3:** El sistema debe aplicar una restricción de integridad validando que el atributo `Tipo` de la entidad `RAM` coincida con el atributo `TipoRAM` de la entidad `Motherboard`.
* **RF4:** El sistema implementará una heurística determinista de viabilidad energética definida como: `Consumo Estimado = CPU.ConsumoWatts + GPU.ConsumoRecomendadoWatts + 100W (Margen de Seguridad)`. La instanciación debe bloquearse si el `Consumo Estimado` supera el valor de `PSU.CapacidadWatts`.
* **RF5:** El módulo debe proveer factorías de configuración (presets) que automaticen el *pipeline* de construcción con una única invocación por parte del cliente.

## 3. Patrones Seleccionados y Arquitectura Propuesta
Se implementará el patrón creacional **Builder (GoF)** junto con el patrón **Director** para segregar la lógica de ensamblaje de la representación estructural del objeto `Computadora`.

* **`IPCBuilder` (Contract):** Interfaz que define la semántica de una API fluida (*Fluent Interface*) para la mutación controlada del estado de construcción.
* **`BaseBuilder` (Clase Abstracta):** Proporciona la implementación de la infraestructura base, gestionando el estado transaccional del grafo de objetos durante el ensamblaje.
* **Builders Concretos (`GamerExtremoBuilder`, `CustomBuilder`, etc.):** Clases derivadas que encapsulan la configuración estática de los componentes o permiten la inyección dinámica mediante la UI.
* **`DirectorEnsamblaje` (Orchestrator):** Componente encargado de abstraer el algoritmo secuencial de construcción de la capa de presentación.
* **`ValidadorCompatibilidad` (Domain Service):** Servicio estático sin estado (*stateless*) responsable de evaluar las reglas de negocio (RF2, RF3, RF4) devolviendo un Data Transfer Object (DTO) de tipo `ResultadoValidacion` que encapsula el estado lógico de la operación y el registro de advertencias/errores.

## 4. Criterios de Aceptación
* **CA1:** *Dado* un estado de selección de componentes que violan las invariantes de dominio (ej. disparidad de sockets), *Cuando* el servicio de validación sea invocado, *Entonces* se debe retornar un estado `EsCompatible = false`, renderizar las trazas de error específicas en la vista, y deshabilitar los triggers de construcción.
* **CA2:** *Dado* el requerimiento de instanciar un preset de fábrica, *Cuando* se invoque al Builder concreto correspondiente y se pase al Director, *Entonces* el sistema debe devolver una entidad `Computadora` íntegra sin requerir validaciones incrementales por parte del usuario.
* **CA3:** *Dado* un *pipeline* de ensamblaje validado exitosamente, *Cuando* se solicite la finalización del objeto, *Entonces* el sistema debe emitir un *dump* estructurado (Ficha Técnica) con la serialización en texto plano de las entidades inyectadas y el cálculo matemático del consumo energético total.
