using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MachineFabric.Models;
using MachineFabric.Builders;
using MachineFabric.Director;
using MachineFabric.Services;
// Autor: Cesar Bedoya
// MainForm: formulario principal que expone dos modos de uso:
// 1) Presets predefinidos (usando Builders concretos + Director)
// 2) Ensamble personalizado con validación en tiempo real (usando ValidadorCompatibilidad)
// Comentarios: la lógica UI está separada de la lógica de negocio (builders/validador)
// para respetar el principio de responsabilidad única.

namespace MachineFabric.Forms
{
    public partial class MainForm : Form
    {
        // Listas de opciones para el modo personalizado
        private List<CPU> cpus = new List<CPU>();
        private List<Motherboard> motherboards = new List<Motherboard>();
        private List<RAM> rams = new List<RAM>();
        private List<GPU> gpus = new List<GPU>();
        private List<PSU> psus = new List<PSU>();
        private List<Storage> storages = new List<Storage>();
        private List<Chassis> chassis = new List<Chassis>();

        private DirectorEnsamblaje director = new DirectorEnsamblaje();

        public MainForm()
        {
            InitializeComponent();
            // Punto de diagnóstico: mostrar un mensaje para confirmar que el constructor y
            // InitializeComponent() se están ejecutando al iniciar la aplicación.
            // Diagnóstico removido para presentación: no mostrar mensajes al iniciar
            InicializarDatos();
            PoblarControles();
        }

        // Inicializa catálogos de componentes con ejemplos reales
        private void InicializarDatos()
        {
            cpus.Add(new CPU { Nombre = "AMD Ryzen 9 7950X", Socket = "AM5", ConsumoWatts = 170 });
            cpus.Add(new CPU { Nombre = "AMD Ryzen 5 5600", Socket = "AM4", ConsumoWatts = 65 });
            cpus.Add(new CPU { Nombre = "Intel Core i7-13700K", Socket = "LGA1700", ConsumoWatts = 125 });

            motherboards.Add(new Motherboard { Nombre = "ASUS ROG X670E", Socket = "AM5", TipoRAM = "DDR5" });
            motherboards.Add(new Motherboard { Nombre = "MSI B550M", Socket = "AM4", TipoRAM = "DDR4" });
            motherboards.Add(new Motherboard { Nombre = "Gigabyte Z790 AORUS", Socket = "LGA1700", TipoRAM = "DDR5" });

            rams.Add(new RAM { Nombre = "Corsair Vengeance 32GB", Tipo = "DDR5" });
            rams.Add(new RAM { Nombre = "G.Skill Trident Z 32GB", Tipo = "DDR5" });
            rams.Add(new RAM { Nombre = "Kingston Fury 16GB", Tipo = "DDR4" });

            gpus.Add(new GPU { Nombre = "NVIDIA RTX 4090", ConsumoRecomendadoWatts = 450 });
            gpus.Add(new GPU { Nombre = "NVIDIA RTX 4070 Ti", ConsumoRecomendadoWatts = 285 });
            gpus.Add(new GPU { Nombre = "NVIDIA RTX 3050", ConsumoRecomendadoWatts = 130 });

            psus.Add(new PSU { Nombre = "Corsair RM1000x", CapacidadWatts = 1000 });
            psus.Add(new PSU { Nombre = "Seasonic Focus 850W", CapacidadWatts = 850 });
            psus.Add(new PSU { Nombre = "EVGA 600 BR", CapacidadWatts = 600 });

            storages.Add(new Storage { Nombre = "Samsung 980 Pro 2TB", Descripcion = "NVMe M.2" });
            storages.Add(new Storage { Nombre = "Crucial P2 1TB", Descripcion = "NVMe" });
            storages.Add(new Storage { Nombre = "Samsung 970 EVO Plus 1TB", Descripcion = "NVMe" });

            chassis.Add(new Chassis { Nombre = "Lian Li O11", Descripcion = "Full Tower" });
            chassis.Add(new Chassis { Nombre = "NZXT H510", Descripcion = "Mid Tower" });
            chassis.Add(new Chassis { Nombre = "Fractal Define 7", Descripcion = "Mid Tower" });
        }

        // Población inicial de controles (presets y listas)
        private void PoblarControles()
        {
            cmbPresets.Items.Add("Gamer Extremo");
            cmbPresets.Items.Add("Gamer Económico");
            cmbPresets.Items.Add("Streamer");
            cmbPresets.SelectedIndex = 0;

            cmbCPU.DataSource = cpus;
            cmbMotherboard.DataSource = motherboards;
            cmbRAM.DataSource = rams;
            cmbGPU.DataSource = gpus;
            cmbPSU.DataSource = psus;
            cmbStorage.DataSource = storages;
            cmbChassis.DataSource = chassis;

            // Establecer indices por defecto
            cmbCPU.SelectedIndex = 0;
            cmbMotherboard.SelectedIndex = 0;
            cmbRAM.SelectedIndex = 0;
            cmbGPU.SelectedIndex = 0;
            cmbPSU.SelectedIndex = 0;
            cmbStorage.SelectedIndex = 0;
            cmbChassis.SelectedIndex = 0;

            // Validar inicialmente
            ValidarYActualizarEstado();
        }

        // Evento para ensamblar presets automáticos
        private void btnEnsamblarPreset_Click(object sender, EventArgs e)
        {
            IPCBuilder builder;
            switch (cmbPresets.SelectedItem as string)
            {
                case "Gamer Extremo":
                    builder = new GamerExtremoBuilder();
                    break;
                case "Gamer Económico":
                    builder = new GamerEconomicoBuilder();
                    break;
                case "Streamer":
                    builder = new StreamerBuilder();
                    break;
                default:
                    builder = new GamerEconomicoBuilder();
                    break;
            }

            var pc = director.Ensamblar(builder);
            rtbFicha.Text = pc.ObtenerFichaTecnica();
        }

        // Evento disparado cada vez que cambia la selección en el modo personalizado
        private void CustomSelectionChanged(object sender, EventArgs e)
        {
            ValidarYActualizarEstado();
        }

        // Valida compatibilidad y actualiza la UI en tiempo real
        private void ValidarYActualizarEstado()
        {
            var cpu = cmbCPU.SelectedItem as CPU;
            var mb = cmbMotherboard.SelectedItem as Motherboard;
            var ram = cmbRAM.SelectedItem as RAM;
            var gpu = cmbGPU.SelectedItem as GPU;
            var psu = cmbPSU.SelectedItem as PSU;

            var resultado = ValidadorCompatibilidad.Validar(cpu, mb, ram, gpu, psu);

            // Mostrar mensajes con colores según severidad
            rtbEstado.Clear();
            foreach (var msg in resultado.Mensajes)
            {
                if (msg.StartsWith("¡Error!"))
                {
                    rtbEstado.SelectionColor = System.Drawing.Color.Red;
                }
                else
                {
                    rtbEstado.SelectionColor = System.Drawing.Color.Green;
                }
                rtbEstado.AppendText(msg + Environment.NewLine);
            }

            btnEnsamblarPersonalizado.Enabled = resultado.EsCompatible;
        }

        // Ensamblado final en modo personalizado
        private void btnEnsamblarPersonalizado_Click(object sender, EventArgs e)
        {
            var builder = new CustomBuilder();
            builder
                .WithCPU(cmbCPU.SelectedItem as CPU)
                .WithMotherboard(cmbMotherboard.SelectedItem as Motherboard)
                .WithRAM(cmbRAM.SelectedItem as RAM)
                .WithGPU(cmbGPU.SelectedItem as GPU)
                .WithPSU(cmbPSU.SelectedItem as PSU)
                .WithStorage(cmbStorage.SelectedItem as Storage)
                .WithChassis(cmbChassis.SelectedItem as Chassis);

            var pc = director.Ensamblar(builder);
            rtbFicha.Text = pc.ObtenerFichaTecnica();
        }
    }
}
