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

namespace Counter.Views.UserComponents
{

    public partial class SimpleLogin : UserControl
    {



        public static int GetMyVar(DependencyObject obj)
        {
            return (int)obj.GetValue(MyVarProperty);
        }

        public static void SetMyVar(DependencyObject obj, int value)
        {
            obj.SetValue(MyVarProperty, value);
        }

        // Using a DependencyProperty as the backing store for MyVar.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MyVarProperty =
            DependencyProperty.RegisterAttached("MyVar", typeof(int), typeof(SimpleLogin), new PropertyMetadata(0));



        private string _CallToAction = "";

        public string CallToAction
        {
            get { return _CallToAction; }
            set { _CallToAction = value; }
        }

        public SimpleLogin()
        {
            InitializeComponent();
        }


        private int _id;

        public int ID
        {
            get { return _id; }
            set { _id = value; }
        }


        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button theButton = (Button)sender;
            MessageBox.Show(this.ID.ToString());

        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            MainButton.Content = _CallToAction;

        }
    }
}
