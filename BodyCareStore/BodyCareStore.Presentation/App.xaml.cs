using System.Windows;
using BodyCareStore.Application.Services;
using BodyCareStore.Domain.Interfaces;
using BodyCareStore.Infrastructure.Repositories;

namespace BodyCareStore.Presentation
{
    public partial class App : System.Windows.Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            IProductRepository repository = new InMemoryProductRepository();
            ProductService productService = new ProductService(repository);

            MainWindow mainWindow = new MainWindow(productService);
            mainWindow.Show();
        }
    }
}
