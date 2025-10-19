using System.Globalization;
using System.Runtime.Versioning;

namespace MauiApp1.Pages;

[SupportedOSPlatform("android21.0")]
public partial class StandardCalculatorPage : ContentPage
{
    private double firstOperand = 0;
    private string operation = string.Empty;
    private bool isNewEntry = true;
    private bool isErrorState = false;
    private readonly string decSep = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
    private double memoryValue = 0; // Bellek için değişken eklendi

    public StandardCalculatorPage()
    {
        InitializeComponent();
        DecimalBtn.Text = decSep;
    }

    // Bellek Fonksiyonu Eklendi
    private void Memory_Clicked(object sender, EventArgs e)
    {
        if (!double.TryParse(ResultDisplay.Text, out double cur)) return;
        switch (((Button)sender).Text)
        {
            case "MC": memoryValue = 0; break;
            case "MR": ResultDisplay.Text = memoryValue.ToString(); isNewEntry = true; break;
            case "M+": memoryValue += cur; break;
            case "M-": memoryValue -= cur; break;
            case "MS": memoryValue = cur; break;
        }
    }

    private void Number_Clicked(object sender, EventArgs e)
    {
        if (isErrorState) return;
        string digit = ((Button)sender).Text;
        if (digit == "." || digit == ",") digit = decSep;

        if (isNewEntry || ResultDisplay.Text == "0")
        {
            ResultDisplay.Text = (digit == decSep) ? ("0" + decSep) : digit;
            isNewEntry = false;
        }
        else
        {
            if (digit == decSep && ResultDisplay.Text.Contains(decSep)) return;
            ResultDisplay.Text += digit;
        }
    }

    private void Control_Clicked(object sender, EventArgs e)
    {
        if (isErrorState) isErrorState = false;
        string key = ((Button)sender).Text;
        switch (key)
        {
            case "C":
                firstOperand = 0; operation = string.Empty;
                ResultDisplay.Text = "0"; isNewEntry = true; break;
            case "CE":
                ResultDisplay.Text = "0"; isNewEntry = true; break;
            case "+/-":
                if (double.TryParse(ResultDisplay.Text, out double v))
                    ResultDisplay.Text = (-v).ToString();
                break;
            case "⌫":
                if (!isNewEntry && ResultDisplay.Text.Length > 1)
                    ResultDisplay.Text = ResultDisplay.Text[..^1];
                else { ResultDisplay.Text = "0"; isNewEntry = true; }
                break;
        }
    }

    private void Operator_Clicked(object sender, EventArgs e)
    {
        if (isErrorState) isErrorState = false;
        if (!string.IsNullOrEmpty(operation)) Equals_Clicked(this, EventArgs.Empty);
        if (double.TryParse(ResultDisplay.Text, out firstOperand))
        {
            operation = ((Button)sender).Text;
            isNewEntry = true;
        }
    }

    private void UnaryFunction_Clicked(object sender, EventArgs e)
    {
        if (!double.TryParse(ResultDisplay.Text, out double value)) return;
        double result = 0;
        string key = ((Button)sender).Text;
        switch (key)
        {
            case "1/x":
                if (value == 0) { HandleError("Sıfıra bölme tanımsız."); return; }
                result = 1.0 / value; break;
            case "x²": result = Math.Pow(value, 2); break;
            case "²√x":
                if (value < 0) { HandleError("Negatif sayının karekökü tanımsız."); return; }
                result = Math.Sqrt(value); break;
        }
        ResultDisplay.Text = result.ToString();
        isNewEntry = true;
    }

    private void Equals_Clicked(object sender, EventArgs e)
    {
        if (isErrorState || string.IsNullOrEmpty(operation)) return;
        if (!double.TryParse(ResultDisplay.Text, out double secondOperand)) return;

        double result = 0;
        switch (operation)
        {
            case "+": result = firstOperand + secondOperand; break;
            case "−": result = firstOperand - secondOperand; break;
            case "×": result = firstOperand * secondOperand; break;
            case "÷":
                if (secondOperand == 0) { HandleError("Sıfıra Bölme Hatası!"); return; }
                result = firstOperand / secondOperand; break;
            case "%": result = firstOperand * (secondOperand / 100.0); break;
        }

        ResultDisplay.Text = result.ToString();
        firstOperand = result;
        operation = string.Empty;
        isNewEntry = true;
    }

    // Hata durumlarını kullanıcıya göster ve güvenli reset yap
    private async void HandleError(string message)
    {
        isErrorState = true;
        ResultDisplay.Text = "Hata";
        await DisplayAlert("Hata", message, "Tamam");
        firstOperand = 0; operation = string.Empty; isNewEntry = true;
    }
}