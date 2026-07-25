using HibaKovetoWpf.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HibaKovetoWpf.Views
{
    /// <summary>
    /// Interaction logic for DashBoardPage.xaml
    /// </summary>
    public partial class DashBoardPage : Page
    {
        public DashBoardPage()
        {
            InitializeComponent();
            AdatokBeolvasasa();
        }

        public void AdatokBeolvasasa()
        {
            int osszes = 0;
            int nyitott = 0;
            int megoldva = 0;

            NyitottHibakListBox.Items.Clear();

            foreach (var hibajegy in HibaTar.Hibajegyek)
            {
                osszes++;
                if(hibajegy.Megoldva == true)
                {
                    megoldva++;
                }
                else
                {
                    nyitott++;
                    NyitottHibakListBox.Items.Add(hibajegy);
                }
            }

            OsszesText.Text = osszes.ToString();
            NyitottText.Text = nyitott.ToString();
            MegoldvaText.Text = megoldva.ToString();

            int szazlek = 0;
            if (osszes > 0)
            {
                szazlek = (megoldva * 100) / osszes;
            }

            MegoldottsagBar.Value = szazlek;
            MegoldottsagText.Text = szazlek + "%";
        }

        private void UjHibajegyButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void OsszesHibajegyButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
