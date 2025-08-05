using System.Collections.ObjectModel;

namespace MAUIWithKeyboardSample
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<GridItem> GridItems { get; set; }

        public MainPage()
        {
            InitializeComponent();
            GridItems = new ObservableCollection<GridItem>
            {
                new GridItem { Name = "Item 1", ImageSource = "dotnet_bot.png" },
                new GridItem { Name = "Item 2", ImageSource = "dotnet_bot.png" },
                new GridItem { Name = "Item 3", ImageSource = "dotnet_bot.png" }
            };
            BindingContext = this;
        }

        private async void OnButtonClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Button Tapped", "You tapped a button", "OK");
        }

        private async void OnLabelTapped(object sender, EventArgs e)
        {
            await DisplayAlert("Label Tapped", "You tapped a label", "OK");
        }

        private async void OnGridItemTapped(object sender, EventArgs e)
        {
            var label = sender as Label;
            if (label?.BindingContext is GridItem item)
            {
                await DisplayAlert("Grid Item Tapped", $"You tapped {item.Name}", "OK");
                return;
            }
            var grid = sender as Grid;
            if (grid?.BindingContext is GridItem gridItem)
            {
                await DisplayAlert("Grid Item Tapped", $"You tapped {gridItem.Name}", "OK");
            }
        }
    }

    public class GridItem
    {
        public string Name { get; set; }
        public string ImageSource { get; set; }
    }
}
