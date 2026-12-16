using System;
using System.Globalization;
using System.Windows;

namespace Evaluacion1
{
    public partial class MainWindow : Window
    {
        // Sueldo básico establecido en la evaluación
        private const decimal SueldoBasico = 1025m;

        public MainWindow()
        {
            InitializeComponent();
        }

        // METODO PRINCIPAL PARA CALCULAR EL SUELDO
        private void Calcular_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 1. Obtener los datos ingresados
                if (!int.TryParse(txtHorasExtras.Text, out int horasExtras))
                {
                    MessageBox.Show(
                        "Ingrese un número válido de horas extras.",
                        "Dato incorrecto",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(txtTarifaHora.Text,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal tarifaHora))
                {
                    MessageBox.Show(
                        "Ingrese una tarifa válida por hora extra.",
                        "Dato incorrecto",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(txtInasistencias.Text,
                    out int inasistencias))
                {
                    MessageBox.Show(
                        "Ingrese un número válido de inasistencias.",
                        "Dato incorrecto",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                // 2. Validar que los datos sean positivos
                if (horasExtras < 0 || tarifaHora < 0 ||
                    inasistencias < 0 || inasistencias > 30)
                {
                    MessageBox.Show(
                        "Los valores no pueden ser negativos y las inasistencias deben estar entre 0 y 30.",
                        "Validación",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                // 3. Calcular el pago por horas extras
                decimal pagoHorasExtras = horasExtras * tarifaHora;

                // 4. Calcular el sueldo bruto
                decimal sueldoBruto = SueldoBasico + pagoHorasExtras;

                // 5. Determinar la bonificación
                decimal porcentajeBonificacion;

                if (sueldoBruto > 2000m)
                {
                    porcentajeBonificacion = 0.05m;
                }
                else
                {
                    porcentajeBonificacion = 0.10m;
                }

                decimal bonificacion =
                    sueldoBruto * porcentajeBonificacion;

                // 6. Calcular el descuento por inasistencias
                decimal pagoDiario = SueldoBasico / 30m;

                decimal descuento = pagoDiario * inasistencias;

                // 7. Calcular el sueldo neto
                decimal sueldoNeto =
                    sueldoBruto + bonificacion - descuento;

                // 8. Mostrar los resultados
                lblHoras.Text =
                    "S/ " + pagoHorasExtras.ToString("N2");

                lblBruto.Text =
                    "S/ " + sueldoBruto.ToString("N2");

                lblBonificacion.Text =
                    "S/ " + bonificacion.ToString("N2");

                lblDescuento.Text =
                    "S/ " + descuento.ToString("N2");

                lblNeto.Text =
                    "S/ " + sueldoNeto.ToString("N2");

                // 9. Mostrar mensaje de confirmación
                MessageBox.Show(
                    "El cálculo de la planilla se realizó correctamente.",
                    "Proceso completado",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ocurrió un error al realizar el cálculo:\n" + ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // METODO PARA LIMPIAR LOS DATOS
        private void Limpiar_Click(object sender, RoutedEventArgs e)
        {
            txtHorasExtras.Text = "0";
            txtTarifaHora.Text = "0";
            txtInasistencias.Text = "0";

            lblHoras.Text = "S/ 0.00";
            lblBruto.Text = "S/ 0.00";
            lblBonificacion.Text = "S/ 0.00";
            lblDescuento.Text = "S/ 0.00";
            lblNeto.Text = "S/ 0.00";
        }
    }
}