using MachineFabric.Models;

// Autor: Cesar Bedoya
// Servicio estático encargado de validar compatibilidad entre componentes.
// Implementa las reglas de negocio especificadas en la documentación:
// 1) Socket CPU == Socket Motherboard
// 2) Tipo RAM == Tipo soportado por la placa
// 3) Consumo estimado (CPU + GPU + margen 100W) <= Capacidad PSU
namespace MachineFabric.Services
{
    public static class ValidadorCompatibilidad
    {
        // Validar: recibe componentes seleccionados y devuelve ResultadoValidacion
        // con un booleano y mensajes descriptivos (errores y/o confirmaciones).
        public static ResultadoValidacion Validar(CPU cpu, Motherboard mb, RAM ram, GPU gpu, PSU psu)
        {
            var resultado = new ResultadoValidacion { EsCompatible = true };

            // Validación básica: todos los componentes críticos deben existir
            if (cpu == null || mb == null || ram == null || gpu == null || psu == null)
            {
                resultado.EsCompatible = false;
                resultado.Mensajes.Add("Faltan componentes por seleccionar.");
                return resultado;
            }

            // Regla 1: validar que los sockets coincidan exactamente (ignorar mayúsculas)
            if (!string.Equals(cpu.Socket?.Trim(), mb.Socket?.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                resultado.EsCompatible = false;
                resultado.Mensajes.Add($"¡Error! Socket incompatible: CPU {cpu.Socket} <> Placa {mb.Socket}.");
            }

            // Regla 2: tipo de RAM compatible con la placa
            if (!string.Equals(ram.Tipo?.Trim(), mb.TipoRAM?.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                resultado.EsCompatible = false;
                resultado.Mensajes.Add($"¡Error! Tipo de RAM incompatible: RAM {ram.Tipo} <> Placa {mb.TipoRAM}.");
            }

            // Regla 3: energía requerida <= capacidad de la PSU (se aplica un margen fijo de 100W)
            int consumoTotal = cpu.ConsumoWatts + gpu.ConsumoRecomendadoWatts + 100;
            if (consumoTotal > psu.CapacidadWatts)
            {
                resultado.EsCompatible = false;
                resultado.Mensajes.Add($"¡Error! Potencia insuficiente: consumo estimado {consumoTotal}W > PSU {psu.CapacidadWatts}W.");
            }

            // Si no se detectaron errores, añadir mensaje claro de éxito
            if (resultado.EsCompatible)
            {
                resultado.Mensajes.Add("Componentes compatibles. Puede ensamblar.");
            }

            return resultado;
        }
    }
}
