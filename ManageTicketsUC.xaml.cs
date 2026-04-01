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
using Cinema.Models;

namespace Cinema.AdminViews
{
    public partial class ManageTicketsUC : UserControl
{
    public ManageTicketsUC()
    {
        InitializeComponent();
        this.Loaded += ManageTicketsUC_Loaded;
    }

    private void ManageTicketsUC_Loaded(object sender, RoutedEventArgs e)
    {
        // Tải dữ liệu vé trực tiếp từ SQL Server thay vì lấy từ RAM
        TicketsListView.ItemsSource = DatabaseHelper.GetAllTickets();
    }
}
}