using Microsoft.Extensions.DependencyInjection;

namespace CONTROLESAGUILUZ
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new Controles();
        }

       
    }
}