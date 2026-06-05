namespace Gasolinera
{
    partial class FormEstadisticas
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
            this.pnlHeader       = new System.Windows.Forms.Panel();
            this.lblTitulo       = new System.Windows.Forms.Label();
            this.tabControl      = new System.Windows.Forms.TabControl();

            // ── Tab 1: Cierre de Caja ─────────────────────────────────────────
            this.tabCierre       = new System.Windows.Forms.TabPage();
            this.pnlCierreFiltro = new System.Windows.Forms.Panel();
            this.lblFechaLabel   = new System.Windows.Forms.Label();
            this.dtpFecha        = new System.Windows.Forms.DateTimePicker();
            this.btnConsultar    = new System.Windows.Forms.Button();
            this.dgvCierre       = new System.Windows.Forms.DataGridView();
            this.pnlResumenCierre = new System.Windows.Forms.Panel();
            this.lblResumenCierre = new System.Windows.Forms.Label();

            // ── Tab 2: Prepago ────────────────────────────────────────────────
            this.tabPrepago      = new System.Windows.Forms.TabPage();
            this.dgvPrepago      = new System.Windows.Forms.DataGridView();
            this.pnlResumenPrepago = new System.Windows.Forms.Panel();
            this.lblResumenPrepago = new System.Windows.Forms.Label();

            // ── Tab 3: Tanque Lleno ───────────────────────────────────────────
            this.tabTanque       = new System.Windows.Forms.TabPage();
            this.dgvTanque       = new System.Windows.Forms.DataGridView();
            this.pnlResumenTanque = new System.Windows.Forms.Panel();
            this.lblResumenTanque = new System.Windows.Forms.Label();

            // ── Tab 4: Uso de Bombas ──────────────────────────────────────────
            this.tabBombas       = new System.Windows.Forms.TabPage();
            this.dgvBombas       = new System.Windows.Forms.DataGridView();
            this.pnlInfoBombas   = new System.Windows.Forms.Panel();
            this.lblMasUsada     = new System.Windows.Forms.Label();
            this.lblMenosUsada   = new System.Windows.Forms.Label();

            // ── Footer ────────────────────────────────────────────────────────
            this.pnlFooter       = new System.Windows.Forms.Panel();
            this.btnCerrar       = new System.Windows.Forms.Button();

            this.pnlHeader.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabCierre.SuspendLayout();
            this.pnlCierreFiltro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCierre)).BeginInit();
            this.pnlResumenCierre.SuspendLayout();
            this.tabPrepago.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrepago)).BeginInit();
            this.pnlResumenPrepago.SuspendLayout();
            this.tabTanque.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTanque)).BeginInit();
            this.pnlResumenTanque.SuspendLayout();
            this.tabBombas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBombas)).BeginInit();
            this.pnlInfoBombas.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            // ── pnlHeader ─────────────────────────────────────────────────────
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(25, 35, 90);
            this.pnlHeader.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height    = 58;
            this.pnlHeader.Controls.Add(this.lblTitulo);

            this.lblTitulo.Text      = "GASOLINERA  —  Estadísticas y Reportes";
            this.lblTitulo.Font      = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ── tabControl ────────────────────────────────────────────────────
            this.tabControl.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.tabControl.Padding   = new System.Drawing.Point(16, 6);
            this.tabControl.TabPages.AddRange(new System.Windows.Forms.TabPage[] {
                this.tabCierre, this.tabPrepago, this.tabTanque, this.tabBombas
            });

            // ════════════════════════════════════════════════════════════════
            // TAB 1 — Cierre de Caja Diario
            // ════════════════════════════════════════════════════════════════
            this.tabCierre.Text        = "  Cierre de Caja  ";
            this.tabCierre.BackColor   = System.Drawing.Color.FromArgb(245, 247, 255);
            this.tabCierre.Padding     = new System.Windows.Forms.Padding(8);
            this.tabCierre.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.dgvCierre, this.pnlCierreFiltro, this.pnlResumenCierre
            });

            // Panel filtro (arriba)
            this.pnlCierreFiltro.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlCierreFiltro.Height    = 52;
            this.pnlCierreFiltro.BackColor = System.Drawing.Color.FromArgb(235, 238, 248);
            this.pnlCierreFiltro.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblFechaLabel, this.dtpFecha, this.btnConsultar
            });

            this.lblFechaLabel.Text      = "Seleccionar fecha:";
            this.lblFechaLabel.Font      = new System.Drawing.Font("Segoe UI", 9.5f);
            this.lblFechaLabel.Location  = new System.Drawing.Point(12, 16);
            this.lblFechaLabel.AutoSize  = true;

            this.dtpFecha.Format   = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(148, 12);
            this.dtpFecha.Size     = new System.Drawing.Size(130, 26);
            this.dtpFecha.Font     = new System.Drawing.Font("Segoe UI", 9.5f);

            this.btnConsultar.Text           = "Consultar";
            this.btnConsultar.Location       = new System.Drawing.Point(292, 10);
            this.btnConsultar.Size           = new System.Drawing.Size(100, 30);
            this.btnConsultar.Font           = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.btnConsultar.BackColor      = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnConsultar.ForeColor      = System.Drawing.Color.White;
            this.btnConsultar.FlatStyle      = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsultar.FlatAppearance.BorderSize = 0;
            this.btnConsultar.Cursor         = System.Windows.Forms.Cursors.Hand;
            this.btnConsultar.Click         += new System.EventHandler(this.btnConsultar_Click);

            // DataGridView
            this.dgvCierre.Dock                  = System.Windows.Forms.DockStyle.Fill;
            this.dgvCierre.ReadOnly               = true;
            this.dgvCierre.AllowUserToAddRows     = false;
            this.dgvCierre.AllowUserToDeleteRows  = false;
            this.dgvCierre.SelectionMode          = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCierre.AutoSizeColumnsMode    = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCierre.RowHeadersVisible      = false;
            this.dgvCierre.BackgroundColor        = System.Drawing.Color.White;
            this.dgvCierre.BorderStyle            = System.Windows.Forms.BorderStyle.None;
            this.dgvCierre.Font                   = new System.Drawing.Font("Segoe UI", 9f);
            this.dgvCierre.ColumnHeadersDefaultCellStyle.Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.dgvCierre.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(25, 35, 90);
            this.dgvCierre.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvCierre.EnableHeadersVisualStyles               = false;
            this.dgvCierre.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 244, 255);
            this.dgvCierre.ColumnHeadersHeight    = 32;

            // Panel resumen (abajo)
            this.pnlResumenCierre.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.pnlResumenCierre.Height    = 44;
            this.pnlResumenCierre.BackColor = System.Drawing.Color.FromArgb(25, 35, 90);
            this.pnlResumenCierre.Controls.Add(this.lblResumenCierre);

            this.lblResumenCierre.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblResumenCierre.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.lblResumenCierre.ForeColor = System.Drawing.Color.White;
            this.lblResumenCierre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblResumenCierre.Text      = "Seleccione una fecha y presione Consultar";

            // ════════════════════════════════════════════════════════════════
            // TAB 2 — Informe Prepago
            // ════════════════════════════════════════════════════════════════
            this.tabPrepago.Text      = "  Informe Prepago  ";
            this.tabPrepago.BackColor = System.Drawing.Color.FromArgb(245, 247, 255);
            this.tabPrepago.Padding   = new System.Windows.Forms.Padding(8);
            this.tabPrepago.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.dgvPrepago, this.pnlResumenPrepago
            });

            this.dgvPrepago.Dock                  = System.Windows.Forms.DockStyle.Fill;
            this.dgvPrepago.ReadOnly               = true;
            this.dgvPrepago.AllowUserToAddRows     = false;
            this.dgvPrepago.AllowUserToDeleteRows  = false;
            this.dgvPrepago.SelectionMode          = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrepago.AutoSizeColumnsMode    = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPrepago.RowHeadersVisible      = false;
            this.dgvPrepago.BackgroundColor        = System.Drawing.Color.White;
            this.dgvPrepago.BorderStyle            = System.Windows.Forms.BorderStyle.None;
            this.dgvPrepago.Font                   = new System.Drawing.Font("Segoe UI", 9f);
            this.dgvPrepago.ColumnHeadersDefaultCellStyle.Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.dgvPrepago.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(200, 90, 0);
            this.dgvPrepago.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvPrepago.EnableHeadersVisualStyles               = false;
            this.dgvPrepago.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(255, 245, 230);
            this.dgvPrepago.ColumnHeadersHeight    = 32;

            this.pnlResumenPrepago.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.pnlResumenPrepago.Height    = 44;
            this.pnlResumenPrepago.BackColor = System.Drawing.Color.FromArgb(200, 90, 0);
            this.pnlResumenPrepago.Controls.Add(this.lblResumenPrepago);

            this.lblResumenPrepago.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblResumenPrepago.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.lblResumenPrepago.ForeColor = System.Drawing.Color.White;
            this.lblResumenPrepago.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblResumenPrepago.Text      = "";

            // ════════════════════════════════════════════════════════════════
            // TAB 3 — Informe Tanque Lleno
            // ════════════════════════════════════════════════════════════════
            this.tabTanque.Text      = "  Informe Tanque Lleno  ";
            this.tabTanque.BackColor = System.Drawing.Color.FromArgb(245, 247, 255);
            this.tabTanque.Padding   = new System.Windows.Forms.Padding(8);
            this.tabTanque.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.dgvTanque, this.pnlResumenTanque
            });

            this.dgvTanque.Dock                  = System.Windows.Forms.DockStyle.Fill;
            this.dgvTanque.ReadOnly               = true;
            this.dgvTanque.AllowUserToAddRows     = false;
            this.dgvTanque.AllowUserToDeleteRows  = false;
            this.dgvTanque.SelectionMode          = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTanque.AutoSizeColumnsMode    = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTanque.RowHeadersVisible      = false;
            this.dgvTanque.BackgroundColor        = System.Drawing.Color.White;
            this.dgvTanque.BorderStyle            = System.Windows.Forms.BorderStyle.None;
            this.dgvTanque.Font                   = new System.Drawing.Font("Segoe UI", 9f);
            this.dgvTanque.ColumnHeadersDefaultCellStyle.Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.dgvTanque.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(30, 100, 180);
            this.dgvTanque.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvTanque.EnableHeadersVisualStyles               = false;
            this.dgvTanque.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(230, 240, 255);
            this.dgvTanque.ColumnHeadersHeight    = 32;

            this.pnlResumenTanque.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.pnlResumenTanque.Height    = 44;
            this.pnlResumenTanque.BackColor = System.Drawing.Color.FromArgb(30, 100, 180);
            this.pnlResumenTanque.Controls.Add(this.lblResumenTanque);

            this.lblResumenTanque.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblResumenTanque.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.lblResumenTanque.ForeColor = System.Drawing.Color.White;
            this.lblResumenTanque.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblResumenTanque.Text      = "";

            // ════════════════════════════════════════════════════════════════
            // TAB 4 — Uso de Bombas
            // ════════════════════════════════════════════════════════════════
            this.tabBombas.Text      = "  Uso de Bombas  ";
            this.tabBombas.BackColor = System.Drawing.Color.FromArgb(245, 247, 255);
            this.tabBombas.Padding   = new System.Windows.Forms.Padding(8);
            this.tabBombas.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.dgvBombas, this.pnlInfoBombas
            });

            this.dgvBombas.Dock                  = System.Windows.Forms.DockStyle.Fill;
            this.dgvBombas.ReadOnly               = true;
            this.dgvBombas.AllowUserToAddRows     = false;
            this.dgvBombas.AllowUserToDeleteRows  = false;
            this.dgvBombas.SelectionMode          = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBombas.AutoSizeColumnsMode    = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBombas.RowHeadersVisible      = false;
            this.dgvBombas.BackgroundColor        = System.Drawing.Color.White;
            this.dgvBombas.BorderStyle            = System.Windows.Forms.BorderStyle.None;
            this.dgvBombas.Font                   = new System.Drawing.Font("Segoe UI", 9f);
            this.dgvBombas.ColumnHeadersDefaultCellStyle.Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.dgvBombas.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(60, 60, 90);
            this.dgvBombas.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvBombas.EnableHeadersVisualStyles               = false;
            this.dgvBombas.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 240, 248);
            this.dgvBombas.ColumnHeadersHeight    = 32;

            this.pnlInfoBombas.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.pnlInfoBombas.Height    = 64;
            this.pnlInfoBombas.BackColor = System.Drawing.Color.FromArgb(60, 60, 90);
            this.pnlInfoBombas.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblMasUsada, this.lblMenosUsada
            });

            this.lblMasUsada.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.lblMasUsada.ForeColor = System.Drawing.Color.FromArgb(100, 230, 130);
            this.lblMasUsada.Location  = new System.Drawing.Point(16, 10);
            this.lblMasUsada.AutoSize  = true;
            this.lblMasUsada.Text      = "";

            this.lblMenosUsada.Font      = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.lblMenosUsada.ForeColor = System.Drawing.Color.FromArgb(255, 180, 80);
            this.lblMenosUsada.Location  = new System.Drawing.Point(16, 36);
            this.lblMenosUsada.AutoSize  = true;
            this.lblMenosUsada.Text      = "";

            // ── pnlFooter ─────────────────────────────────────────────────────
            this.pnlFooter.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Height    = 52;
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(45, 48, 65);
            this.pnlFooter.Controls.Add(this.btnCerrar);

            this.btnCerrar.Text           = "Cerrar";
            this.btnCerrar.Size           = new System.Drawing.Size(110, 34);
            this.btnCerrar.Anchor         = System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
            this.btnCerrar.Location       = new System.Drawing.Point(820, 9);
            this.btnCerrar.Font           = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.btnCerrar.BackColor      = System.Drawing.Color.FromArgb(100, 105, 120);
            this.btnCerrar.ForeColor      = System.Drawing.Color.White;
            this.btnCerrar.FlatStyle      = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrar.FlatAppearance.BorderSize = 0;
            this.btnCerrar.Cursor         = System.Windows.Forms.Cursors.Hand;
            this.btnCerrar.Click         += new System.EventHandler(this.btnCerrar_Click);

            // ── FormEstadisticas ──────────────────────────────────────────────
            this.ClientSize    = new System.Drawing.Size(960, 640);
            this.MinimumSize   = new System.Drawing.Size(960, 640);
            this.Text          = "Gasolinera - Estadísticas y Reportes";
            this.Name          = "FormEstadisticas";
            this.Font          = new System.Drawing.Font("Segoe UI", 9f);
            this.BackColor     = System.Drawing.Color.FromArgb(235, 238, 248);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Load         += new System.EventHandler(this.FormEstadisticas_Load);

            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);

            this.pnlHeader.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabCierre.ResumeLayout(false);
            this.pnlCierreFiltro.ResumeLayout(false);
            this.pnlCierreFiltro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCierre)).EndInit();
            this.pnlResumenCierre.ResumeLayout(false);
            this.tabPrepago.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrepago)).EndInit();
            this.pnlResumenPrepago.ResumeLayout(false);
            this.tabTanque.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTanque)).EndInit();
            this.pnlResumenTanque.ResumeLayout(false);
            this.tabBombas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBombas)).EndInit();
            this.pnlInfoBombas.ResumeLayout(false);
            this.pnlInfoBombas.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        // ── Declaraciones de controles ────────────────────────────────────────
        private System.Windows.Forms.Panel             pnlHeader;
        private System.Windows.Forms.Label             lblTitulo;
        private System.Windows.Forms.TabControl        tabControl;

        // Tab Cierre de Caja
        private System.Windows.Forms.TabPage           tabCierre;
        private System.Windows.Forms.Panel             pnlCierreFiltro;
        private System.Windows.Forms.Label             lblFechaLabel;
        private System.Windows.Forms.DateTimePicker    dtpFecha;
        private System.Windows.Forms.Button            btnConsultar;
        private System.Windows.Forms.DataGridView      dgvCierre;
        private System.Windows.Forms.Panel             pnlResumenCierre;
        private System.Windows.Forms.Label             lblResumenCierre;

        // Tab Prepago
        private System.Windows.Forms.TabPage           tabPrepago;
        private System.Windows.Forms.DataGridView      dgvPrepago;
        private System.Windows.Forms.Panel             pnlResumenPrepago;
        private System.Windows.Forms.Label             lblResumenPrepago;

        // Tab Tanque Lleno
        private System.Windows.Forms.TabPage           tabTanque;
        private System.Windows.Forms.DataGridView      dgvTanque;
        private System.Windows.Forms.Panel             pnlResumenTanque;
        private System.Windows.Forms.Label             lblResumenTanque;

        // Tab Bombas
        private System.Windows.Forms.TabPage           tabBombas;
        private System.Windows.Forms.DataGridView      dgvBombas;
        private System.Windows.Forms.Panel             pnlInfoBombas;
        private System.Windows.Forms.Label             lblMasUsada;
        private System.Windows.Forms.Label             lblMenosUsada;

        // Footer
        private System.Windows.Forms.Panel             pnlFooter;
        private System.Windows.Forms.Button            btnCerrar;
    }
}
