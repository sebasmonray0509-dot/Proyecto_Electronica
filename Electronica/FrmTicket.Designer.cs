namespace Electronica
{
    partial class FrmTicket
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
            label1 = new Label();
            panelFactura = new Panel();
            dgvFactura = new DataGridView();
            colProducto = new DataGridViewTextBoxColumn();
            colCantidad = new DataGridViewTextBoxColumn();
            colPrecio = new DataGridViewTextBoxColumn();
            label2 = new Label();
            lblFecha = new Label();
            label3 = new Label();
            label4 = new Label();
            lblTotal = new Label();
            btnRegresar = new Button();
            btnFinalizar = new Button();
            btnQuitar = new Button();
            panelFactura.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFactura).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sans Serif Collection", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(139, 28);
            label1.Name = "label1";
            label1.Size = new Size(387, 59);
            label1.TabIndex = 0;
            label1.Text = "Factura de Compra";
            // 
            // panelFactura
            // 
            panelFactura.Controls.Add(lblTotal);
            panelFactura.Controls.Add(dgvFactura);
            panelFactura.Location = new Point(62, 128);
            panelFactura.Name = "panelFactura";
            panelFactura.Size = new Size(557, 313);
            panelFactura.TabIndex = 1;
            // 
            // dgvFactura
            // 
            dgvFactura.AllowUserToAddRows = false;
            dgvFactura.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFactura.BackgroundColor = SystemColors.GradientActiveCaption;
            dgvFactura.BorderStyle = BorderStyle.None;
            dgvFactura.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvFactura.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvFactura.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFactura.Columns.AddRange(new DataGridViewColumn[] { colProducto, colCantidad, colPrecio });
            dgvFactura.Location = new Point(20, 14);
            dgvFactura.Name = "dgvFactura";
            dgvFactura.ReadOnly = true;
            dgvFactura.RowHeadersVisible = false;
            dgvFactura.Size = new Size(517, 297);
            dgvFactura.TabIndex = 0;
            // 
            // colProducto
            // 
            colProducto.HeaderText = "Producto";
            colProducto.Name = "colProducto";
            colProducto.ReadOnly = true;
            // 
            // colCantidad
            // 
            colCantidad.HeaderText = "Cantidad";
            colCantidad.Name = "colCantidad";
            colCantidad.ReadOnly = true;
            // 
            // colPrecio
            // 
            colPrecio.HeaderText = "Precio";
            colPrecio.Name = "colPrecio";
            colPrecio.ReadOnly = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(62, 102);
            label2.Name = "label2";
            label2.Size = new Size(47, 15);
            label2.TabIndex = 2;
            label2.Text = "Cliente:";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(428, 102);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(41, 15);
            lblFecha.TabIndex = 4;
            lblFecha.Text = "Fecha:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(115, 102);
            label3.Name = "label3";
            label3.Size = new Size(115, 15);
            label3.TabIndex = 5;
            label3.Text = "Seleccion de usuario";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(477, 104);
            label4.Name = "label4";
            label4.Size = new Size(74, 15);
            label4.TabIndex = 6;
            label4.Text = "fecha del dia";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(371, 358);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(32, 15);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "Total";
            // 
            // btnRegresar
            // 
            btnRegresar.Location = new Point(63, 453);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(75, 23);
            btnRegresar.TabIndex = 7;
            btnRegresar.Text = "Volver";
            btnRegresar.UseVisualStyleBackColor = true;
            // 
            // btnFinalizar
            // 
            btnFinalizar.Location = new Point(462, 476);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.Size = new Size(155, 23);
            btnFinalizar.TabIndex = 8;
            btnFinalizar.Text = "FINALIZAR COMPRA";
            btnFinalizar.UseVisualStyleBackColor = true;
            // 
            // btnQuitar
            // 
            btnQuitar.Location = new Point(462, 449);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(154, 23);
            btnQuitar.TabIndex = 9;
            btnQuitar.Text = "QUITAR PRODUCTO";
            btnQuitar.UseVisualStyleBackColor = true;
            // 
            // FrmTicket
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(696, 532);
            Controls.Add(btnQuitar);
            Controls.Add(btnFinalizar);
            Controls.Add(btnRegresar);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(lblFecha);
            Controls.Add(label2);
            Controls.Add(panelFactura);
            Controls.Add(label1);
            Name = "FrmTicket";
            Text = "FrmTicket";
            panelFactura.ResumeLayout(false);
            panelFactura.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFactura).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panelFactura;
        private DataGridView dgvFactura;
        private Label label2;
        private Label lblFecha;
        private DataGridViewTextBoxColumn colProducto;
        private DataGridViewTextBoxColumn colCantidad;
        private DataGridViewTextBoxColumn colPrecio;
        private Label label3;
        private Label label4;
        private Label lblTotal;
        private Button btnRegresar;
        private Button btnFinalizar;
        private Button btnQuitar;
    }
}