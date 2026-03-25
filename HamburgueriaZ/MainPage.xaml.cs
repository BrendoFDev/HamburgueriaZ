using HamburgueriaZ.DTO;

namespace HamburgueriaZ
{
    public partial class MainPage : ContentPage
    {
        private readonly int hamburguerPrice = 20;
        private readonly int baconPrice = 2;
        private readonly int cheesePrice = 2;
        private readonly int onionPrice = 3;
        public MainPage()
        {
            InitializeComponent();
            lblPrice.Text = hamburguerPrice.ToString();
        }

        private void bttMinus_Clicked(object sender, EventArgs e)
        {
            int quantity = Convert.ToInt32(lblQuantity.Text);
            if (quantity is 1)
                return;

            quantity -= 1;
            CalculatePrice(quantity);

            lblQuantity.Text = quantity.ToString();
        }

        private void bttPlus_Clicked(object sender, EventArgs e)
        {
            int quantity = Convert.ToInt32(lblQuantity.Text);

            quantity += 1;
            CalculatePrice(quantity);

            lblQuantity.Text = quantity.ToString();
        }

        private void CalculatePrice(int quantity)
        {
            var unitPrice = hamburguerPrice;

            if (hasBacon.IsChecked)
                unitPrice += baconPrice;
            if (hasCheese.IsChecked)
                unitPrice += cheesePrice;
            if (hasOnion.IsChecked)
                unitPrice += onionPrice;

            var result = unitPrice * quantity;
            lblPrice.Text = $"R$ {result}";
        }

        private void CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            int quantity = Convert.ToInt32(lblQuantity.Text);
            CalculatePrice(quantity);
        }

       

        private async void bttFinishOrder_Clicked(object sender, EventArgs e)
        {
            var ar = lblPrice.Text.Split(" ");

            var order = new DTO.OrderResume
            {
                Customer = txtCustomer.Text,
                HasBacon = hasBacon.IsChecked,
                HasCheese = hasCheese.IsChecked,
                HasOnion = hasOnion.IsChecked,
                Price = Convert.ToInt32(ar[1]),
                Quantity = Convert.ToInt32(lblQuantity.Text)
            };

            var navigationParameter = new Dictionary<string, object>()
            {
                { "OrderResume", order}
            };

            await Shell.Current.GoToAsync($"//{nameof(OrderResume)}", navigationParameter);
        }

    }
}

