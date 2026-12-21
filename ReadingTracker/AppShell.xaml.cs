using ReadingTracker.Views;

namespace ReadingTracker
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(BookDetailPage), typeof(BookDetailPage)); //detail page isnt a tab 


            Routing.RegisterRoute(nameof(BookDetailPage), typeof(BookDetailPage));
            Routing.RegisterRoute(nameof(EditBookPage), typeof(EditBookPage)); // edit page, opened from Library
        }


    }

}
