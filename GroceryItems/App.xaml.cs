namespace GroceryItems
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Wrap MainPage in NavigationPage for Push/Pop navigation
            MainPage = new NavigationPage(new MainPage())
            {
                BarBackgroundColor = Colors.Transparent,
                BarTextColor = Colors.White
            };
        }

        //protected override Window CreateWindow(IActivationState? activationState)
        //{
        //    return new Window(new AppShell());
        //}
    }
}