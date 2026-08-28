using MachineFabric.Builders;
using MachineFabric.Models;

// Autor: Cesar Bedoya
// El Director encapsula la lógica de orquestación del proceso de construcción.
// Su responsabilidad es invocar los pasos sobre un IPCBuilder en el orden
// definido por la estrategia de ensamblaje. En este ejemplo el orden es
// principalmente ilustrativo porque los builders ya inicializan los
// componentes en sus constructores.
namespace MachineFabric.Director
{
    public class DirectorEnsamblaje
    {
        // Ensamblar: recibe un IPCBuilder y retorna la Computadora completa.
        // El método simplemente re-aplica las partes existentes en el builder
        // para garantizar que el flujo de construcción sea explícito.
        public Computadora Ensamblar(IPCBuilder builder)
        {
            return builder
                .WithMotherboard(builder.GetComputadora().Motherboard)
                .WithCPU(builder.GetComputadora().CPU)
                .WithRAM(builder.GetComputadora().RAM)
                .WithGPU(builder.GetComputadora().GPU)
                .WithPSU(builder.GetComputadora().PSU)
                .WithStorage(builder.GetComputadora().Storage)
                .WithChassis(builder.GetComputadora().Chassis)
                .GetComputadora();
        }
    }
}
