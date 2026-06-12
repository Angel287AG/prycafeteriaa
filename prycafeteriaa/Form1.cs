using System;
using System.Collections.Generic;
using System.Windows.Forms;
using prybebidafria; // Conectamos con el contenedor de tus clases

namespace prycafeteriaa
{
    public partial class txtExtra : Form
    {
        // DECLARACIÓN DE LA LISTA GLOBAL
        private List<bebidas> bebidas;

        public txtExtra()
        {
            InitializeComponent();
            // INICIALIZACIÓN DE LA LISTA
            bebidas = new List<bebidas>();
        }

        // --- EVENTO DE LOS RADIO BUTTONS ---
        private void TxtCaliente_CheckedChanged(object sender, EventArgs e)
        {
            if (TxtCaliente.Checked == true)
            {
                IblExtra.Text = "Temperatura";
            }
        }

        private void TxtFrio_CheckedChanged(object sender, EventArgs e)
        {
            if (TxtFrio.Checked == true)
            {
                IblExtra.Text = "Hielos";
            }
        }

        private void TxtEnergetica_CheckedChanged(object sender, EventArgs e)
        {
            if (TxtEnergetica.Checked == true)
            {
                IblExtra.Text = "Cafeína (mg)";
            }
        }

        // --- BOTÓN PARA AGREGAR PRODUCTOS ---
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Rescatamos los valores de tus componentes reales en pantalla
            string nombre = txtNombre.Text.Trim();
            string tamano = cmbTamano.Text.Trim();
            float precio = float.Parse(txtprecio.Text.Trim());
            int extra = int.Parse(textBox3.Text.Trim());

            // Decisión para evaluar qué objeto crear (Caliente, Fría o Energética)
            if (TxtCaliente.Checked)
            {
                // CORREGIDO: Se envía en el orden del constructor de tu clase caliente (nombre, tamaño, temperatura, precio)
                bebidas.Add(new bebida_caliente(nombre, tamano, (float)extra, precio));
            }
            else if (TxtFrio.Checked)
            {
                // CORREGIDO: Se envía en el orden de tu clase fría (nombre, tamaño, hielos, precio)
                bebidas.Add(new bebidafria(nombre, tamano, extra, precio));
            }
            else if (TxtEnergetica.Checked)
            {
                // CORREGIDO: Se envía en el orden de tu clase energética (nombre, tamaño, precio, cafeína, marca)
                bebidas.Add(new BebidaEnergetica(nombre, tamano, precio, extra, "Monster"));
            }

            // Polimorfismo: Obtenemos el objeto base e imprimimos usando tu método virtual heredado
            bebidas uBebida = bebidas[bebidas.Count - 1];
            isbBebidas.Items.Add(uBebida.Prepararbebida());

            // Actualización de la cantidad en la interfaz
            ibiCantidad.Text = bebidas.Count + " Bebidas Registradas";
            Limpiarcomponentes();
        }

        // --- MÉTODOS DE LIMPIEZA Y SELECCIÓN ---
        private void Limpiarcomponentes()
        {
            txtNombre.Clear();
            txtprecio.Clear();
            textBox3.Clear();
            cmbTamano.SelectedIndex = -1;
        }

        private void isbBebidas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isbBebidas.SelectedIndex != -1)
            {
                ibiDescripcion.Text = bebidas[isbBebidas.SelectedIndex].Prepararbebida();
            }
        }
    }
}