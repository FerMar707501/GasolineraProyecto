namespace Gasolinera
{
    partial class FormFinalizarAbastecimiento
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblEncabezado = new System.Windows.Forms.Label();
            this.grpResumen = new System.Windows.Forms.GroupBox();
            this.lblCliente = new System.Windows.Forms.Label();
            this.lblValCliente = new System.Windows.Forms.Label();
            this.lblNit = new System.Windows.Forms.Label();
            this.lblValNit = new System.Windows.Forms.Label();
            this.lblTipo = new System.Windows.Forms.Label();
            this.lblValTipo = new System.Windows.Forms.Label();
            this.lblInicio = new System.Windows.Forms.Label();
            this.lblValInicio = new System.Windows.Forms.Label();
            this.lblSolicitados = new System.Windows.Forms.Label();
            this.lblValSolicitados = new System.Windows.Forms.Label();
            this.grpSensor = new System.Windows.Forms.GroupBox();
            this.lblSimulacion = new System.Windows.Forms.Label();
            this.nudLitros = new System.Windows.Forms.NumericUpDown();
            this.lblLitrosUnidad = new System.Windows.Forms.Label();
            this.grpTotal = new System.Windows.Forms.GroupBox();
            this.lblTotalLabel = new System.Windows.Forms.Label();
            this.lblTotalValor = new System.Windows.Forms.Label();
            this.lblReembolso = new System.Windows.Forms.Label();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.btnConfirmar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.grpResumen.SuspendLayout();
            this.grpSensor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLitros)).BeginInit();
            this.grpTotal.SuspendLayout();
            this.pnlBotones.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblEncabezado
            // 
            this.lblEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEncabezado.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblEncabezado.ForeColor = System.Drawing.Color.White;
            this.lblEncabezado.Location = new System.Drawing.Point(0, 0);
            this.lblEncabezado.Name = "lblEncabezado";
            this.lblEncabezado.Size = new System.Drawing.Size(430, 52);
            this.lblEncabezado.TabIndex = 0;
            this.lblEncabezado.Text = "Finalizar Abastecimiento";
            this.lblEncabezado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpResumen
            // 
            this.grpResumen.Controls.Add(this.lblCliente);
            this.grpResumen.Controls.Add(this.lblValCliente);
            this.grpResumen.Controls.Add(this.lblNit);
            this.grpResumen.Controls.Add(this.lblValNit);
            this.grpResumen.Controls.Add(this.lblTipo);
            this.grpResumen.Controls.Add(this.lblValTipo);
            this.grpResumen.Controls.Add(this.lblInicio);
            this.grpResumen.Controls.Add(this.lblValInicio);
            this.grpResumen.Controls.Add(this.lblSolicitados);
            this.grpResumen.Controls.Add(this.lblValSolicitados);
            this.grpResumen.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpResumen.Location = new System.Drawing.Point(18, 64);
            this.grpResumen.Name = "grpResumen";
            this.grpResumen.Size = new System.Drawing.Size(394, 166);
            this.grpResumen.TabIndex = 1;
            this.grpResumen.TabStop = false;
            this.grpResumen.Text = "Abastecimiento en curso";
            // 
            // lblCliente
            // 
            this.lblCliente.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCliente.Location = new System.Drawing.Point(14, 26);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(110, 20);
            this.lblCliente.TabIndex = 0;
            this.lblCliente.Text = "Cliente:";
            // 
            // lblValCliente
            // 
            this.lblValCliente.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblValCliente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(35)))), ((int)(((byte)(90)))));
            this.lblValCliente.Location = new System.Drawing.Point(130, 26);
            this.lblValCliente.Name = "lblValCliente";
            this.lblValCliente.Size = new System.Drawing.Size(248, 20);
            this.lblValCliente.TabIndex = 1;
            // 
            // lblNit
            // 
            this.lblNit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNit.Location = new System.Drawing.Point(14, 52);
            this.lblNit.Name = "lblNit";
            this.lblNit.Size = new System.Drawing.Size(110, 20);
            this.lblNit.TabIndex = 2;
            this.lblNit.Text = "NIT:";
            // 
            // lblValNit
            // 
            this.lblValNit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblValNit.ForeColor = System.Drawing.Color.DimGray;
            this.lblValNit.Location = new System.Drawing.Point(130, 52);
            this.lblValNit.Name = "lblValNit";
            this.lblValNit.Size = new System.Drawing.Size(248, 20);
            this.lblValNit.TabIndex = 3;
            // 
            // lblTipo
            // 
            this.lblTipo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTipo.Location = new System.Drawing.Point(14, 78);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(110, 20);
            this.lblTipo.TabIndex = 4;
            this.lblTipo.Text = "Tipo:";
            // 
            // lblValTipo
            // 
            this.lblValTipo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblValTipo.Location = new System.Drawing.Point(130, 78);
            this.lblValTipo.Name = "lblValTipo";
            this.lblValTipo.Size = new System.Drawing.Size(248, 20);
            this.lblValTipo.TabIndex = 5;
            // 
            // lblInicio
            // 
            this.lblInicio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInicio.Location = new System.Drawing.Point(14, 104);
            this.lblInicio.Name = "lblInicio";
            this.lblInicio.Size = new System.Drawing.Size(110, 20);
            this.lblInicio.TabIndex = 6;
            this.lblInicio.Text = "Hora de inicio:";
            // 
            // lblValInicio
            // 
            this.lblValInicio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblValInicio.ForeColor = System.Drawing.Color.DimGray;
            this.lblValInicio.Location = new System.Drawing.Point(130, 104);
            this.lblValInicio.Name = "lblValInicio";
            this.lblValInicio.Size = new System.Drawing.Size(248, 20);
            this.lblValInicio.TabIndex = 7;
            // 
            // lblSolicitados
            // 
            this.lblSolicitados.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSolicitados.Location = new System.Drawing.Point(14, 130);
            this.lblSolicitados.Name = "lblSolicitados";
            this.lblSolicitados.Size = new System.Drawing.Size(110, 20);
            this.lblSolicitados.TabIndex = 8;
            this.lblSolicitados.Text = "Litros solicitados:";
            // 
            // lblValSolicitados
            // 
            this.lblValSolicitados.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblValSolicitados.ForeColor = System.Drawing.Color.DimGray;
            this.lblValSolicitados.Location = new System.Drawing.Point(130, 130);
            this.lblValSolicitados.Name = "lblValSolicitados";
            this.lblValSolicitados.Size = new System.Drawing.Size(248, 20);
            this.lblValSolicitados.TabIndex = 9;
            // 
            // grpSensor
            // 
            this.grpSensor.Controls.Add(this.lblSimulacion);
            this.grpSensor.Controls.Add(this.nudLitros);
            this.grpSensor.Controls.Add(this.lblLitrosUnidad);
            this.grpSensor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpSensor.Location = new System.Drawing.Point(18, 241);
            this.grpSensor.Name = "grpSensor";
            this.grpSensor.Size = new System.Drawing.Size(394, 65);
            this.grpSensor.TabIndex = 2;
            this.grpSensor.TabStop = false;
            this.grpSensor.Text = "Sensor de llenado  (simulacion)";
            // 
            // lblSimulacion
            // 
            this.lblSimulacion.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSimulacion.Location = new System.Drawing.Point(14, 28);
            this.lblSimulacion.Name = "lblSimulacion";
            this.lblSimulacion.Size = new System.Drawing.Size(140, 22);
            this.lblSimulacion.TabIndex = 0;
            this.lblSimulacion.Text = "Litros dispensados:";
            // 
            // nudLitros
            // 
            this.nudLitros.DecimalPlaces = 2;
            this.nudLitros.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudLitros.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.nudLitros.Location = new System.Drawing.Point(160, 24);
            this.nudLitros.Maximum = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.nudLitros.Name = "nudLitros";
            this.nudLitros.Size = new System.Drawing.Size(110, 24);
            this.nudLitros.TabIndex = 1;
            this.nudLitros.ValueChanged += new System.EventHandler(this.nudLitros_ValueChanged);
            // 
            // lblLitrosUnidad
            // 
            this.lblLitrosUnidad.AutoSize = true;
            this.lblLitrosUnidad.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLitrosUnidad.Location = new System.Drawing.Point(278, 28);
            this.lblLitrosUnidad.Name = "lblLitrosUnidad";
            this.lblLitrosUnidad.Size = new System.Drawing.Size(37, 17);
            this.lblLitrosUnidad.TabIndex = 2;
            this.lblLitrosUnidad.Text = "litros";
            // 
            // grpTotal
            // 
            this.grpTotal.Controls.Add(this.lblTotalLabel);
            this.grpTotal.Controls.Add(this.lblTotalValor);
            this.grpTotal.Controls.Add(this.lblReembolso);
            this.grpTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpTotal.Location = new System.Drawing.Point(18, 316);
            this.grpTotal.Name = "grpTotal";
            this.grpTotal.Size = new System.Drawing.Size(394, 68);
            this.grpTotal.TabIndex = 3;
            this.grpTotal.TabStop = false;
            this.grpTotal.Text = "Cobro";
            // 
            // lblTotalLabel
            // 
            this.lblTotalLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTotalLabel.Location = new System.Drawing.Point(14, 22);
            this.lblTotalLabel.Name = "lblTotalLabel";
            this.lblTotalLabel.Size = new System.Drawing.Size(130, 26);
            this.lblTotalLabel.TabIndex = 0;
            this.lblTotalLabel.Text = "Total a cobrar:";
            // 
            // lblTotalValor
            // 
            this.lblTotalValor.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTotalValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(130)))), ((int)(((byte)(50)))));
            this.lblTotalValor.Location = new System.Drawing.Point(150, 20);
            this.lblTotalValor.Name = "lblTotalValor";
            this.lblTotalValor.Size = new System.Drawing.Size(180, 28);
            this.lblTotalValor.TabIndex = 1;
            this.lblTotalValor.Text = "Q 0.00";
            // 
            // lblReembolso
            // 
            this.lblReembolso.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblReembolso.ForeColor = System.Drawing.Color.OrangeRed;
            this.lblReembolso.Location = new System.Drawing.Point(14, 48);
            this.lblReembolso.Name = "lblReembolso";
            this.lblReembolso.Size = new System.Drawing.Size(360, 18);
            this.lblReembolso.TabIndex = 2;
            // 
            // pnlBotones
            // 
            this.pnlBotones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(248)))));
            this.pnlBotones.Controls.Add(this.btnConfirmar);
            this.pnlBotones.Controls.Add(this.btnCancelar);
            this.pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBotones.Location = new System.Drawing.Point(0, 396);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new System.Drawing.Size(430, 60);
            this.pnlBotones.TabIndex = 4;
            // 
            // btnConfirmar
            // 
            this.btnConfirmar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnConfirmar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirmar.FlatAppearance.BorderSize = 0;
            this.btnConfirmar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnConfirmar.ForeColor = System.Drawing.Color.White;
            this.btnConfirmar.Location = new System.Drawing.Point(115, 11);
            this.btnConfirmar.Name = "btnConfirmar";
            this.btnConfirmar.Size = new System.Drawing.Size(155, 38);
            this.btnConfirmar.TabIndex = 0;
            this.btnConfirmar.Text = "Confirmar cobro";
            this.btnConfirmar.UseVisualStyleBackColor = false;
            this.btnConfirmar.Click += new System.EventHandler(this.btnConfirmar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(110)))));
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(285, 11);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(115, 38);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            // 
            // FormFinalizarAbastecimiento
            // 
            this.AcceptButton = this.btnConfirmar;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(430, 456);
            this.Controls.Add(this.lblEncabezado);
            this.Controls.Add(this.grpResumen);
            this.Controls.Add(this.grpSensor);
            this.Controls.Add(this.grpTotal);
            this.Controls.Add(this.pnlBotones);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormFinalizarAbastecimiento";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Finalizar Abastecimiento";
            this.Load += new System.EventHandler(this.FormFinalizarAbastecimiento_Load);
            this.grpResumen.ResumeLayout(false);
            this.grpSensor.ResumeLayout(false);
            this.grpSensor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLitros)).EndInit();
            this.grpTotal.ResumeLayout(false);
            this.pnlBotones.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label         lblEncabezado;
        private System.Windows.Forms.GroupBox      grpResumen;
        private System.Windows.Forms.Label         lblCliente;
        private System.Windows.Forms.Label         lblValCliente;
        private System.Windows.Forms.Label         lblNit;
        private System.Windows.Forms.Label         lblValNit;
        private System.Windows.Forms.Label         lblTipo;
        private System.Windows.Forms.Label         lblValTipo;
        private System.Windows.Forms.Label         lblInicio;
        private System.Windows.Forms.Label         lblValInicio;
        private System.Windows.Forms.Label         lblSolicitados;
        private System.Windows.Forms.Label         lblValSolicitados;
        private System.Windows.Forms.GroupBox      grpSensor;
        private System.Windows.Forms.Label         lblSimulacion;
        private System.Windows.Forms.NumericUpDown nudLitros;
        private System.Windows.Forms.Label         lblLitrosUnidad;
        private System.Windows.Forms.GroupBox      grpTotal;
        private System.Windows.Forms.Label         lblTotalLabel;
        private System.Windows.Forms.Label         lblTotalValor;
        private System.Windows.Forms.Label         lblReembolso;
        private System.Windows.Forms.Panel         pnlBotones;
        private System.Windows.Forms.Button        btnConfirmar;
        private System.Windows.Forms.Button        btnCancelar;
    }
}
