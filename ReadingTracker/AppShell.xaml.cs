using ReadingTracker.Views;

namespace ReadingTracker
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(BookDetailPage), typeof(BookDetailPage)); //detail page isnt a tab 
        }
    }
}
