using System.Windows;
using System.Windows.Controls;

namespace Lesson4;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    // Логика очков:
    //  - RadioButton: верный ответ даёт +10, неверный или отсутствие ответа - 0.
    //  - CheckBox: каждый отмеченный верный вариант даёт +10,
    //    каждый отмеченный неверный вариант отнимает 10; за вопрос итог не ниже 0
    //    (иначе можно было бы уйти в минус, отметив всё подряд).
    private const int PointsPerAnswer = 10;

    private int coins = 0;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void Button_Check_Answers(object sender, RoutedEventArgs e)
    {
        coins = 0;

        // Вопросы с одним правильным ответом (RadioButton)
        coins += GetRadioButtonPoints(FirstQuestionCorrectAnswer);
        coins += GetRadioButtonPoints(ThirdQuestionCorrectAnswer);
        coins += GetRadioButtonPoints(FifthQuestionCorrectAnswer);

        // Вопросы с несколькими правильными ответами (CheckBox)
        coins += GetCheckBoxPoints(
            correctAnswers: [SecondQuestionCorrectAnswer1, SecondQuestionCorrectAnswer2, SecondQuestionCorrectAnswer3],
            wrongAnswers: [SecondQuestionWrongAnswer1]);

        coins += GetCheckBoxPoints(
            correctAnswers: [FourthQuestionCorrectAnswer1, FourthQuestionCorrectAnswer2, FourthQuestionCorrectAnswer3],
            wrongAnswers: [FourthQuestionWrongAnswer1]);

        coins += GetCheckBoxPoints(
            correctAnswers: [SixthQuestionCorrectAnswer1, SixthQuestionCorrectAnswer2, SixthQuestionCorrectAnswer3],
            wrongAnswers: [SixthQuestionWrongAnswer1]);

        // Максимум: 3 вопроса с RadioButton по 10 + по 3 верных варианта в 3 вопросах с CheckBox
        const int maxCoins = (3 + 3 * 3) * PointsPerAnswer;

        Result.Text = $"Количество очков: {coins} из {maxCoins}";
    }

    private static int GetRadioButtonPoints(RadioButton correctAnswer)
    {
        return correctAnswer.IsChecked == true ? PointsPerAnswer : 0;
    }

    private static int GetCheckBoxPoints(CheckBox[] correctAnswers, CheckBox[] wrongAnswers)
    {
        var correctChecked = correctAnswers.Count(checkBox => checkBox.IsChecked == true);
        var wrongChecked = wrongAnswers.Count(checkBox => checkBox.IsChecked == true);

        var points = (correctChecked - wrongChecked) * PointsPerAnswer;

        return Math.Max(points, 0);
    }
}
