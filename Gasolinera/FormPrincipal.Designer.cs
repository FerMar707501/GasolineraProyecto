using System.IO.Ports;
namespace Gasolinera

{
    partial class FormPrincipal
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
            this.components = new System.ComponentModel.Container();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblPrecioLabel = new System.Windows.Forms.Label();
            this.nudPrecio = new System.Windows.Forms.NumericUpDown();
            this.btnActualizarPrecio = new System.Windows.Forms.Button();
            this.lblTotalLabel = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnEstadisticas = new System.Windows.Forms.Button();
            this.tblBombas = new System.Windows.Forms.TableLayoutPanel();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.lblEstatus = new System.Windows.Forms.Label();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecio)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(35)))), ((int)(((byte)(90)))));
            this.pnlTop.Controls.Add(this.lblTitulo);
            this.pnlTop.Controls.Add(this.lblPrecioLabel);
            this.pnlTop.Controls.Add(this.nudPrecio);
            this.pnlTop.Controls.Add(this.btnActualizarPrecio);
            this.pnlTop.Controls.Add(this.lblTotalLabel);
            this.pnlTop.Controls.Add(this.lblTotal);
            this.pnlTop.Controls.Add(this.btnEstadisticas);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(900, 100);
            this.pnlTop.TabIndex = 2;
            this.pnlTop.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlTop_Paint);
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 12);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(336, 28);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "GASOLINERA  —  PANEL CENTRAL";
            // 
            // lblPrecioLabel
            // 
            this.lblPrecioLabel.AutoSize = true;
            this.lblPrecioLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPrecioLabel.ForeColor = System.Drawing.Color.LightGray;
            this.lblPrecioLabel.Location = new System.Drawing.Point(20, 62);
            this.lblPrecioLabel.Name = "lblPrecioLabel";
            this.lblPrecioLabel.Size = new System.Drawing.Size(121, 17);
            this.lblPrecioLabel.TabIndex = 1;
            this.lblPrecioLabel.Text = "Precio por litro (Q):";
            // 
            // nudPrecio
            // 
            this.nudPrecio.DecimalPlaces = 2;
            this.nudPrecio.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudPrecio.Increment = new decimal(new int[] {
            50,
            0,
            0,
            131072});
            this.nudPrecio.Location = new System.Drawing.Point(178, 58);
            this.nudPrecio.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
            this.nudPrecio.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.nudPrecio.Name = "nudPrecio";
            this.nudPrecio.Size = new System.Drawing.Size(95, 24);
            this.nudPrecio.TabIndex = 2;
            this.nudPrecio.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // btnActualizarPrecio
            // 
            this.btnActualizarPrecio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(180)))), ((int)(((byte)(90)))));
            this.btnActualizarPrecio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActualizarPrecio.FlatAppearance.BorderSize = 0;
            this.btnActualizarPrecio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizarPrecio.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnActualizarPrecio.ForeColor = System.Drawing.Color.White;
            this.btnActualizarPrecio.Location = new System.Drawing.Point(283, 55);
            this.btnActualizarPrecio.Name = "btnActualizarPrecio";
            this.btnActualizarPrecio.Size = new System.Drawing.Size(105, 32);
            this.btnActualizarPrecio.TabIndex = 3;
            this.btnActualizarPrecio.Text = "Actualizar";
            this.btnActualizarPrecio.UseVisualStyleBackColor = false;
            this.btnActualizarPrecio.Click += new System.EventHandler(this.btnActualizarPrecio_Click);
            // 
            // lblTotalLabel
            // 
            this.lblTotalLabel.AutoSize = true;
            this.lblTotalLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTotalLabel.ForeColor = System.Drawing.Color.LightGray;
            this.lblTotalLabel.Location = new System.Drawing.Point(440, 62);
            this.lblTotalLabel.Name = "lblTotalLabel";
            this.lblTotalLabel.Size = new System.Drawing.Size(177, 17);
            this.lblTotalLabel.TabIndex = 4;
            this.lblTotalLabel.Text = "Abastecimientos registrados:";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.White;
            this.lblTotal.Location = new System.Drawing.Point(640, 59);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(19, 21);
            this.lblTotal.TabIndex = 5;
            this.lblTotal.Text = "0";
            // 
            // btnEstadisticas
            // 
            this.btnEstadisticas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnEstadisticas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEstadisticas.FlatAppearance.BorderSize = 0;
            this.btnEstadisticas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEstadisticas.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEstadisticas.ForeColor = System.Drawing.Color.White;
            this.btnEstadisticas.Location = new System.Drawing.Point(720, 55);
            this.btnEstadisticas.Name = "btnEstadisticas";
            this.btnEstadisticas.Size = new System.Drawing.Size(160, 34);
            this.btnEstadisticas.TabIndex = 6;
            this.btnEstadisticas.Text = "Ver Estadisticas";
            this.btnEstadisticas.UseVisualStyleBackColor = false;
            this.btnEstadisticas.Click += new System.EventHandler(this.btnEstadisticas_Click);
            // 
            // tblBombas
            // 
            this.tblBombas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(248)))));
            this.tblBombas.ColumnCount = 2;
            this.tblBombas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblBombas.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblBombas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblBombas.Location = new System.Drawing.Point(0, 100);
            this.tblBombas.Name = "tblBombas";
            this.tblBombas.Padding = new System.Windows.Forms.Padding(10);
            this.tblBombas.RowCount = 2;
            this.tblBombas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblBombas.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblBombas.Size = new System.Drawing.Size(900, 514);
            this.tblBombas.TabIndex = 0;
            this.tblBombas.Paint += new System.Windows.Forms.PaintEventHandler(this.tblBombas_Paint);
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlBottom.Controls.Add(this.lblEstatus);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 614);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(900, 36);
            this.pnlBottom.TabIndex = 1;
            // 
            // lblEstatus
            // 
            this.lblEstatus.AutoSize = true;
            this.lblEstatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEstatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(220)))), ((int)(((byte)(130)))));
            this.lblEstatus.Location = new System.Drawing.Point(15, 10);
            this.lblEstatus.Name = "lblEstatus";
            this.lblEstatus.Size = new System.Drawing.Size(245, 15);
            this.lblEstatus.TabIndex = 0;
            this.lblEstatus.Text = "Sistema listo  |  Todas las bombas disponibles";
            // 
            // serialPort1
            // 
            this.serialPort1.PortName = "COM5";
            // 
            // FormPrincipal
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(238)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(900, 650);
            this.Controls.Add(this.tblBombas);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(900, 650);
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gasolinera - Panel Central";
            this.Load += new System.EventHandler(this.FormPrincipal_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrecio)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.ResumeLayout(false);

        }

        // ── Declaraciones de controles ────────────────────────────────────────
        private System.Windows.Forms.Panel              pnlTop;
        private System.Windows.Forms.Label              lblTitulo;
        private System.Windows.Forms.Label              lblPrecioLabel;
        private System.Windows.Forms.NumericUpDown      nudPrecio;
        private System.Windows.Forms.Button             btnActualizarPrecio;
        private System.Windows.Forms.Label              lblTotalLabel;
        private System.Windows.Forms.Label              lblTotal;
        private System.Windows.Forms.TableLayoutPanel   tblBombas;
        private System.Windows.Forms.Panel              pnlBottom;
        private System.Windows.Forms.Label              lblEstatus;
        private System.Windows.Forms.Button             btnEstadisticas;
        private SerialPort serialPort1;
    }
}
