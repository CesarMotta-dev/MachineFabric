using MachineFabric.Models;

// Autor: Cesar Bedoya
// Implementaciones concretas del patrón Builder. Incluye un BaseBuilder con
// la lógica común y varios builders preconfigurados (presets) para uso directo
// desde la UI. También se expone un CustomBuilder para ensamblajes ad-hoc.
namespace MachineFabric.Builders
{
    // BaseBuilder implementa IPCBuilder y mantiene el objeto Computadora en construcción.
    public abstract class BaseBuilder : IPCBuilder
    {
        // Producto que vamos construyendo paso a paso
        protected Computadora computadora = new Computadora();

        // Cada método asigna la parte correspondiente y devuelve 'this' para encadenar
        public virtual IPCBuilder WithCPU(CPU cpu)
        {
            computadora.CPU = cpu;
            return this;
        }

        public virtual IPCBuilder WithMotherboard(Motherboard motherboard)
        {
            computadora.Motherboard = motherboard;
            return this;
        }

        public virtual IPCBuilder WithRAM(RAM ram)
        {
            computadora.RAM = ram;
            return this;
        }

        public virtual IPCBuilder WithGPU(GPU gpu)
        {
            computadora.GPU = gpu;
            return this;
        }

        public virtual IPCBuilder WithPSU(PSU psu)
        {
            computadora.PSU = psu;
            return this;
        }

        public virtual IPCBuilder WithStorage(Storage storage)
        {
            computadora.Storage = storage;
            return this;
        }

        public virtual IPCBuilder WithChassis(Chassis chassis)
        {
            computadora.Chassis = chassis;
            return this;
        }

        // Devuelve la instancia final del producto
        public virtual Computadora GetComputadora()
        {
            return computadora;
        }
    }

    // Builder preconfigurado: Gamer Extremo
    // Define componentes coherentes (alta gama) en el constructor.
    public class GamerExtremoBuilder : BaseBuilder
    {
        public GamerExtremoBuilder()
        {
            // Configuración del preset: valores reales y consistentes
            WithCPU(new CPU { Nombre = "AMD Ryzen 9 7950X", Socket = "AM5", ConsumoWatts = 170 });
            WithMotherboard(new Motherboard { Nombre = "ASUS ROG X670E", Socket = "AM5", TipoRAM = "DDR5" });
            WithRAM(new RAM { Nombre = "Corsair Vengeance 32GB", Tipo = "DDR5" });
            WithGPU(new GPU { Nombre = "NVIDIA RTX 4090", ConsumoRecomendadoWatts = 450 });
            WithPSU(new PSU { Nombre = "Corsair RM1000x", CapacidadWatts = 1000 });
            WithStorage(new Storage { Nombre = "Samsung 980 Pro 2TB", Descripcion = "NVMe M.2" });
            WithChassis(new Chassis { Nombre = "Lian Li O11", Descripcion = "Full Tower" });
        }
    }

    // Builder preconfigurado: Gamer Económico (gama entrada)
    public class GamerEconomicoBuilder : BaseBuilder
    {
        public GamerEconomicoBuilder()
        {
            WithCPU(new CPU { Nombre = "AMD Ryzen 5 5600", Socket = "AM4", ConsumoWatts = 65 });
            WithMotherboard(new Motherboard { Nombre = "MSI B550M", Socket = "AM4", TipoRAM = "DDR4" });
            WithRAM(new RAM { Nombre = "Kingston Fury 16GB", Tipo = "DDR4" });
            WithGPU(new GPU { Nombre = "NVIDIA RTX 3050", ConsumoRecomendadoWatts = 130 });
            WithPSU(new PSU { Nombre = "EVGA 600 BR", CapacidadWatts = 600 });
            WithStorage(new Storage { Nombre = "Crucial P2 1TB", Descripcion = "NVMe" });
            WithChassis(new Chassis { Nombre = "NZXT H510", Descripcion = "Mid Tower" });
        }
    }

    // Builder preconfigurado: Streamer (media-alta)
    public class StreamerBuilder : BaseBuilder
    {
        public StreamerBuilder()
        {
            WithCPU(new CPU { Nombre = "Intel Core i7-13700K", Socket = "LGA1700", ConsumoWatts = 125 });
            WithMotherboard(new Motherboard { Nombre = "Gigabyte Z790 AORUS", Socket = "LGA1700", TipoRAM = "DDR5" });
            WithRAM(new RAM { Nombre = "G.Skill Trident Z 32GB", Tipo = "DDR5" });
            WithGPU(new GPU { Nombre = "NVIDIA RTX 4070 Ti", ConsumoRecomendadoWatts = 285 });
            WithPSU(new PSU { Nombre = "Seasonic Focus 850W", CapacidadWatts = 850 });
            WithStorage(new Storage { Nombre = "Samsung 970 EVO Plus 1TB", Descripcion = "NVMe" });
            WithChassis(new Chassis { Nombre = "Fractal Define 7", Descripcion = "Mid Tower" });
        }
    }

    // Builder dinámico para ensamblajes personalizados (inicialmente vacío)
    public class CustomBuilder : BaseBuilder
    {
        public CustomBuilder() : base()
        {
            // No inicializamos nada: el usuario configurará los componentes en la UI
        }
    }
}
