namespace MachineFabric.Forms
{
    // Autor: Cesar Bedoya
    // Este archivo fue generado y adaptado para contener el diseñador del formulario
    // MainForm. Mantiene la disposición de controles y la conexión de eventos.
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpPresets = new System.Windows.Forms.GroupBox();
            this.cmbPresets = new System.Windows.Forms.ComboBox();
            this.btnEnsamblarPreset = new System.Windows.Forms.Button();
            this.grpPersonalizado = new System.Windows.Forms.GroupBox();
            this.lblPSU = new System.Windows.Forms.Label();
            this.cmbPSU = new System.Windows.Forms.ComboBox();
            this.lblGPU = new System.Windows.Forms.Label();
            this.cmbGPU = new System.Windows.Forms.ComboBox();
            this.lblRAM = new System.Windows.Forms.Label();
            this.cmbRAM = new System.Windows.Forms.ComboBox();
            this.lblMotherboard = new System.Windows.Forms.Label();
            this.cmbMotherboard = new System.Windows.Forms.ComboBox();
            this.lblCPU = new System.Windows.Forms.Label();
            this.cmbCPU = new System.Windows.Forms.ComboBox();
            this.lblStorage = new System.Windows.Forms.Label();
            this.cmbStorage = new System.Windows.Forms.ComboBox();
            this.lblChassis = new System.Windows.Forms.Label();
            this.cmbChassis = new System.Windows.Forms.ComboBox();
            this.btnEnsamblarPersonalizado = new System.Windows.Forms.Button();
            this.grpEstado = new System.Windows.Forms.GroupBox();
            this.rtbEstado = new System.Windows.Forms.RichTextBox();
            this.rtbFicha = new System.Windows.Forms.RichTextBox();
            this.grpPresets.SuspendLayout();
            this.grpPersonalizado.SuspendLayout();
            this.grpEstado.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpPresets
            // 
            this.grpPresets.Controls.Add(this.cmbPresets);
            this.grpPresets.Controls.Add(this.btnEnsamblarPreset);
            this.grpPresets.Location = new System.Drawing.Point(12, 12);
            this.grpPresets.Name = "grpPresets";
            this.grpPresets.Size = new System.Drawing.Size(360, 80);
            this.grpPresets.TabIndex = 0;
            this.grpPresets.TabStop = false;
            this.grpPresets.Text = "Presets por Defecto";
            // 
            // cmbPresets
            // 
            this.cmbPresets.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPresets.FormattingEnabled = true;
            this.cmbPresets.Location = new System.Drawing.Point(16, 32);
            this.cmbPresets.Name = "cmbPresets";
            this.cmbPresets.Size = new System.Drawing.Size(220, 23);
            this.cmbPresets.TabIndex = 0;
            // 
            // btnEnsamblarPreset
            // 
            this.btnEnsamblarPreset.Location = new System.Drawing.Point(250, 30);
            this.btnEnsamblarPreset.Name = "btnEnsamblarPreset";
            this.btnEnsamblarPreset.Size = new System.Drawing.Size(95, 26);
            this.btnEnsamblarPreset.TabIndex = 1;
            this.btnEnsamblarPreset.Text = "Ensamblar Preset";
            this.btnEnsamblarPreset.UseVisualStyleBackColor = true;
            this.btnEnsamblarPreset.Click += new System.EventHandler(this.btnEnsamblarPreset_Click);
            // 
            // grpPersonalizado
            // 
            this.grpPersonalizado.Controls.Add(this.lblPSU);
            this.grpPersonalizado.Controls.Add(this.cmbPSU);
            this.grpPersonalizado.Controls.Add(this.lblGPU);
            this.grpPersonalizado.Controls.Add(this.cmbGPU);
            this.grpPersonalizado.Controls.Add(this.lblRAM);
            this.grpPersonalizado.Controls.Add(this.cmbRAM);
            this.grpPersonalizado.Controls.Add(this.lblMotherboard);
            this.grpPersonalizado.Controls.Add(this.cmbMotherboard);
            this.grpPersonalizado.Controls.Add(this.lblCPU);
            this.grpPersonalizado.Controls.Add(this.cmbCPU);
            this.grpPersonalizado.Controls.Add(this.lblStorage);
            this.grpPersonalizado.Controls.Add(this.cmbStorage);
            this.grpPersonalizado.Controls.Add(this.lblChassis);
            this.grpPersonalizado.Controls.Add(this.cmbChassis);
            this.grpPersonalizado.Controls.Add(this.btnEnsamblarPersonalizado);
            this.grpPersonalizado.Location = new System.Drawing.Point(12, 100);
            this.grpPersonalizado.Name = "grpPersonalizado";
            this.grpPersonalizado.Size = new System.Drawing.Size(360, 300);
            this.grpPersonalizado.TabIndex = 1;
            this.grpPersonalizado.TabStop = false;
            this.grpPersonalizado.Text = "Ensamble Personalizado";
            // 
            // lblPSU
            // 
            this.lblPSU.AutoSize = true;
            this.lblPSU.Location = new System.Drawing.Point(16, 200);
            this.lblPSU.Name = "lblPSU";
            this.lblPSU.Size = new System.Drawing.Size(34, 15);
            this.lblPSU.TabIndex = 14;
            this.lblPSU.Text = "PSU:";
            // 
            // cmbPSU
            // 
            this.cmbPSU.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPSU.FormattingEnabled = true;
            this.cmbPSU.Location = new System.Drawing.Point(100, 197);
            this.cmbPSU.Name = "cmbPSU";
            this.cmbPSU.Size = new System.Drawing.Size(230, 23);
            this.cmbPSU.TabIndex = 13;
            this.cmbPSU.SelectedIndexChanged += new System.EventHandler(this.CustomSelectionChanged);
            // 
            // lblGPU
            // 
            this.lblGPU.AutoSize = true;
            this.lblGPU.Location = new System.Drawing.Point(16, 165);
            this.lblGPU.Name = "lblGPU";
            this.lblGPU.Size = new System.Drawing.Size(33, 15);
            this.lblGPU.TabIndex = 12;
            this.lblGPU.Text = "GPU:";
            // 
            // cmbGPU
            // 
            this.cmbGPU.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGPU.FormattingEnabled = true;
            this.cmbGPU.Location = new System.Drawing.Point(100, 162);
            this.cmbGPU.Name = "cmbGPU";
            this.cmbGPU.Size = new System.Drawing.Size(230, 23);
            this.cmbGPU.TabIndex = 11;
            this.cmbGPU.SelectedIndexChanged += new System.EventHandler(this.CustomSelectionChanged);
            // 
            // lblRAM
            // 
            this.lblRAM.AutoSize = true;
            this.lblRAM.Location = new System.Drawing.Point(16, 130);
            this.lblRAM.Name = "lblRAM";
            this.lblRAM.Size = new System.Drawing.Size(37, 15);
            this.lblRAM.TabIndex = 10;
            this.lblRAM.Text = "RAM:";
            // 
            // cmbRAM
            // 
            this.cmbRAM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRAM.FormattingEnabled = true;
            this.cmbRAM.Location = new System.Drawing.Point(100, 127);
            this.cmbRAM.Name = "cmbRAM";
            this.cmbRAM.Size = new System.Drawing.Size(230, 23);
            this.cmbRAM.TabIndex = 9;
            this.cmbRAM.SelectedIndexChanged += new System.EventHandler(this.CustomSelectionChanged);
            // 
            // lblMotherboard
            // 
            this.lblMotherboard.AutoSize = true;
            this.lblMotherboard.Location = new System.Drawing.Point(16, 95);
            this.lblMotherboard.Name = "lblMotherboard";
            this.lblMotherboard.Size = new System.Drawing.Size(78, 15);
            this.lblMotherboard.TabIndex = 8;
            this.lblMotherboard.Text = "Motherboard:";
            // 
            // cmbMotherboard
            // 
            this.cmbMotherboard.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMotherboard.FormattingEnabled = true;
            this.cmbMotherboard.Location = new System.Drawing.Point(100, 92);
            this.cmbMotherboard.Name = "cmbMotherboard";
            this.cmbMotherboard.Size = new System.Drawing.Size(230, 23);
            this.cmbMotherboard.TabIndex = 7;
            this.cmbMotherboard.SelectedIndexChanged += new System.EventHandler(this.CustomSelectionChanged);
            // 
            // lblCPU
            // 
            this.lblCPU.AutoSize = true;
            this.lblCPU.Location = new System.Drawing.Point(16, 60);
            this.lblCPU.Name = "lblCPU";
            this.lblCPU.Size = new System.Drawing.Size(33, 15);
            this.lblCPU.TabIndex = 6;
            this.lblCPU.Text = "CPU:";
            // 
            // cmbCPU
            // 
            this.cmbCPU.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCPU.FormattingEnabled = true;
            this.cmbCPU.Location = new System.Drawing.Point(100, 57);
            this.cmbCPU.Name = "cmbCPU";
            this.cmbCPU.Size = new System.Drawing.Size(230, 23);
            this.cmbCPU.TabIndex = 5;
            this.cmbCPU.SelectedIndexChanged += new System.EventHandler(this.CustomSelectionChanged);
            // 
            // lblStorage
            // 
            this.lblStorage.AutoSize = true;
            this.lblStorage.Location = new System.Drawing.Point(16, 235);
            this.lblStorage.Name = "lblStorage";
            this.lblStorage.Size = new System.Drawing.Size(58, 15);
            this.lblStorage.TabIndex = 4;
            this.lblStorage.Text = "Storage:";
            // 
            // cmbStorage
            // 
            this.cmbStorage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStorage.FormattingEnabled = true;
            this.cmbStorage.Location = new System.Drawing.Point(100, 232);
            this.cmbStorage.Name = "cmbStorage";
            this.cmbStorage.Size = new System.Drawing.Size(230, 23);
            this.cmbStorage.TabIndex = 3;
            // 
            // lblChassis
            // 
            this.lblChassis.AutoSize = true;
            this.lblChassis.Location = new System.Drawing.Point(16, 267);
            this.lblChassis.Name = "lblChassis";
            this.lblChassis.Size = new System.Drawing.Size(51, 15);
            this.lblChassis.TabIndex = 2;
            this.lblChassis.Text = "Chasis:";
            // 
            // cmbChassis
            // 
            this.cmbChassis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbChassis.FormattingEnabled = true;
            this.cmbChassis.Location = new System.Drawing.Point(100, 264);
            this.cmbChassis.Name = "cmbChassis";
            this.cmbChassis.Size = new System.Drawing.Size(230, 23);
            this.cmbChassis.TabIndex = 1;
            // 
            // btnEnsamblarPersonalizado
            // 
            this.btnEnsamblarPersonalizado.Location = new System.Drawing.Point(220, 20);
            this.btnEnsamblarPersonalizado.Name = "btnEnsamblarPersonalizado";
            this.btnEnsamblarPersonalizado.Size = new System.Drawing.Size(110, 26);
            this.btnEnsamblarPersonalizado.TabIndex = 0;
            this.btnEnsamblarPersonalizado.Text = "Ensamblar Personalizado";
            this.btnEnsamblarPersonalizado.UseVisualStyleBackColor = true;
            this.btnEnsamblarPersonalizado.Click += new System.EventHandler(this.btnEnsamblarPersonalizado_Click);
            // 
            // grpEstado
            // 
            this.grpEstado.Controls.Add(this.rtbEstado);
            this.grpEstado.Location = new System.Drawing.Point(390, 12);
            this.grpEstado.Name = "grpEstado";
            this.grpEstado.Size = new System.Drawing.Size(380, 200);
            this.grpEstado.TabIndex = 2;
            this.grpEstado.TabStop = false;
            this.grpEstado.Text = "Estado de Compatibilidad";
            // 
            // rtbEstado
            // 
            this.rtbEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbEstado.Location = new System.Drawing.Point(3, 19);
            this.rtbEstado.Name = "rtbEstado";
            this.rtbEstado.ReadOnly = true;
            this.rtbEstado.Size = new System.Drawing.Size(374, 178);
            this.rtbEstado.TabIndex = 0;
            this.rtbEstado.Text = "";
            // 
            // rtbFicha
            // 
            this.rtbFicha.Location = new System.Drawing.Point(390, 220);
            this.rtbFicha.Name = "rtbFicha";
            this.rtbFicha.ReadOnly = true;
            this.rtbFicha.Size = new System.Drawing.Size(380, 180);
            this.rtbFicha.TabIndex = 3;
            this.rtbFicha.Text = "";
            // 
            // MainForm
            // Configuración básica del formulario: tamaño, título y controles hijos.
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 411);
            this.Controls.Add(this.rtbFicha);
            this.Controls.Add(this.grpEstado);
            this.Controls.Add(this.grpPersonalizado);
            this.Controls.Add(this.grpPresets);
            this.Name = "MainForm";
            this.Text = "Machine Fabric - Ensamblador de PCs";

            // Liberar/layout de contenedores
            this.grpPresets.ResumeLayout(false);
            this.grpPersonalizado.ResumeLayout(false);
            this.grpPersonalizado.PerformLayout();
            this.grpEstado.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpPresets;
        private System.Windows.Forms.ComboBox cmbPresets;
        private System.Windows.Forms.Button btnEnsamblarPreset;
        private System.Windows.Forms.GroupBox grpPersonalizado;
        private System.Windows.Forms.Button btnEnsamblarPersonalizado;
        private System.Windows.Forms.ComboBox cmbCPU;
        private System.Windows.Forms.Label lblStorage;
        private System.Windows.Forms.ComboBox cmbStorage;
        private System.Windows.Forms.Label lblChassis;
        private System.Windows.Forms.ComboBox cmbChassis;
        private System.Windows.Forms.Label lblCPU;
        private System.Windows.Forms.Label lblMotherboard;
        private System.Windows.Forms.ComboBox cmbMotherboard;
        private System.Windows.Forms.Label lblRAM;
        private System.Windows.Forms.ComboBox cmbRAM;
        private System.Windows.Forms.Label lblGPU;
        private System.Windows.Forms.ComboBox cmbGPU;
        private System.Windows.Forms.Label lblPSU;
        private System.Windows.Forms.ComboBox cmbPSU;
        private System.Windows.Forms.GroupBox grpEstado;
        private System.Windows.Forms.RichTextBox rtbEstado;
        private System.Windows.Forms.RichTextBox rtbFicha;
    }
}
