using House_hold.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace House_hold
{
    /// <summary>
    /// Income_Window.xaml の相互作用ロジック
    /// </summary>
    public partial class Income_Window : Window
    {
       
        private MainWindow _main;

       
        public Income_Window(MainWindow mainWindow)
        {
            InitializeComponent();
            _main = mainWindow;
            SelectDate.SelectedDate = DateTime.Today;
            Refresh_Balance();

        }

        private void Back_btn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Confirm_btn_Click(object sender, RoutedEventArgs e)
        {
            if(SelectDate.SelectedDate == null )
            {
                MessageBox.Show("日付を入力してください。", "入力の誤り", MessageBoxButton.OK, MessageBoxImage.Error);
                All_Clear();
                return;
            }
           
            if(decimal.TryParse(Income_TextBox.Text, out decimal result))
            {
                if( result > 0)
                {
                   
                    Transaction record = new Transaction()
                    {
                        TranDate = SelectDate.SelectedDate.Value,
                        TranAmount = result,
                        TranType = true, //収入
                        Balance = _main.Current_Balance + decimal.Parse(Income_TextBox.Text),
                        TranNote = Income_Memo.Text,

                    };
                    using( var context= new TransactionContext())
                    {
                        context.Transactions.Add(record);
                        context.SaveChanges();
                    }
                       _main.UpdateCurrentBalance(record.Balance);
                        Refresh_Balance();
                        All_Clear();
                    
                   
                }
                else
                {
                    MessageBox.Show("収入金額が間違っています。", "入力の誤り", MessageBoxButton.OK, MessageBoxImage.Error);
                    All_Clear();
                    return;
                }
            }
            else
            {
                MessageBox.Show("収入金額が間違っています。", "入力の誤り",MessageBoxButton.OK, MessageBoxImage.Error);
                All_Clear();
                return;
            }

                

        }

        private void All_Clear()
        {
            Income_TextBox.Clear();
            Income_Memo.Clear();
            SelectDate.SelectedDate= DateTime.Today;
            DataContext = this;
        }

        private void Refresh_Balance()
        {
            Main_Balance_TextBox.Text = "現在の残高は " + _main.Current_Balance.ToString("N0") + " 円です。";
        }
    }
}
