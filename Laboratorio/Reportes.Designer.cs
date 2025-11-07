namespace Laboratorio
{
    partial class Reportes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbProveedor = new System.Windows.Forms.ComboBox();
            this.dtInicio = new System.Windows.Forms.DateTimePicker();
            this.dtFin = new System.Windows.Forms.DateTimePicker();
            this.btnBuscarCompras = new System.Windows.Forms.Button();
            this.dgvCompras = new System.Windows.Forms.DataGridView();
            this.btnStockBajo = new System.Windows.Forms.Button();
            this.dgvStockBajo = new System.Windows.Forms.DataGridView();
            this.btnSinExistencia = new System.Windows.Forms.Button();
            this.dgvSinExistencia = new System.Windows.Forms.DataGridView();
            this.btnVolver = new System.Windows.Forms.Button();
            this.btnReportesClientes = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompras)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockBajo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinExistencia)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbProveedor
            // 
            this.cmbProveedor.FormattingEnabled = true;
            this.cmbProveedor.Location = new System.Drawing.Point(68, 65);
            this.cmbProveedor.Name = "cmbProveedor";
            this.cmbProveedor.Size = new System.Drawing.Size(121, 24);
            this.cmbProveedor.TabIndex = 0;
            // 
            // dtInicio
            // 
            this.dtInicio.Location = new System.Drawing.Point(68, 129);
            this.dtInicio.Name = "dtInicio";
            this.dtInicio.Size = new System.Drawing.Size(270, 22);
            this.dtInicio.TabIndex = 1;
            // 
            // dtFin
            // 
            this.dtFin.Location = new System.Drawing.Point(68, 173);
            this.dtFin.Name = "dtFin";
            this.dtFin.Size = new System.Drawing.Size(270, 22);
            this.dtFin.TabIndex = 2;
            // 
            // btnBuscarCompras
            // 
            this.btnBuscarCompras.Location = new System.Drawing.Point(403, 65);
            this.btnBuscarCompras.Name = "btnBuscarCompras";
            this.btnBuscarCompras.Size = new System.Drawing.Size(139, 34);
            this.btnBuscarCompras.TabIndex = 3;
            this.btnBuscarCompras.Text = "Buscar Compras";
            this.btnBuscarCompras.UseVisualStyleBackColor = true;
            this.btnBuscarCompras.Click += new System.EventHandler(this.btnBuscarCompras_Click);
            // 
            // dgvCompras
            // 
            this.dgvCompras.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCompras.Location = new System.Drawing.Point(642, 12);
            this.dgvCompras.Name = "dgvCompras";
            this.dgvCompras.RowHeadersWidth = 51;
            this.dgvCompras.RowTemplate.Height = 24;
            this.dgvCompras.Size = new System.Drawing.Size(612, 139);
            this.dgvCompras.TabIndex = 4;
            // 
            // btnStockBajo
            // 
            this.btnStockBajo.Location = new System.Drawing.Point(403, 237);
            this.btnStockBajo.Name = "btnStockBajo";
            this.btnStockBajo.Size = new System.Drawing.Size(139, 34);
            this.btnStockBajo.TabIndex = 5;
            this.btnStockBajo.Text = "Stock Bajo";
            this.btnStockBajo.UseVisualStyleBackColor = true;
            this.btnStockBajo.Click += new System.EventHandler(this.btnStockBajo_Click);
            // 
            // dgvStockBajo
            // 
            this.dgvStockBajo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStockBajo.Location = new System.Drawing.Point(642, 173);
            this.dgvStockBajo.Name = "dgvStockBajo";
            this.dgvStockBajo.RowHeadersWidth = 51;
            this.dgvStockBajo.RowTemplate.Height = 24;
            this.dgvStockBajo.Size = new System.Drawing.Size(612, 149);
            this.dgvStockBajo.TabIndex = 6;
            // 
            // btnSinExistencia
            // 
            this.btnSinExistencia.Location = new System.Drawing.Point(403, 410);
            this.btnSinExistencia.Name = "btnSinExistencia";
            this.btnSinExistencia.Size = new System.Drawing.Size(139, 34);
            this.btnSinExistencia.TabIndex = 7;
            this.btnSinExistencia.Text = "Sin existencia";
            this.btnSinExistencia.UseVisualStyleBackColor = true;
            this.btnSinExistencia.Click += new System.EventHandler(this.btnSinExistencia_Click);
            // 
            // dgvSinExistencia
            // 
            this.dgvSinExistencia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSinExistencia.Location = new System.Drawing.Point(642, 340);
            this.dgvSinExistencia.Name = "dgvSinExistencia";
            this.dgvSinExistencia.RowHeadersWidth = 51;
            this.dgvSinExistencia.RowTemplate.Height = 24;
            this.dgvSinExistencia.Size = new System.Drawing.Size(612, 156);
            this.dgvSinExistencia.TabIndex = 8;
            // 
            // btnVolver
            // 
            this.btnVolver.Location = new System.Drawing.Point(35, 480);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(139, 34);
            this.btnVolver.TabIndex = 9;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = true;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // btnReportesClientes
            // 
            this.btnReportesClientes.Location = new System.Drawing.Point(35, 429);
            this.btnReportesClientes.Name = "btnReportesClientes";
            this.btnReportesClientes.Size = new System.Drawing.Size(139, 34);
            this.btnReportesClientes.TabIndex = 10;
            this.btnReportesClientes.Text = "Reportes Clientes";
            this.btnReportesClientes.UseVisualStyleBackColor = true;
            this.btnReportesClientes.Click += new System.EventHandler(this.btnReportesClientes_Click);
            // 
            // Reportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1285, 536);
            this.Controls.Add(this.btnReportesClientes);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.dgvSinExistencia);
            this.Controls.Add(this.btnSinExistencia);
            this.Controls.Add(this.dgvStockBajo);
            this.Controls.Add(this.btnStockBajo);
            this.Controls.Add(this.dgvCompras);
            this.Controls.Add(this.btnBuscarCompras);
            this.Controls.Add(this.dtFin);
            this.Controls.Add(this.dtInicio);
            this.Controls.Add(this.cmbProveedor);
            this.Name = "Reportes";
            this.Text = "Reportes";
            this.Load += new System.EventHandler(this.Reportes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompras)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockBajo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinExistencia)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbProveedor;
        private System.Windows.Forms.DateTimePicker dtInicio;
        private System.Windows.Forms.DateTimePicker dtFin;
        private System.Windows.Forms.Button btnBuscarCompras;
        private System.Windows.Forms.DataGridView dgvCompras;
        private System.Windows.Forms.Button btnStockBajo;
        private System.Windows.Forms.DataGridView dgvStockBajo;
        private System.Windows.Forms.Button btnSinExistencia;
        private System.Windows.Forms.DataGridView dgvSinExistencia;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.Button btnReportesClientes;
    }
}