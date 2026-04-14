using House_hold.Models;
using System.Text;
using System.Transactions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace House_hold
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
       public  List<Record> records = new List<Record>();
      public decimal Current_Balance { get; private set; }
        public MainWindow()
        {
            InitializeComponent();
            Set_Balance();
            Refresh_Balance();
        }

        private void Income_Button_Click(object sender, RoutedEventArgs e)
        {
            Income_Window income_Window = new Income_Window(this);
            income_Window.Owner = this;
            income_Window.ShowDialog();
        }

        private void Expense_Button_Click(object sender, RoutedEventArgs e)
        {
            Expense_Window expense_Window = new Expense_Window(this);
            expense_Window.Owner = this;
            expense_Window.ShowDialog();
        }

        private void Details_Button_Click(object sender, RoutedEventArgs e)
        {
            Details_Window details_Window = new Details_Window(records);
            details_Window.Owner = this;
            details_Window.ShowDialog();
        }
        private void Set_Balance()
        {
            using(var context= new TransactionContext())
            {
                Current_Balance = context.Transactions.Any() ? 
                                  context.Transactions.OrderByDescending(r => r.TranId).Select(r => r.Balance).First() 
                                  : 0m;
            }
        }
        private void Refresh_Balance()
        {
            Main_Balance_TextBox.Text = "現在の残高は " + Current_Balance.ToString("N0") + " 円です。";
        }

        
        public void UpdateCurrentBalance(decimal c)
        {
          
          Current_Balance = c;
          Refresh_Balance();
        }

    }
}