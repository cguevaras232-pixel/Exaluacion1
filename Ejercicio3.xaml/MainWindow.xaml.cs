using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Evaluacion1
{
    public partial class Ejercicio3 : Window
    {
        // SUELDOS POR CATEGORIA
        private readonly Dictionary<string, decimal> sueldos =
            new Dictionary<string, decimal>()
            {
                { "Jefe", 5000m },
                { "Supervisor", 3500m },
                { "Vendedor", 1500m },
                { "Administrador", 7000m }
            };

        // CLASE EMPLEADO
        private class Empleado
        {
            public string Fecha { get; set; }
            public string DNI { get; set; }
            public string Nombre { get; set; }
            public string Categoria { get; set; }
            public string Sueldo { get; set; }
        }

        // CLASE ESTADISTICAS
        private class Estadistica
        {
            public string Categoria { get; set; }
            public int Total { get; set; }
            public string Monto { get; set; }
        }

        // LISTA GENERAL DE EMPLEADOS
        private readonly List<Empleado> empleados =
            new List<Empleado>();

        // CONSTRUCTOR
        public Ejercicio3()
        {
            InitializeComponent();

            // FECHA AUTOMATICA
            lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");

            // CARGAR CATEGORIAS
            cmbCategoria.ItemsSource = sueldos.Keys.ToList();
            cmbCategoria.SelectedIndex = 0;

            ActualizarSueldo();
            ActualizarEstadisticas();
        }

        // ACTUALIZAR SUELDO SEGUN CATEGORIA
        private void ActualizarSueldo()
        {
            if (cmbCategoria.SelectedItem != null)
            {
                string categoria =
                    cmbCategoria.SelectedItem.ToString();

                txtSueldo.Text = "$ " +
                    sueldos[categoria].ToString("N2");
            }
        }

        // EVENTO DE SELECCION DE CATEGORIA
        private void cmbCategoria_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            ActualizarSueldo();
        }

        // REGISTRAR EMPLEADO
        private void Registrar_Click(
            object sender,
            RoutedEventArgs e)
        {
            string dni = txtDNI.Text.Trim();
            string nombre = txtNombre.Text.Trim();

            // VALIDAR DNI
            if (dni.Length != 8 ||
                !dni.All(char.IsDigit))
            {
                MessageBox.Show(
                    "El DNI debe contener exactamente 8 digitos.",
                    "Validacion",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // VALIDAR NOMBRE
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show(
                    "Ingrese el nombre completo del empleado.",
                    "Validacion",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // VALIDAR DNI REPETIDO
            if (empleados.Any(e => e.DNI == dni))
            {
                MessageBox.Show(
                    "Este DNI ya se encuentra registrado.",
                    "DNI duplicado",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // OBTENER CATEGORIA Y SUELDO
            string categoria =
                cmbCategoria.SelectedItem.ToString();

            decimal sueldo = sueldos[categoria];

            // CREAR EMPLEADO
            Empleado nuevoEmpleado = new Empleado()
            {
                Fecha = DateTime.Now.ToString("dd/MM/yyyy"),
                DNI = dni,
                Nombre = nombre,
                Categoria = categoria,
                Sueldo = "$ " + sueldo.ToString("N2")
            };

            // AGREGAR EMPLEADO
            empleados.Add(nuevoEmpleado);

            lvEmpleados.Items.Add(nuevoEmpleado);

            // ACTUALIZAR ESTADISTICAS
            ActualizarEstadisticas();

            MessageBox.Show(
                "Empleado registrado correctamente.",
                "Registro exitoso",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            // LIMPIAR FORMULARIO
            txtDNI.Clear();
            txtNombre.Clear();

            cmbCategoria.SelectedIndex = 0;
            txtDNI.Focus();
        }

        // ACTUALIZAR ESTADISTICAS
        private void ActualizarEstadisticas()
        {
            lvEstadisticas.Items.Clear();

            foreach (var categoria in sueldos.Keys)
            {
                var grupo = empleados.Where(
                    e => e.Categoria == categoria).ToList();

                int total = grupo.Count;

                decimal monto = total * sueldos[categoria];

                Estadistica estadistica = new Estadistica()
                {
                    Categoria = categoria,
                    Total = total,
                    Monto = "$ " + monto.ToString("N2")
                };

                lvEstadisticas.Items.Add(estadistica);
            }
        }

        // BOTON LIMPIAR
        private void Limpiar_Click(
            object sender,
            RoutedEventArgs e)
        {
            txtDNI.Clear();
            txtNombre.Clear();

            cmbCategoria.SelectedIndex = 0;

            ActualizarSueldo();

            txtDNI.Focus();
        }
    }
}
