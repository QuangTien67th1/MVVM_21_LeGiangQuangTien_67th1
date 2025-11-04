using MVVM_21_LeGiangQuangTien_67th1.Views;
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


namespace MVVM_21_LeGiangQuangTien_67th1.Resources.UserControls
{
    /// <summary>
    /// Interaction logic for UserControl_RibbonMenu.xaml
    /// </summary>
    public partial class UserControl_RibbonMenu : UserControl
    {
        private Frame MainFrame;
        public UserControl_RibbonMenu(Frame mainframe)
        {
            InitializeComponent();
            MainFrame = mainframe;
        }

        private void btn_Material_Click(object sender, RoutedEventArgs e)
        {
            MaterialView materialView = new MaterialView();
            materialView.Show();
        }

        private void btn_Design_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Content = new DesignPage();
            //MainFrame.Navigate(new DesignView());
        }
    }
}
