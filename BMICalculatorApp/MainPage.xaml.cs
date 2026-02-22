namespace BMICalculatorApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalculateClicked(object? sender, EventArgs e)
    {
        if (!double.TryParse(HeightEntry.Text, out double height) ||
            !double.TryParse(WeightEntry.Text, out double weight))
        {
            ShowError("Enter valid numbers");
            return;
        }

        if (height <= 0 || weight <= 0)
        {
            ShowError("Values must be positive");
            return;
        }

        double bmi = weight / (height * height);
        ResultLabel.Text = bmi.ToString("F2");

        var (category, color) = GetBMICategory(bmi);
        CategoryLabel.Text = category;
        CategoryLabel.TextColor = color;
    }

    private void ShowError(string message)
    {
        ResultLabel.Text = "--";
        CategoryLabel.Text = message;
        CategoryLabel.TextColor = Colors.Red;
    }

    private (string category, Color color) GetBMICategory(double bmi)
    {
        if (bmi < 18.5)
            return ("Underweight", Colors.Orange);

        if (bmi < 25)
            return ("Normal Weight", Colors.Green);

        if (bmi < 30)
            return ("Overweight", Colors.DarkOrange);

        return ("Obese", Colors.Red);
    }
}