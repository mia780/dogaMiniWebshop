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
using NetworkHelper;


namespace MiniWebshopDoga
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Betoltes();
            
        }
        public void Betoltes()
        {
            
            List<Product> adatBetolt = Backend.GET("http://localhost:3000/products").Send().As<List<Product>>();
            ProductsGrid.ItemsSource = adatBetolt;

            var kategoriak = adatBetolt.Select(x => x.category).Distinct().ToList();
            var kategoriakOsszessel = new List<string> { "Összes" };
            kategoriakOsszessel.AddRange(kategoriak);
            cbx_kategoriaFelul.ItemsSource = kategoriakOsszessel;
            cbx_kategoriaFelul.SelectedIndex = 0;
            cbx_kategoriaJobb.ItemsSource = kategoriak;

            Reset();
        }

        public void Reset()
        {
            ProductsGrid.SelectedItem = null;
            tbx_nev.Text = "";
            tbx_ar.Text = "";
            cbx_kategoriaJobb.SelectedItem = null;
            chx_raktaron.IsChecked = false;
        }

        private void btn_frissites_Click(object sender, RoutedEventArgs e)
        {
            Betoltes();
        }

        private void btn_szures_Click(object sender, RoutedEventArgs e)
        {
            var kategoria = cbx_kategoriaFelul.SelectedItem.ToString();
            var raktaron = chx_csakRaktaron.IsChecked;

            if (kategoria == "Összes")
            {
                MessageBox.Show("Válassz kategóriát!");
                return;
            }

            var bemenet = new
            {
                category = kategoria,
                inStock = raktaron
            };
            try
            {
                List<Product> kimenet = Backend.POST("http://localhost:3000/termekSzures").Body(bemenet).Send().As<List<Product>>();
                ProductsGrid.ItemsSource = kimenet;

            }
            catch (Exception ) 
            { 
                MessageBox.Show("Hiba  a szűrésnél!");
            }

        }

        private void btn_hozzaad_Click(object sender, RoutedEventArgs e)
        {
            var name = tbx_nev.Text;
            var price= decimal.Parse(tbx_ar.Text);
            var kategoria = cbx_kategoriaJobb.SelectedItem.ToString();
            var raktaron = chx_raktaron.IsChecked;
            var bemenet = new
            {
                name,
                price,
                category = kategoria,
                inStock = raktaron
            };
            try
            {
                string kimenet = Backend.POST("http://localhost:3000/termekFelvitel").Body(bemenet).Send().As<string>();
                MessageBox.Show("Sikeres termék felvitel!");
                Reset();
            }
            catch (Exception)
            {
                MessageBox.Show("Hiba a termék hozzáadásnál!");
            }
        }

        private void btn_modositas_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem != null)
            {
                var id = ((Product)ProductsGrid.SelectedItem).id;
                var name = tbx_nev.Text;
                var price = decimal.Parse(tbx_ar.Text);
                var kategoria = cbx_kategoriaJobb.SelectedItem.ToString();
                var raktaron = chx_raktaron.IsChecked;
                var bemenet = new
                {
                    id,
                    name,
                    price,
                    category = kategoria,
                    inStock = raktaron
                };
                try
                {
                    Backend.PUT("http://localhost:3000/termekModositas").Body(bemenet).Send().As<string>();
                    MessageBox.Show("Sikeres módosítás!");
                    Reset();
                }
                catch (Exception)
                {
                    MessageBox.Show("Hiba a módosítás mentésénél!");
                }
            }
        }

        private void btn_torles_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem != null)
            {
                var id = ((Product)ProductsGrid.SelectedItem).id;
                var bemenet = new
                {
                    id
                };
                try
                {
                    MessageBoxResult result = MessageBox.Show("Biztosan törlöd?", "Törlés megerősítése", MessageBoxButton.YesNo, MessageBoxImage.Exclamation);
                    if (result == MessageBoxResult.Yes)
                    {
                        Backend.DELETE("http://localhost:3000/termekTorles").Body(bemenet).Send().As<string>();
                        MessageBox.Show("Sikeres törlés");
                        Reset();
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Hiba a törlésnél!");
                }
            }
        }

        private void ProductsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductsGrid.SelectedItem != null)
            {
                Product kivalasztott = (Product)ProductsGrid.SelectedItem;
                tbx_nev.Text = kivalasztott.name;
                tbx_ar.Text = kivalasztott.price.ToString();
                cbx_kategoriaJobb.SelectedItem = kivalasztott.category;
                chx_raktaron.IsChecked = kivalasztott.inStock;
            }
        }
    }
}