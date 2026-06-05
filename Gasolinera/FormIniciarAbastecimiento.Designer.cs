namespace Gasolinera
{
    partial class FormIniciarAbastecimiento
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
            this.grpDatos = new System.Windows.Forms.GroupBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblNit = new System.Windows.Forms.Label();
            this.txtNit = new System.Windows.Forms.TextBox();
            this.chkCF = new System.Windows.Forms.CheckBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.rdbPrepago = new System.Windows.Forms.RadioButton();
            this.rdbTanqueLleno = new System.Windows.Forms.RadioButton();
            this.pnlPrepago = new System.Windows.Forms.Panel();
            this.lblMonto = new System.Windows.Forms.Label();
            this.nudMonto = new System.Windows.Forms.NumericUpDown();
            this.lblEquivale = new System.Windows.Forms.Label();
            this.lblPrecioInfo = new System.Windows.Forms.Label();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.grpDatos.SuspendLayout();
            this.pnlPrepago.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudMonto)).BeginInit();
            this.pnlBotones.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblEncabezado
            // 
            this.lblEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(35)))), ((int)(((byte)(90)))));
            this.lblEncabezado.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEncabezado.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblEncabezado.ForeColor = System.Drawing.Color.White;
            this.lblEncabezado.Location = new System.Drawing.Point(0, 0);
            this.lblEncabezado.Name = "lblEncabezado";
            this.lblEncabezado.Size = new System.Drawing.Size(430, 52);
            this.lblEncabezado.TabIndex = 0;
            this.lblEncabezado.Text = "Iniciar Abastecimiento";
            this.lblEncabezado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpDatos
            // 
            this.grpDatos.Controls.Add(this.lblNombre);
            this.grpDatos.Controls.Add(this.txtNombre);
            this.grpDatos.Controls.Add(this.lblNit);
            this.grpDatos.Controls.Add(this.txtNit);
            this.grpDatos.Controls.Add(this.chkCF);
            this.grpDatos.Controls.Add(this.lblTipo);
            this.grpDatos.Controls.Add(this.rdbPrepago);
            this.grpDatos.Controls.Add(this.rdbTanqueLleno);
            this.grpDatos.Controls.Add(this.pnlPrepago);
            this.grpDatos.Controls.Add(this.lblPrecioInfo);
            this.grpDatos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpDatos.Location = new System.Drawing.Point(18, 64);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Size = new System.Drawing.Size(394, 261);
            this.grpDatos.TabIndex = 1;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "Datos del abastecimiento";
            // 
            // lblNombre
            // 
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNombre.Location = new System.Drawing.Point(14, 28);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(140, 20);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre del cliente:";
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNombre.Location = new System.Drawing.Point(160, 25);
            this.txtNombre.MaxLength = 60;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(218, 24);
            this.txtNombre.TabIndex = 1;
            // 
            // lblNit
            // 
            this.lblNit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNit.Location = new System.Drawing.Point(14, 60);
            this.lblNit.Name = "lblNit";
            this.lblNit.Size = new System.Drawing.Size(140, 20);
            this.lblNit.TabIndex = 2;
            this.lblNit.Text = "NIT:";
            // 
            // txtNit
            // 
            this.txtNit.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNit.Location = new System.Drawing.Point(160, 57);
            this.txtNit.MaxLength = 20;
            this.txtNit.Name = "txtNit";
            this.txtNit.Size = new System.Drawing.Size(130, 24);
            this.txtNit.TabIndex = 3;
            // 
            // chkCF
            // 
            this.chkCF.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkCF.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkCF.ForeColor = System.Drawing.Color.DimGray;
            this.chkCF.Location = new System.Drawing.Point(298, 58);
            this.chkCF.Name = "chkCF";
            this.chkCF.Size = new System.Drawing.Size(80, 24);
            this.chkCF.TabIndex = 4;
            this.chkCF.Text = "CF";
            this.chkCF.CheckedChanged += new System.EventHandler(this.chkCF_CheckedChanged);
            // 
            // lblTipo
            // 
            this.lblTipo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTipo.Location = new System.Drawing.Point(14, 90);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(160, 20);
            this.lblTipo.TabIndex = 5;
            this.lblTipo.Text = "Tipo de abastecimiento:";
            // 
            // rdbPrepago
            // 
            this.rdbPrepago.Checked = true;
            this.rdbPrepago.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdbPrepago.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rdbPrepago.Location = new System.Drawing.Point(14, 114);
            this.rdbPrepago.Name = "rdbPrepago";
            this.rdbPrepago.Size = new System.Drawing.Size(100, 24);
            this.rdbPrepago.TabIndex = 6;
            this.rdbPrepago.TabStop = true;
            this.rdbPrepago.Text = "Prepago";
            this.rdbPrepago.CheckedChanged += new System.EventHandler(this.rdbTipo_CheckedChanged);
            // 
            // rdbTanqueLleno
            // 
            this.rdbTanqueLleno.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdbTanqueLleno.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rdbTanqueLleno.Location = new System.Drawing.Point(125, 114);
            this.rdbTanqueLleno.Name = "rdbTanqueLleno";
            this.rdbTanqueLleno.Size = new System.Drawing.Size(120, 24);
            this.rdbTanqueLleno.TabIndex = 7;
            this.rdbTanqueLleno.Text = "Tanque lleno";
            // 
            // pnlPrepago
            // 
            this.pnlPrepago.Controls.Add(this.lblMonto);
            this.pnlPrepago.Controls.Add(this.nudMonto);
            this.pnlPrepago.Controls.Add(this.lblEquivale);
            this.pnlPrepago.Location = new System.Drawing.Point(14, 144);
            this.pnlPrepago.Name = "pnlPrepago";
            this.pnlPrepago.Size = new System.Drawing.Size(366, 70);
            this.pnlPrepago.TabIndex = 8;
            // 
            // lblMonto
            // 
            this.lblMonto.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMonto.Location = new System.Drawing.Point(0, 6);
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Size = new System.Drawing.Size(140, 20);
            this.lblMonto.TabIndex = 0;
            this.lblMonto.Text = "Monto a pagar (Q):";
            // 
            // nudMonto
            // 
            this.nudMonto.DecimalPlaces = 2;
            this.nudMonto.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudMonto.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudMonto.Location = new System.Drawing.Point(145, 3);
            this.nudMonto.Maximum = new decimal(new int[] {
            99999,
            0,
            0,
            0});
            this.nudMonto.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudMonto.Name = "nudMonto";
            this.nudMonto.Size = new System.Drawing.Size(110, 24);
            this.nudMonto.TabIndex = 1;
            this.nudMonto.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudMonto.ValueChanged += new System.EventHandler(this.nudMonto_ValueChanged);
            // 
            // lblEquivale
            // 
            this.lblEquivale.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblEquivale.ForeColor = System.Drawing.Color.DimGray;
            this.lblEquivale.Location = new System.Drawing.Point(0, 36);
            this.lblEquivale.Name = "lblEquivale";
            this.lblEquivale.Size = new System.Drawing.Size(360, 22);
            this.lblEquivale.TabIndex = 2;
            this.lblEquivale.Text = "Equivale a: 0.00 litros";
            // 
            // lblPrecioInfo
            // 
            this.lblPrecioInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblPrecioInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblPrecioInfo.Location = new System.Drawing.Point(14, 228);
            this.lblPrecioInfo.Name = "lblPrecioInfo";
            this.lblPrecioInfo.Size = new System.Drawing.Size(360, 20);
            this.lblPrecioInfo.TabIndex = 9;
            // 
            // pnlBotones
            // 
            this.pnlBotones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(248)))));
            this.pnlBotones.Controls.Add(this.btnIniciar);
            this.pnlBotones.Controls.Add(this.btnCancelar);
            this.pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBotones.Location = new System.Drawing.Point(0, 341);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new System.Drawing.Size(430, 60);
            this.pnlBotones.TabIndex = 2;
            // 
            // btnIniciar
            // 
            this.btnIniciar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(130)))), ((int)(((byte)(210)))));
            this.btnIniciar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIniciar.FlatAppearance.BorderSize = 0;
            this.btnIniciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIniciar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnIniciar.ForeColor = System.Drawing.Color.White;
            this.btnIniciar.Location = new System.Drawing.Point(150, 11);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(130, 38);
            this.btnIniciar.TabIndex = 0;
            this.btnIniciar.Text = "Iniciar";
            this.btnIniciar.UseVisualStyleBackColor = false;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(298, 11);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(130, 38);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            // 
            // FormIniciarAbastecimiento
            // 
            this.AcceptButton = this.btnIniciar;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(430, 401);
            this.Controls.Add(this.lblEncabezado);
            this.Controls.Add(this.grpDatos);
            this.Controls.Add(this.pnlBotones);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormIniciarAbastecimiento";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Iniciar Abastecimiento";
            this.Load += new System.EventHandler(this.FormIniciarAbastecimiento_Load);
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            this.pnlPrepago.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudMonto)).EndInit();
            this.pnlBotones.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        // ── Declaraciones ─────────────────────────────────────────────────────
        private System.Windows.Forms.Label         lblEncabezado;
        private System.Windows.Forms.GroupBox      grpDatos;
        private System.Windows.Forms.Label         lblNombre;
        private System.Windows.Forms.TextBox       txtNombre;
        private System.Windows.Forms.Label         lblNit;
        private System.Windows.Forms.TextBox       txtNit;
        private System.Windows.Forms.CheckBox      chkCF;
        private System.Windows.Forms.Label         lblTipo;
        private System.Windows.Forms.RadioButton   rdbPrepago;
        private System.Windows.Forms.RadioButton   rdbTanqueLleno;
        private System.Windows.Forms.Panel         pnlPrepago;
        private System.Windows.Forms.Label         lblMonto;
        private System.Windows.Forms.NumericUpDown nudMonto;
        private System.Windows.Forms.Label         lblEquivale;
        private System.Windows.Forms.Label         lblPrecioInfo;
        private System.Windows.Forms.Panel         pnlBotones;
        private System.Windows.Forms.Button        btnIniciar;
        private System.Windows.Forms.Button        btnCancelar;
    }
}
