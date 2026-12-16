using System;
using System.Collections.Generic;
using System.Numerics;
using System.Windows;

namespace Evaluacion1
{
    public partial class Ejercicio2 : Window
    {
        public Ejercicio2()
        {
            InitializeComponent();
        }

        // SERIE FIBONACCI
        private void Fibonacci_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtNumeroFibonacci.Text, out int cantidad)
                || cantidad < 1 || cantidad > 100)
            {
                MessageBox.Show(
                    "Ingrese una cantidad entre 1 y 100.",
                    "Dato incorrecto",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            lvFibonacci.Items.Clear();

            BigInteger a = 0;
            BigInteger b = 1;

            for (int i = 0; i < cantidad; i++)
            {
                lvFibonacci.Items.Add(new
                {
                    Posicion = i + 1,
                    Valor = a
                });

                BigInteger siguiente = a + b;
                a = b;
                b = siguiente;
            }
        }

        // FACTORIAL
        private void Factorial_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtNumeroFactorial.Text, out int numero)
                || numero < 0 || numero > 100)
            {
                MessageBox.Show(
                    "Ingrese un número entero entre 0 y 100.",
                    "Dato incorrecto",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            BigInteger factorial = 1;

            for (int i = 1; i <= numero; i++)
            {
                factorial *= i;
            }

            lblFactorial.Text = factorial.ToString();
            lblOperacion.Text = numero + "! = " + factorial;
        }
    }
}