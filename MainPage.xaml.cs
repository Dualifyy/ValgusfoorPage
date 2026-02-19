using Microsoft.Maui.Controls.Shapes;

namespace ValgusfoorPage
{
    public partial class MainPage : ContentPage
    {
        Ellipse pall;
        Ellipse pall2;
        Ellipse pall3;
        VerticalStackLayout vsl;
        public MainPage()
        {
            vsl = new VerticalStackLayout();

            Grid ellipsiKonteiner = new Grid
            {
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center,
            };

            pall = new Ellipse
            {
                WidthRequest = 150,
                HeightRequest = 150,
                Fill = new SolidColorBrush(Color.FromRgb(128, 128, 128)),
                Stroke = Colors.Black,
                StrokeThickness = 2,
                HorizontalOptions = LayoutOptions.Center
            };
            pall2 = new Ellipse
            {
                WidthRequest = 150,
                HeightRequest = 150,
                Fill = new SolidColorBrush(Color.FromRgb(128, 128, 128)),
                Stroke = Colors.Black,
                StrokeThickness = 2,
                HorizontalOptions = LayoutOptions.Center
            };
            pall3 = new Ellipse
            {
                WidthRequest = 150,
                HeightRequest = 150,
                Fill = new SolidColorBrush(Color.FromRgb(128, 128, 128)),
                Stroke = Colors.Black,
                StrokeThickness = 2,
                HorizontalOptions = LayoutOptions.Center
            };

            vsl.Children.Add(pall);
            vsl.Children.Add(pall2);
            vsl.Children.Add(pall3);

            Button sisse = new Button { Text = "sisse" };
            sisse.Clicked += valgusSisse;

            Button valja = new Button { Text = "valja" };
            valja.Clicked += valgusOff;

            vsl.Children.Add(sisse);
            vsl.Children.Add(valja);


            Content = vsl;

        }
        private void valgusSisse(object sender, EventArgs e)
        {
            pall.Fill = new SolidColorBrush(Colors.Red);
            pall2.Fill = new SolidColorBrush(Colors.Yellow);
            pall3.Fill = new SolidColorBrush(Colors.Green);
        }

        private void valgusOff(object sender, EventArgs e)
        {
            pall.Fill = new SolidColorBrush(Colors.Gray);
            pall2.Fill = new SolidColorBrush(Colors.Gray);
            pall3.Fill = new SolidColorBrush(Colors.Gray);
        }

    }
}