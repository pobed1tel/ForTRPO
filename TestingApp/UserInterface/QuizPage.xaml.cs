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

namespace TestingApp.UserInterface
{
    /// <summary>
    /// Логика взаимодействия для QuizPage.xaml
    /// </summary>
    public partial class QuizPage : Page
    {
        public QuizPage()
        {
            InitializeComponent();
            // вставляем в текстбоксы значения из параметров
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // как-будто и не нужно
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack(); 
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService != null && this.NavigationService.CanGoForward)
            {
                NavigationService.GoForward();
            }
            else
            {
                // запрос на новый вопрос из БД
                // потом передаем на новую страницу параметры
                // + сохраняем значение вопроса

                NavigationService.Navigate(new Uri("UserInterface\\QuizPage.xaml", UriKind.RelativeOrAbsolute)); // нужно переделывать, так как страницу мы должны загружать с параметрами
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
           var mb = MessageBox.Show("Вы уверены что хотите завершить тест?", "Завершение теста", MessageBoxButton.OKCancel);

            if (mb == MessageBoxResult.OK)
            {
                //завершаем тест и переходим на страницу результатов
                NavigationService.Navigate(new ResultPage());
            }
        }
    }
}
