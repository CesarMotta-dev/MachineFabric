using MachineFabric.Models;

// Autor: Cesar Bedoya
// Interfaz IPCBuilder: define el contrato fluido para construir una Computadora.
// Cada método 'WithX' retorna la misma interfaz para permitir el encadenamiento
// (Fluent Interface). El método final GetComputadora devuelve el objeto construido.
namespace MachineFabric.Builders
{
    public interface IPCBuilder
    {
        // Asigna la CPU al producto en construcción
        IPCBuilder WithCPU(CPU cpu);

        // Asigna la placa madre
        IPCBuilder WithMotherboard(Motherboard motherboard);

        // Asigna la memoria RAM
        IPCBuilder WithRAM(RAM ram);

        // Asigna la tarjeta gráfica
        IPCBuilder WithGPU(GPU gpu);

        // Asigna la fuente de poder
        IPCBuilder WithPSU(PSU psu);

        // Asigna el almacenamiento
        IPCBuilder WithStorage(Storage storage);

        // Asigna el chasis
        IPCBuilder WithChassis(Chassis chassis);

        // Devuelve la Computadora ya ensamblada por el builder
        Computadora GetComputadora();
    }
}
