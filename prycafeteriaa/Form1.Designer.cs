using System;

namespace prycafeteriaa
{
    partial class txtExtra
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>


        #endregion

        private System.Windows.Forms.RadioButton TxtCaliente;
        private System.Windows.Forms.RadioButton TxtFrio;
        private System.Windows.Forms.RadioButton TxtEnergetica;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label IblExtra;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.ListBox isbBebidas;
        private System.Windows.Forms.ComboBox cmbTamano;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtprecio;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label ibiCantidad;
        private System.Windows.Forms.Label ibiDescripcion;
        private System.Windows.Forms.Label label2;
        private void InitializeComponent()
        {
            this.TxtCaliente = new System.Windows.Forms.RadioButton();
            this.TxtFrio = new System.Windows.Forms.RadioButton();
            this.TxtEnergetica = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.IblExtra = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.isbBebidas = new System.Windows.Forms.ListBox();
            this.cmbTamano = new System.Windows.Forms.ComboBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtprecio = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.ibiCantidad = new System.Windows.Forms.Label();
            this.ibiDescripcion = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // TxtCaliente
            // 
            this.TxtCaliente.AutoSize = true;
            this.TxtCaliente.Location = new System.Drawing.Point(12, 67);
            this.TxtCaliente.Name = "TxtCaliente";
            this.TxtCaliente.Size = new System.Drawing.Size(93, 20);
            this.TxtCaliente.TabIndex = 0;
            this.TxtCaliente.TabStop = true;
            this.TxtCaliente.Text = "CALIENTE";
            this.TxtCaliente.UseVisualStyleBackColor = true;
            this.TxtCaliente.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // TxtFrio
            // 
            this.TxtFrio.AutoSize = true;
            this.TxtFrio.Location = new System.Drawing.Point(102, 67);
            this.TxtFrio.Name = "TxtFrio";
            this.TxtFrio.Size = new System.Drawing.Size(59, 20);
            this.TxtFrio.TabIndex = 1;
            this.TxtFrio.TabStop = true;
            this.TxtFrio.Text = "FRIO";
            this.TxtFrio.UseVisualStyleBackColor = true;
            // 
            // TxtEnergetica
            // 
            this.TxtEnergetica.AutoSize = true;
            this.TxtEnergetica.Location = new System.Drawing.Point(167, 67);
            this.TxtEnergetica.Name = "TxtEnergetica";
            this.TxtEnergetica.Size = new System.Drawing.Size(115, 20);
            this.TxtEnergetica.TabIndex = 2;
            this.TxtEnergetica.TabStop = true;
            this.TxtEnergetica.Text = "ENERGETICA";
            this.TxtEnergetica.UseVisualStyleBackColor = true;
            this.TxtEnergetica.CheckedChanged += new System.EventHandler(this.TxtEnergetica_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(69, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(160, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "REGISTRO DE BEBIDAS";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // IblExtra
            // 
            this.IblExtra.AutoSize = true;
            this.IblExtra.Location = new System.Drawing.Point(12, 258);
            this.IblExtra.Name = "IblExtra";
            this.IblExtra.Size = new System.Drawing.Size(111, 16);
            this.IblExtra.TabIndex = 4;
            this.IblExtra.Text = "TEMPERATURA";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 154);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "PRECIO";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 203);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "TAMANO";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(8, 106);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(66, 16);
            this.label5.TabIndex = 7;
            this.label5.Text = "NOMBRE";
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(15, 322);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(75, 23);
            this.btnAgregar.TabIndex = 8;
            this.btnAgregar.Text = "AGREGAR";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // isbBebidas
            // 
            this.isbBebidas.FormattingEnabled = true;
            this.isbBebidas.ItemHeight = 16;
            this.isbBebidas.Location = new System.Drawing.Point(323, 78);
            this.isbBebidas.Name = "isbBebidas";
            this.isbBebidas.Size = new System.Drawing.Size(294, 244);
            this.isbBebidas.TabIndex = 9;
            // 
            // cmbTamano
            // 
            this.cmbTamano.FormattingEnabled = true;
            this.cmbTamano.Location = new System.Drawing.Point(12, 222);
            this.cmbTamano.Name = "cmbTamano";
            this.cmbTamano.Size = new System.Drawing.Size(121, 24);
            this.cmbTamano.TabIndex = 10;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(11, 125);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(100, 22);
            this.txtNombre.TabIndex = 11;
            // 
            // txtprecio
            // 
            this.txtprecio.Location = new System.Drawing.Point(12, 178);
            this.txtprecio.Name = "txtprecio";
            this.txtprecio.Size = new System.Drawing.Size(100, 22);
            this.txtprecio.TabIndex = 12;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(15, 288);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(100, 22);
            this.textBox3.TabIndex = 13;
            // 
            // ibiCantidad
            // 
            this.ibiCantidad.AutoSize = true;
            this.ibiCantidad.Location = new System.Drawing.Point(364, 329);
            this.ibiCantidad.Name = "ibiCantidad";
            this.ibiCantidad.Size = new System.Drawing.Size(144, 16);
            this.ibiCantidad.TabIndex = 14;
            this.ibiCantidad.Text = "0 bebidas Registradas";
            // 
            // ibiDescripcion
            // 
            this.ibiDescripcion.AutoSize = true;
            this.ibiDescripcion.Location = new System.Drawing.Point(364, 375);
            this.ibiDescripcion.Name = "ibiDescripcion";
            this.ibiDescripcion.Size = new System.Drawing.Size(165, 16);
            this.ibiDescripcion.TabIndex = 15;
            this.ibiDescripcion.Text = "Descripcion de la bebidas";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(369, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(153, 16);
            this.label2.TabIndex = 16;
            this.label2.Text = "BEBIDAS AGREGADAS";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtExtra
            // 
            this.ClientSize = new System.Drawing.Size(672, 482);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.ibiDescripcion);
            this.Controls.Add(this.ibiCantidad);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.txtprecio);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.cmbTamano);
            this.Controls.Add(this.isbBebidas);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.IblExtra);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TxtEnergetica);
            this.Controls.Add(this.TxtFrio);
            this.Controls.Add(this.TxtCaliente);
            this.Name = "txtExtra";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

       
       
    }
}


