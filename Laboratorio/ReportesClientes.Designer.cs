namespace Laboratorio
{
    partial class ReportesClientes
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
            this.dtInicioVentas = new System.Windows.Forms.DateTimePicker();
            this.dtFinVentas = new System.Windows.Forms.DateTimePicker();
            this.cmbCliente = new System.Windows.Forms.ComboBox();
            this.cmbProducto = new System.Windows.Forms.ComboBox();
            this.btnBuscarVentas = new System.Windows.Forms.Button();
            this.dgvVentas = new System.Windows.Forms.DataGridView();
            this.lblTotalIngresos = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnProductosVendidos = new System.Windows.Forms.Button();
            this.dgvProductosVendidos = new System.Windows.Forms.DataGridView();
            this.dgvIngresosAgrupados = new System.Windows.Forms.DataGridView();
            this.dgvFacturas = new System.Windows.Forms.DataGridView();
            this.btnIngresosAgrupados = new System.Windows.Forms.Button();
            this.cmbAgrupacion = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnFacturasEmitidas = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnVolver = new System.Windows.Forms.Button();
            this.btnProductosMasVendidos = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductosVendidos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIngresosAgrupados)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacturas)).BeginInit();
            this.SuspendLayout();
            // 
            // dtInicioVentas
            // 
            this.dtInicioVentas.Location = new System.Drawing.Point(57, 27);
            this.dtInicioVentas.Name = "dtInicioVentas";
            this.dtInicioVentas.Size = new System.Drawing.Size(272, 22);
            this.dtInicioVentas.TabIndex = 0;
            // 
            // dtFinVentas
            // 
            this.dtFinVentas.Location = new System.Drawing.Point(57, 75);
            this.dtFinVentas.Name = "dtFinVentas";
            this.dtFinVentas.Size = new System.Drawing.Size(272, 22);
            this.dtFinVentas.TabIndex = 1;
            // 
            // cmbCliente
            // 
            this.cmbCliente.FormattingEnabled = true;
            this.cmbCliente.Location = new System.Drawing.Point(57, 133);
            this.cmbCliente.Name = "cmbCliente";
            this.cmbCliente.Size = new System.Drawing.Size(272, 24);
            this.cmbCliente.TabIndex = 2;
            // 
            // cmbProducto
            // 
            this.cmbProducto.FormattingEnabled = true;
            this.cmbProducto.Location = new System.Drawing.Point(57, 190);
            this.cmbProducto.Name = "cmbProducto";
            this.cmbProducto.Size = new System.Drawing.Size(272, 24);
            this.cmbProducto.TabIndex = 3;
            // 
            // btnBuscarVentas
            // 
            this.btnBuscarVentas.Location = new System.Drawing.Point(57, 244);
            this.btnBuscarVentas.Name = "btnBuscarVentas";
            this.btnBuscarVentas.Size = new System.Drawing.Size(141, 37);
            this.btnBuscarVentas.TabIndex = 4;
            this.btnBuscarVentas.Text = "Buscar Ventas";
            this.btnBuscarVentas.UseVisualStyleBackColor = true;
            this.btnBuscarVentas.Click += new System.EventHandler(this.btnBuscarVentas_Click);
            // 
            // dgvVentas
            // 
            this.dgvVentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVentas.Location = new System.Drawing.Point(712, 12);
            this.dgvVentas.Name = "dgvVentas";
            this.dgvVentas.RowHeadersWidth = 51;
            this.dgvVentas.RowTemplate.Height = 24;
            this.dgvVentas.Size = new System.Drawing.Size(566, 116);
            this.dgvVentas.TabIndex = 5;
            // 
            // lblTotalIngresos
            // 
            this.lblTotalIngresos.AutoSize = true;
            this.lblTotalIngresos.Location = new System.Drawing.Point(487, 27);
            this.lblTotalIngresos.Name = "lblTotalIngresos";
            this.lblTotalIngresos.Size = new System.Drawing.Size(93, 16);
            this.lblTotalIngresos.TabIndex = 6;
            this.lblTotalIngresos.Text = "Total Ingresos";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(351, 141);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 16);
            this.label2.TabIndex = 7;
            this.label2.Text = "Cliente";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(351, 198);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "Producto";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(351, 81);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(25, 16);
            this.label4.TabIndex = 9;
            this.label4.Text = "Fin";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(351, 32);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(38, 16);
            this.label5.TabIndex = 10;
            this.label5.Text = "Inicio";
            // 
            // btnProductosVendidos
            // 
            this.btnProductosVendidos.Location = new System.Drawing.Point(204, 244);
            this.btnProductosVendidos.Name = "btnProductosVendidos";
            this.btnProductosVendidos.Size = new System.Drawing.Size(141, 37);
            this.btnProductosVendidos.TabIndex = 11;
            this.btnProductosVendidos.Text = "Productos Vendidos";
            this.btnProductosVendidos.UseVisualStyleBackColor = true;
            this.btnProductosVendidos.Click += new System.EventHandler(this.btnProductosVendidos_Click);
            // 
            // dgvProductosVendidos
            // 
            this.dgvProductosVendidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductosVendidos.Location = new System.Drawing.Point(712, 141);
            this.dgvProductosVendidos.Name = "dgvProductosVendidos";
            this.dgvProductosVendidos.RowHeadersWidth = 51;
            this.dgvProductosVendidos.RowTemplate.Height = 24;
            this.dgvProductosVendidos.Size = new System.Drawing.Size(566, 116);
            this.dgvProductosVendidos.TabIndex = 12;
            // 
            // dgvIngresosAgrupados
            // 
            this.dgvIngresosAgrupados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIngresosAgrupados.Location = new System.Drawing.Point(712, 275);
            this.dgvIngresosAgrupados.Name = "dgvIngresosAgrupados";
            this.dgvIngresosAgrupados.RowHeadersWidth = 51;
            this.dgvIngresosAgrupados.RowTemplate.Height = 24;
            this.dgvIngresosAgrupados.Size = new System.Drawing.Size(566, 116);
            this.dgvIngresosAgrupados.TabIndex = 13;
            // 
            // dgvFacturas
            // 
            this.dgvFacturas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFacturas.Location = new System.Drawing.Point(712, 410);
            this.dgvFacturas.Name = "dgvFacturas";
            this.dgvFacturas.RowHeadersWidth = 51;
            this.dgvFacturas.RowTemplate.Height = 24;
            this.dgvFacturas.Size = new System.Drawing.Size(566, 116);
            this.dgvFacturas.TabIndex = 14;
            // 
            // btnIngresosAgrupados
            // 
            this.btnIngresosAgrupados.Location = new System.Drawing.Point(57, 354);
            this.btnIngresosAgrupados.Name = "btnIngresosAgrupados";
            this.btnIngresosAgrupados.Size = new System.Drawing.Size(141, 37);
            this.btnIngresosAgrupados.TabIndex = 15;
            this.btnIngresosAgrupados.Text = "Ingresos Agrupados";
            this.btnIngresosAgrupados.UseVisualStyleBackColor = true;
            this.btnIngresosAgrupados.Click += new System.EventHandler(this.btnIngresosAgrupados_Click);
            // 
            // cmbAgrupacion
            // 
            this.cmbAgrupacion.FormattingEnabled = true;
            this.cmbAgrupacion.Location = new System.Drawing.Point(57, 312);
            this.cmbAgrupacion.Name = "cmbAgrupacion";
            this.cmbAgrupacion.Size = new System.Drawing.Size(272, 24);
            this.cmbAgrupacion.TabIndex = 16;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(351, 320);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 16);
            this.label1.TabIndex = 17;
            this.label1.Text = "Agrupacion";
            // 
            // btnFacturasEmitidas
            // 
            this.btnFacturasEmitidas.Location = new System.Drawing.Point(57, 453);
            this.btnFacturasEmitidas.Name = "btnFacturasEmitidas";
            this.btnFacturasEmitidas.Size = new System.Drawing.Size(141, 37);
            this.btnFacturasEmitidas.TabIndex = 18;
            this.btnFacturasEmitidas.Text = "Facturas Emitidas";
            this.btnFacturasEmitidas.UseVisualStyleBackColor = true;
            this.btnFacturasEmitidas.Click += new System.EventHandler(this.btnFacturasEmitidas_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(552, 190);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(129, 16);
            this.label6.TabIndex = 19;
            this.label6.Text = "Productos Vendidos";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(552, 320);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(129, 16);
            this.label7.TabIndex = 20;
            this.label7.Text = "Ingresos Agrupados";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(567, 463);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(114, 16);
            this.label8.TabIndex = 21;
            this.label8.Text = "Facturas Emitidas";
            // 
            // btnVolver
            // 
            this.btnVolver.Location = new System.Drawing.Point(57, 507);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(141, 29);
            this.btnVolver.TabIndex = 22;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = true;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            // 
            // btnProductosMasVendidos
            // 
            this.btnProductosMasVendidos.Location = new System.Drawing.Point(354, 244);
            this.btnProductosMasVendidos.Name = "btnProductosMasVendidos";
            this.btnProductosMasVendidos.Size = new System.Drawing.Size(197, 37);
            this.btnProductosMasVendidos.TabIndex = 23;
            this.btnProductosMasVendidos.Text = "Productos Mas Vendidos";
            this.btnProductosMasVendidos.UseVisualStyleBackColor = true;
            this.btnProductosMasVendidos.Click += new System.EventHandler(this.btnProductosMasVendidos_Click);
            // 
            // ReportesClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1303, 570);
            this.Controls.Add(this.btnProductosMasVendidos);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnFacturasEmitidas);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbAgrupacion);
            this.Controls.Add(this.btnIngresosAgrupados);
            this.Controls.Add(this.dgvFacturas);
            this.Controls.Add(this.dgvIngresosAgrupados);
            this.Controls.Add(this.dgvProductosVendidos);
            this.Controls.Add(this.btnProductosVendidos);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblTotalIngresos);
            this.Controls.Add(this.dgvVentas);
            this.Controls.Add(this.btnBuscarVentas);
            this.Controls.Add(this.cmbProducto);
            this.Controls.Add(this.cmbCliente);
            this.Controls.Add(this.dtFinVentas);
            this.Controls.Add(this.dtInicioVentas);
            this.Name = "ReportesClientes";
            this.Text = "ReportesClientes";
            this.Load += new System.EventHandler(this.ReportesClientes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductosVendidos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIngresosAgrupados)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFacturas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtInicioVentas;
        private System.Windows.Forms.DateTimePicker dtFinVentas;
        private System.Windows.Forms.ComboBox cmbCliente;
        private System.Windows.Forms.ComboBox cmbProducto;
        private System.Windows.Forms.Button btnBuscarVentas;
        private System.Windows.Forms.DataGridView dgvVentas;
        private System.Windows.Forms.Label lblTotalIngresos;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnProductosVendidos;
        private System.Windows.Forms.DataGridView dgvProductosVendidos;
        private System.Windows.Forms.DataGridView dgvIngresosAgrupados;
        private System.Windows.Forms.DataGridView dgvFacturas;
        private System.Windows.Forms.Button btnIngresosAgrupados;
        private System.Windows.Forms.ComboBox cmbAgrupacion;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnFacturasEmitidas;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.Button btnProductosMasVendidos;
    }
}