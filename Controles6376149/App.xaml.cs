using Microsoft.Extensions.DependencyInjection;

namespace Controles6376149
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new ejemplocontrolespresentacion());
        }
    }
}