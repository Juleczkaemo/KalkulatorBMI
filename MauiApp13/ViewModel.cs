using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiApp13
{
    public class BmiCalculatorViewModel : INotifyPropertyChanged
    {
        public double height = 1.75;
        public double weight = 70;

        public event PropertyChangedEventHandler PropertyChanged;
        public double Height
        {
            get => height;
            set 
            {
                double rounded = Math.Round(value, 2);

                if (height != rounded)
                {
                    height = rounded;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(BMI));
                    OnPropertyChanged(nameof(Category));
                }
            }
        }

        public double Weight
        {
            get => weight;
            set
            {
                double rounded = Math.Round(value, 2);

                if (weight != rounded)
                {
                    weight = rounded;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(BMI));
                    OnPropertyChanged(nameof(Category));
                }
            }
        }

        public double BMI => Height > 0 ? Weight / (Height * Height) : 0;

        public string Category
        {
            get
            {
                if (BMI < 18.5) return "Niedowaga";
                if (BMI < 25.0) return "Norma";
                if (BMI < 30.0) return "Nadwaga";
                else return "Otyłość";
            }
        }
        protected void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
