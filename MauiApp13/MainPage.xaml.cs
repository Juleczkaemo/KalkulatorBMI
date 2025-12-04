using System;

namespace MauiApp13
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new BmiCalculatorViewModel();
        }
    }
}
