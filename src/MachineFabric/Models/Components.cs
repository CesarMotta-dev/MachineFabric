using System;
using System.Text;

// Autor: Cesar Bedoya
// Este archivo define los modelos de dominio (componentes) utilizados por la aplicación.
// Comentarios: las clases representan piezas físicas con propiedades relevantes para
// la compatibilidad (socket, tipo de RAM, consumo eléctrico, etc.).
namespace MachineFabric.Models
{
    // Representa una CPU con su socket y consumo en Watts.
    public class CPU
    {
        // Nombre comercial del procesador (para mostrar en UI/ficha técnica)
        public string Nombre { get; set; }

        // Socket físico (por ejemplo "AM5", "LGA1700"). Usado para validar compatibilidad
        public string Socket { get; set; }

        // Consumo típico en Watts, usado para cálculo de requerimiento energético
        public int ConsumoWatts { get; set; }

        public override string ToString() => $"{Nombre} (Socket {Socket}, {ConsumoWatts}W)";
    }

    // Representa una placa madre con socket y tipo de memoria soportado (DDR4/DDR5)
    public class Motherboard
    {
        public string Nombre { get; set; }
        public string Socket { get; set; }

        // Tipo de memoria que soporta la placa: "DDR4" o "DDR5".
        public string TipoRAM { get; set; }

        public override string ToString() => $"{Nombre} (Socket {Socket}, {TipoRAM})";
    }

    // Representa un módulo de memoria RAM
    public class RAM
    {
        public string Nombre { get; set; }

        // Tipo de RAM físico: "DDR4" o "DDR5". Importante para validar compatibilidad con la placa.
        public string Tipo { get; set; }

        public override string ToString() => $"{Nombre} ({Tipo})";
    }

    // Representa una tarjeta gráfica con su consumo recomendado
    public class GPU
    {
        public string Nombre { get; set; }
        public int ConsumoRecomendadoWatts { get; set; }

        public override string ToString() => $"{Nombre} ({ConsumoRecomendadoWatts}W)";
    }

    // Representa la fuente de poder con su capacidad total en Watts
    public class PSU
    {
        public string Nombre { get; set; }
        public int CapacidadWatts { get; set; }

        public override string ToString() => $"{Nombre} ({CapacidadWatts}W)";
    }

    // Almacenamiento (informativo)
    public class Storage
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        public override string ToString() => $"{Nombre} - {Descripcion}";
    }

    // Chasis (informativo)
    public class Chassis
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        public override string ToString() => $"{Nombre} - {Descripcion}";
    }

    // Producto final: una Computadora ensamblada a partir de los componentes.
    // Contiene un método utilitario para generar la ficha técnica legible.
    public class Computadora
    {
        public CPU CPU { get; set; }
        public Motherboard Motherboard { get; set; }
        public RAM RAM { get; set; }
        public GPU GPU { get; set; }
        public PSU PSU { get; set; }
        public Storage Storage { get; set; }
        public Chassis Chassis { get; set; }

        // ObtenerFichaTecnica: compone una descripción completa del ensamblado.
        // Se usa para presentar la información final en la UI.
        public string ObtenerFichaTecnica()
        {
            var sb = new StringBuilder();
            sb.AppendLine("--- Ficha Técnica de la Computadora ---");
            sb.AppendLine($"CPU: {CPU}");
            sb.AppendLine($"Placa Madre: {Motherboard}");
            sb.AppendLine($"Memoria RAM: {RAM}");
            sb.AppendLine($"GPU: {GPU}");
            sb.AppendLine($"Fuente de Poder: {PSU}");
            sb.AppendLine($"Almacenamiento: {Storage}");
            sb.AppendLine($"Chasis: {Chassis}");
            sb.AppendLine($"Consumo estimado (CPU+GPU+margen100W): {CPU.ConsumoWatts + GPU.ConsumoRecomendadoWatts + 100}W");
            return sb.ToString();
        }
    }

    // Resultado de la validación de compatibilidad que devuelve un booleano y mensajes
    public class ResultadoValidacion
    {
        // Indica si la selección es compatible según las reglas de negocio
        public bool EsCompatible { get; set; }

        // Mensajes detallados de validación (errores o confirmaciones)
        public System.Collections.Generic.List<string> Mensajes { get; } = new System.Collections.Generic.List<string>();
    }
}
