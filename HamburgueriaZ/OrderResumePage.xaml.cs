
namespace HamburgueriaZ;

[QueryProperty(nameof(DTO.OrderResume), "OrderResume")]
public partial class OrderResumePage : ContentPage
{
    private DTO.OrderResume order;
    public DTO.OrderResume OrderResume
    {
        get => order;
        set
        {
            order = value;
            LoadData();
        }
    }

    public OrderResumePage()
    {
        InitializeComponent();
    }

    private void LoadData()
    {
        if (order == null)
            return;

        lblCustomer.Text = order.Customer;
        lblBacon.Text = order.HasBacon ? "Sim" : "Não";
        lblOnion.Text = order.HasOnion ? "Sim" : "Não";
        lblCheese.Text = order.HasCheese ? "Sim" : "Não";
        lblQuantity.Text = order.Quantity.ToString();
        lblPrice.Text = $"R$ {order.Price}";
    }

    private async void Back_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"///{nameof(MainPage)}");
    }

    private async void SendOrder_Clicked(object sender, EventArgs e)
    {
        if (!Email.Default.IsComposeSupported)
        {
            return;
        }

        var message = new EmailMessage
        {
            Subject = $"Pedido de {order.Customer}",
            Body = $"""
                        <!DOCTYPE html>
            <html lang="pt-BR">
            <head>
                <meta charset="UTF-8">
                <title>Resumo do Pedido</title>
            </head>
            <body style="margin:0; padding:0; background-color:#f4f4f4; font-family: Arial, sans-serif;">

            <table width="100%" cellpadding="0" cellspacing="0" border="0">
                <tr>
                    <td align="center">

                        <table width="600" cellpadding="0" cellspacing="0" border="0" style="background-color:#ffffff; margin-top:20px; border-radius:8px; overflow:hidden;">

                            <!-- Header -->
                            <tr>
                                <td align="center" style="background-color:#ff8c00; padding:20px;">
                                    <h1 style="color:#ffffff; margin:0;">🍔 Hamburgueria</h1>
                                </td>
                            </tr>

                            <!-- Imagem
                            <tr>
                                <td align="center" style="padding:20px;">
                                    <img src="cid:hamburguer" alt="Hamburguer" width="250" style="display:block;">
                                </td>
                            </tr> -->

                            <!-- Conteúdo -->
                            <tr>
                                <td style="padding:20px; color:#333333;">
                                    <h2 style="margin-top:0;">Resumo do Pedido</h2>

                                    <p><strong>Nome do cliente:</strong> {lblCustomer.Text}</p>

                                    <p><strong>Tem Bacon?</strong> {lblBacon.Text}</p>
                                    <p><strong>Tem Queijo?</strong> {lblCheese.Text}</p>
                                    <p><strong>Tem Onion Rings?</strong> {lblOnion.Text}</p>

                                    <p><strong>Quantidade:</strong> {lblQuantity.Text}</p>

                                    <hr style="border:none; border-top:1px solid #eee; margin:20px 0;">

                                    <h3 style="color:#ff8c00;">
                                        Preço final: R$ {lblPrice.Text}
                                    </h3>
                                </td>
                            </tr>

                            <!-- Footer -->
                            <tr>
                                <td align="center" style="background-color:#f4f4f4; padding:15px; font-size:12px; color:#777;">
                                    Obrigado pelo seu pedido! 🍔🔥
                                </td>
                            </tr>

                        </table>

                    </td>
                </tr>
            </table>

            </body>
            </html>
            """,
            To = ["mr027738@gmail.com"],
            BodyFormat = EmailBodyFormat.Html
        };

        await Email.Default.ComposeAsync(message);
    }
}