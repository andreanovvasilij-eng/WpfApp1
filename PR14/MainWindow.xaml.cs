using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PR14
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        double num1 = 0;
        double num2 = 0;
        string op = "";
        public MainWindow()
        {
            InitializeComponent();
            
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button b = (Button)sender;
            if (Calculator.Text == "0")
                Calculator.Text = b.Content.ToString();
            else 
                Calculator.Text += b.Content.ToString();
        }

        private void BtnC_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BtnEquals_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BtnDivision_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BtnMultiply_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BtnMinus_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BtnPlus_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BtnDot_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
