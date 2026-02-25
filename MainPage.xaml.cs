using Microsoft.Maui.Controls.Shapes;

namespace ValgusfoorPage
{
    public partial class MainPage : ContentPage
    {
        Ellipse pall;
        Ellipse pall2;
        Ellipse pall3;
        VerticalStackLayout vsl;
        Label pealkiri;

        bool foorSees = false;

        public MainPage()
        {
            vsl = new VerticalStackLayout
            {
                Spacing = 20,
                VerticalOptions = LayoutOptions.Center
            };

            pealkiri = new Label
            {
                Text = "Vali valgus",
                FontSize = 24,
                HorizontalOptions = LayoutOptions.Center
            };

            pall = LooRing();
            pall2 = LooRing();
            pall3 = LooRing();

            LisaKlikk(pall, "Seisa");
            LisaKlikk(pall2, "Valmistu");
            LisaKlikk(pall3, "Sõida");

            Button sisse = new Button { Text = "Sisse" };
            sisse.Clicked += valgusSisse;

            Button valja = new Button { Text = "Välja" };
            valja.Clicked += valgusOff;

            vsl.Children.Add(pealkiri);
            vsl.Children.Add(pall);
            vsl.Children.Add(pall2);
            vsl.Children.Add(pall3);
            vsl.Children.Add(sisse);
            vsl.Children.Add(valja);

            Content = vsl;
        }

        private Ellipse LooRing()
        {
            return new Ellipse
            {
                WidthRequest = 150,
                HeightRequest = 150,
                Fill = new SolidColorBrush(Colors.Gray),
                Stroke = Colors.Black,
                StrokeThickness = 2,
                HorizontalOptions = LayoutOptions.Center
            };
        }

        private void LisaKlikk(Ellipse ring, string tekst)
        {
            var tap = new TapGestureRecognizer();
            tap.Tapped += (s, e) =>
            {
                if (!foorSees)
                {
                    pealkiri.Text = "Lülita esmalt foor sisse";
                }
                else
                {
                    pealkiri.Text = tekst;
                }
            };

            ring.GestureRecognizers.Add(tap);
        }

        private void valgusSisse(object sender, EventArgs e)
        {
            foorSees = true;

            pall.Fill = new SolidColorBrush(Colors.Red);
            pall2.Fill = new SolidColorBrush(Colors.Yellow);
            pall3.Fill = new SolidColorBrush(Colors.Green);

            pealkiri.Text = "Vali valgus";
        }

        private void valgusOff(object sender, EventArgs e)
        {
            foorSees = false;

            pall.Fill = new SolidColorBrush(Colors.Gray);
            pall2.Fill = new SolidColorBrush(Colors.Gray);
            pall3.Fill = new SolidColorBrush(Colors.Gray);

            pealkiri.Text = "Lülita esmalt foor sisse";
        }
    }
}