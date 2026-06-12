using System;
using System.Collections.Generic;
using System.Windows.Forms;
using prybebidafria;

// Cambiamos el contenedor al de tus clases para que se conecten de inmediato
namespace prycafeteriaa
{
    public partial class txtExtra : Form
    {
        // DECLARACIÓN DE LA LISTA GLOBAL (Usando 'bebidas' en minúscula como tu clase base)
        private List<bebidas> listaBebidas;

        public txtExtra()
        {
            InitializeComponent();
            listaBebidas = new List<bebidas>();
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
            // Rescatamos los valores de tus componentes en pantalla
            string nombre = txtNombre.Text.Trim();
            string tamano = cmbTamano.Text.Trim();
            float precio = float.Parse(txtprecio.Text.Trim());
            int extra = int.Parse(textBox3.Text.Trim());

            // Estructura de decisión según la bebida seleccionada
            if (TxtCaliente.Checked)
            {
                // Orden del constructor original: (nombre, tamaño, temperatura, precio)
                listaBebidas.Add(new bebida_caliente(nombre, tamano, (float)extra, precio));
            }
            else if (TxtFrio.Checked)
            {
                // Orden del constructor original: (nombre, tamaño, hielos, precio)
                listaBebidas.Add(new bebidafria(nombre, tamano, extra, precio));
            }
            else if (TxtEnergetica.Checked)
            {
                // Orden del constructor original: (nombre, tamaño, precio, cafeína, marca)
                listaBebidas.Add(new BebidaEnergetica(nombre, tamano, precio, extra, "Monster"));
            }

            // Polimorfismo: Obtenemos el último registro insertado usando la clase base
            bebidas ultimaBebida = listaBebidas[listaBebidas.Count - 1];

            // Usamos tu método virtual directo que imprime los datos correspondientes
            isbBebidas.Items.Add(ultimaBebida.Prepararbebida());

            // Actualización del contador en la interfaz
            ibiCantidad.Text = listaBebidas.Count + " Bebidas Registradas";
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
                ibiDescripcion.Text = listaBebidas[isbBebidas.SelectedIndex].Prepararbebida();
            }
        }
    }
}