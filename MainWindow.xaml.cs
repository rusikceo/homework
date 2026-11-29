using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Lesson2;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private const string StartExpression = "0";

    // Выражение строится в StringBuilder, а не через string += string:
    // строки неизменяемы, и каждая конкатенация создаёт новый объект.
    private readonly StringBuilder expression = new(StartExpression);

    private StateCalculator state = StateCalculator.Start;

    public MainWindow()
    {
        InitializeComponent();

        mathExpressionTextBlock.Text = expression.ToString();
    }

    enum StateCalculator
    {
        Start,
        LasDigit,
        LasOperator
    }

    private void Button_Add_Digit(object sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            var symbolStr = (string)button.CommandParameter;
            var symbol = symbolStr.First();

            if (char.IsDigit(symbol))
            {
                if (state == StateCalculator.Start)
                {
                    if (symbol == '0')
                    {
                        return;
                    }

                    expression.Clear();
                    expression.Append(symbol);

                    state = StateCalculator.LasDigit;
                }
                else if (state == StateCalculator.LasDigit || state == StateCalculator.LasOperator)
                {
                    expression.Append(symbol);
                    state = StateCalculator.LasDigit;
                }
            }
            else
            {
                if (state == StateCalculator.LasOperator)
                {
                    return;
                }

                expression.Append(symbol);

                state = StateCalculator.LasOperator;
            }

            mathExpressionTextBlock.Text = expression.ToString();
        }
    }

    private void Button_Solve_Expression(object sender, RoutedEventArgs e)
    {
        // Выражение, оканчивающееся оператором ("12+"), посчитать нельзя.
        if (state == StateCalculator.LasOperator)
        {
            return;
        }

        try
        {
            var result = ExpressionCalculator.Evaluate(expression.ToString());

            expression.Clear();
            expression.Append(result.ToString());

            // Результат "0" ведёт себя как начальное состояние (ввод цифры заменяет его),
            // любой другой результат можно продолжать вводить дальше.
            state = result.IsZero ? StateCalculator.Start : StateCalculator.LasDigit;
        }
        catch (DivideByZeroException)
        {
            ShowError("Деление на ноль");
            return;
        }
        catch (FormatException)
        {
            ShowError("Ошибка");
            return;
        }

        mathExpressionTextBlock.Text = expression.ToString();
    }

    private void ShowError(string message)
    {
        expression.Clear();
        expression.Append(StartExpression);
        state = StateCalculator.Start;

        mathExpressionTextBlock.Text = message;
    }
}
