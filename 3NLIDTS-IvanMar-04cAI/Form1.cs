using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_IvanMar_04cAI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Asignar eventos KeyPress para validación en tiempo real
            txtNombre.KeyPress += SoloLetras_KeyPress;
            txtApellidos.KeyPress += SoloLetras_KeyPress;
            txtTelefono.KeyPress += SoloNumeros_KeyPress;
            txtEstatura.KeyPress += SoloDecimales_KeyPress;
            txtEdad.KeyPress += SoloNumeros_KeyPress;
        }

        // Evento para permitir solo letras
        private void SoloLetras_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
                MessageBox.Show("Solo se permiten letras.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento para permitir solo números
        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Solo se permiten números.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento para permitir números decimales (estatura)
        private void SoloDecimales_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
                MessageBox.Show("Solo se permiten números decimales.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botón para guardar datos
        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            // Validar campos vacíos
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                string.IsNullOrWhiteSpace(txtEstatura.Text) ||
                string.IsNullOrWhiteSpace(txtEdad.Text) ||
                cmbGenero.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Mostrar los datos registrados
            string mensaje = $"Nombre: {txtNombre.Text}\n" +
                             $"Apellidos: {txtApellidos.Text}\n" +
                             $"Teléfono: {txtTelefono.Text}\n" +
                             $"Estatura: {txtEstatura.Text} m\n" +
                             $"Edad: {txtEdad.Text} años\n" +
                             $"Género: {cmbGenero.SelectedItem}";

            MessageBox.Show(mensaje, "Datos Registrados", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Botón para limpiar
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellidos.Clear();
            txtTelefono.Clear();
            txtEstatura.Clear();
            txtEdad.Clear();
            cmbGenero.SelectedIndex = -1;
        }

        
    }
}
