namespace MauiApp1;

public partial class MainPage : ContentPage
{
    private List<string> _tokens = new();
    private string _currentInput = "0";
    private bool _justCalculated = false;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnNumberClicked(object sender, EventArgs e)
    {
        var digit = ((Button)sender).Text;

        if (_justCalculated)
        {
            _tokens.Clear();
            _currentInput = digit;
            _justCalculated = false;
            UpdateDisplay(_currentInput);
            return;
        }

        if (_currentInput == "0" && digit != ".")
            _currentInput = digit;
        else
            _currentInput += digit;

        UpdateDisplay(_tokens.Count > 0 ? BuildExpression() : _currentInput);
    }

    private void OnDecimalClicked(object sender, EventArgs e)
    {
        if (_justCalculated)
        {
            _tokens.Clear();
            _currentInput = "0.";
            _justCalculated = false;
            UpdateDisplay(_currentInput);
            return;
        }

        if (!_currentInput.Contains('.'))
            _currentInput += ".";

        UpdateDisplay(_tokens.Count > 0 ? BuildExpression() : _currentInput);
    }

    private void OnOperatorClicked(object sender, EventArgs e)
    {
        var op = ((Button)sender).Text;
        _justCalculated = false;
        
        if (_tokens.Count > 0 && IsOperator(_tokens[^1]) && _currentInput == "0")
        {
            _tokens[^1] = op;
            UpdateDisplay(BuildExpression());
            return;
        }

        _tokens.Add(_currentInput);
        _tokens.Add(op);
        _currentInput = "0";

        UpdateDisplay(BuildExpression());
    }

    private void OnEqualsClicked(object sender, EventArgs e)
    {
        if (_tokens.Count == 0)
            return;

        _tokens.Add(_currentInput);

        try
        {
            double result = Evaluate(_tokens);
            string resultStr = FormatResult(result);
            _currentInput = resultStr;
            _tokens.Clear();
            _justCalculated = true;
            UpdateDisplay(resultStr);
        }
        catch
        {
            UpdateDisplay("Error");
            _tokens.Clear();
            _currentInput = "0";
        }
    }

    private void OnClearClicked(object sender, EventArgs e)
    {
        _tokens.Clear();
        _currentInput = "0";
        _justCalculated = false;
        UpdateDisplay("0");
    }

    private void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_justCalculated)
        {
            _tokens.Clear();
            _currentInput = "0";
            _justCalculated = false;
            UpdateDisplay("0");
            return;
        }

        if (_currentInput.Length > 1)
            _currentInput = _currentInput[..^1];
        else
            _currentInput = "0";

        UpdateDisplay(_tokens.Count > 0 ? BuildExpression() : _currentInput);
    }

    private void UpdateDisplay(string value)
    {
        displayLabel.Text = value;
    }

    private string BuildExpression()
    {
        return string.Join("", _tokens) + (_currentInput == "0" && _tokens.Count > 0 ? "" : _currentInput);
    }

    private bool IsOperator(string s) => s == "+" || s == "-" || s == "x" || s == "/";

    private string FormatResult(double value)
    {
        if (double.IsInfinity(value) || double.IsNaN(value))
            return "Error";
        if (value == Math.Floor(value))
            return ((long)value).ToString();
        return value.ToString("G10");
    }

    private double Evaluate(List<string> tokens)
    {
        var numbers = new List<double>();
        var operators = new List<string>();

        for (int i = 0; i < tokens.Count; i++)
        {
            if (IsOperator(tokens[i]))
                operators.Add(tokens[i]);
            else
                numbers.Add(double.Parse(tokens[i]));
        }
        
        int j = 0;
        while (j < operators.Count)
        {
            if (operators[j] == "x" || operators[j] == "/")
            {
                double result = operators[j] == "x"
                    ? numbers[j] * numbers[j + 1]
                    : numbers[j] / numbers[j + 1];

                numbers[j] = result;
                numbers.RemoveAt(j + 1);
                operators.RemoveAt(j);
            }
            else
            {
                j++;
            }
        }
        
        double total = numbers[0];
        for (int k = 0; k < operators.Count; k++)
        {
            if (operators[k] == "+") total += numbers[k + 1];
            else if (operators[k] == "-") total -= numbers[k + 1];
        }

        return total;
    }
}