using House_hold.Models;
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
using System.Windows.Shapes;

namespace House_hold
{
    /// <summary>
    /// Details_Window.xaml の相互作用ロジック
    /// </summary>
    public partial class Details_Window : Window
    {
       
       
        public Details_Window(List<Record> r)
        {
            InitializeComponent();
            LoadTransaction();
           
        }
        private void LoadTransaction()
        {
            using (var context = new TransactionContext())
            {
                var details = context.Transactions.Select(s => new Transaction_Record
                {
                    date = s.TranDate,
                    type = s.TranType ? "収入" : "支出",
                    amount = s.TranAmount,
                    note = s.TranNote,
                    balance = s.Balance,
                }).ToList();

                if (details.Count > 0)
                {
                    Details.ItemsSource = details;

                }
                else
                {
                    MessageBox.Show("現在の明細は空です。", "明細通知", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }
       
    }
}
