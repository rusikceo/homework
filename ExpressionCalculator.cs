using System.Numerics;

namespace Lesson2;

/// <summary>
/// Разбор и вычисление математического выражения вида "123+123-456/123".
/// Поддерживаются операторы + - * / с обычным приоритетом (* и / выше + и -),
/// пробелы игнорируются, допускается унарный минус в начале ("-5+3").
/// Деление целочисленное, с отбрасыванием дробной части в сторону нуля (как в LeetCode 227).
/// Для вычислений используется BigInteger, поэтому переполнения не бывает
/// при любой длине чисел.
/// Время: O(n), память: O(1) (кроме самих чисел) - без стека.
/// </summary>
public static class ExpressionCalculator
{
    /// <exception cref="FormatException">Выражение некорректно.</exception>
    /// <exception cref="DivideByZeroException">Деление на ноль.</exception>
    public static BigInteger Evaluate(string expression)
    {
        ArgumentNullException.ThrowIfNull(expression);

        BigInteger result = 0;      // сумма уже "закрытых" слагаемых
        BigInteger lastTerm = 0;    // текущее слагаемое (со знаком), в нём накапливаются * и /
        BigInteger number = 0;      // число, которое сейчас читаем
        char operation = '+';       // оператор, стоящий перед числом
        bool hasNumber = false;     // прочитана ли хотя бы одна цифра текущего числа
        bool isStart = true;        // мы ещё до первого значимого символа

        for (var i = 0; i < expression.Length; i++)
        {
            var symbol = expression[i];

            if (char.IsWhiteSpace(symbol))
            {
                continue;
            }

            if (symbol is >= '0' and <= '9')
            {
                number = number * 10 + (symbol - '0');
                hasNumber = true;
                isStart = false;
                continue;
            }

            if (symbol is not ('+' or '-' or '*' or '/'))
            {
                throw new FormatException($"Недопустимый символ '{symbol}' в позиции {i}.");
            }

            if (!hasNumber)
            {
                // Оператор без числа перед ним допустим только как унарный +/- в самом начале.
                if (!isStart || symbol is '*' or '/')
                {
                    throw new FormatException($"Неожиданный оператор '{symbol}' в позиции {i}.");
                }
            }

            Apply(ref result, ref lastTerm, operation, number);

            operation = symbol;
            number = 0;
            hasNumber = false;
            isStart = false;
        }

        if (!hasNumber)
        {
            throw new FormatException("Выражение не может заканчиваться оператором или быть пустым.");
        }

        Apply(ref result, ref lastTerm, operation, number);

        return result + lastTerm;
    }

    private static void Apply(ref BigInteger result, ref BigInteger lastTerm, char operation, BigInteger number)
    {
        switch (operation)
        {
            case '+':
                result += lastTerm;
                lastTerm = number;
                break;
            case '-':
                result += lastTerm;
                lastTerm = -number;
                break;
            case '*':
                lastTerm *= number;
                break;
            case '/':
                if (number.IsZero)
                {
                    throw new DivideByZeroException("Деление на ноль.");
                }

                // BigInteger.Divide отбрасывает дробную часть в сторону нуля.
                lastTerm = BigInteger.Divide(lastTerm, number);
                break;
        }
    }
}
