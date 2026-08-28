# Machine Fabric - Ensamblador de PCs

Aplicación de escritorio desarrollada en C# utilizando Windows Forms y .NET 8.0 que implementa el patrón de diseño Builder para la configuración y validación de computadoras de escritorio.

## Descripción del Problema
Al construir una computadora de escritorio, es necesario seleccionar componentes compatibles entre sí 
(procesador, placa madre, memoria RAM, fuente de poder, etc.) y seguir un proceso de ensamblaje estructurado.
El código resuelve este problema desacoplando la lógica de construcción compleja de la representación final del 
producto, permitiendo crear tanto configuraciones predefinidas (presets) como ensamblajes personalizados paso a 
paso mediante una interfaz fluida (Fluent Interface).

## Patrón Utilizado: Builder
El proyecto implementa el patrón Builder de la siguiente manera:
* IPCBuilder (Interfaz): Define los pasos de construcción estándar (WithCPU, WithMotherboard, WithRAM, etc.) y el método final GetComputadora().
* BaseBuilder (Clase Abstracta): Implementa la interfaz y mantiene la instancia del objeto Computadora en proceso de construcción, devolviendo 'this' en cada método para permitir encadenamiento.
* Builders Concretos y Presets (GamerExtremoBuilder, GamerEconomicoBuilder, StreamerBuilder, CustomBuilder): Permiten instanciar configuraciones equilibradas de fábrica o construir configuraciones personalizadas desde la interfaz de usuario.
* DirectorEnsamblaje (Director): Orquesta el proceso de ensamblaje asegurando que los pasos se ejecuten de forma estructurada.

Adicionalmente, se integra un servicio estático (ValidadorCompatibilidad) que evalúa las reglas de negocio en tiempo real (coincidencia de sockets, tipo de memoria RAM y suficiencia de la fuente de poder) antes de permitir el ensamblaje final.

## Instrucciones para Ejecutar

1. Requisitos previos:
   * Tener instalado .NET 8.0 SDK o posterior.
   * Un entorno compatible con Windows Forms (Windows).

2. Abrir y compilar el proyecto:
   * Abre una terminal en la carpeta raíz del proyecto donde se encuentra el archivo MachineFabric.csproj.
   * Ejecuta el comando: dotnet build

3. Ejecutar la aplicación:
   * Ejecuta el proyecto con el comando: dotnet run
   * O bien, abre la solución utilizando Visual Studio y presiona F5.

4. Uso de la interfaz:
   * Modo Presets: Selecciona una configuración predefinida (ej. Gamer Extremo) en el menú desplegable superior y haz clic en "Ensamblar Preset" para ver su ficha técnica.
   * Modo Personalizado: Modifica los componentes en los selectores individuales. El cuadro de "Estado de Compatibilidad" validará en tiempo real las reglas de hardware y habilitará el botón "Ensamblar Personalizado" únicamente cuando la configuración sea viable.

Autor: Cesar Bedoya


Autor: Cesar Bedoya
