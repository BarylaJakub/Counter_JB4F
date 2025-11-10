namespace Counter
{
    public partial class MainPage : ContentPage
    {
        int staticCount = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnStaticPlusClicked(object sender, EventArgs e)
        {
            staticCount++;
            CounterLbl.Text = staticCount.ToString();
        }

        private void OnStaticMinusClicked(object sender, EventArgs e)
        {
            staticCount--;
            CounterLbl.Text = staticCount.ToString();
        }

        private void OnAddCounterClicked(object sender, EventArgs e)
        {
            string name = CounterName.Text?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                DisplayAlert("Błąd", "Podaj nazwę licznika", "OK");
                return;
            }

            var countLabel = new Label
            {
                Text = "0",
                FontSize = 48,
                HorizontalOptions = LayoutOptions.Center
            };

            var minusButton = new Button
            {
                Text = "−",
                WidthRequest = 60,
                HeightRequest = 60,
                CommandParameter = countLabel
            };
            minusButton.Clicked += OnMinusClicked;

            var plusButton = new Button
            {
                Text = "+",
                WidthRequest = 60,
                HeightRequest = 60,
                CommandParameter = countLabel
            };
            plusButton.Clicked += OnPlusClicked;

            var AddedCounterLayout = new Frame
            {
                Padding = 10,
                Content = new VerticalStackLayout
                {
                    Spacing = 10,
                    Children =
                {
                    new Label 
                    { 
                        Text = name, 
                        FontSize = 20, 
                        HorizontalOptions = LayoutOptions.Center 
                    },
                    countLabel,
                    new HorizontalStackLayout
                    {
                        HorizontalOptions = LayoutOptions.Center,
                        Spacing = 10,
                        Children = { minusButton, plusButton }
                    }
                }
            }
        };
            AddedCounters.Children.Add( AddedCounterLayout );
            CounterName.Text = "";
        }

        private void OnPlusClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            var label = (Label)button.CommandParameter;
            int value = int.Parse(label.Text);
            label.Text = (value + 1).ToString();
        }
        private void OnMinusClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            var label = (Label)button.CommandParameter;
            int value = int.Parse(label.Text);
            label.Text = (value - 1).ToString();
        }
    }
}
