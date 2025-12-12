MainCalculator();


double CalculateEngine(double argOperand1, string argOp, double argOperand2)
{
    if ((argOp == "/" || argOp == "%") && argOperand2 == 0)
    {
        throw new DivideByZeroException("Can not didvide or module by zero.");
    }


    double result = argOp switch
    {
        "+" => argOperand1 + argOperand2,
        "-" => argOperand1 - argOperand2,
        "*" => argOperand1 * argOperand2,
        "/" => argOperand1 / argOperand2,

        "%" => argOperand1 % argOperand2,
        _ => throw new InvalidOperationException("Invalid operator provided!")

    };

    return result;

}

double ValidateNumberInput(string input)
{
    if (!double.TryParse(input, out double number))
    {
        throw new FormatException("invalid number input! value not in a correct format.");
    }


    return number;
}




void MainCalculator()
{
    Console.Title = "Calculator Console App (CCA)";
    Console.WriteLine("Welcome to my simple calculator app");

    bool flag = true;

    do
    {
        try
        {
            Console.Write(" Enter your first operand :");
            double firstOperand = ValidateNumberInput(Console.ReadLine()!);

            Console.Write(" Enter an operator :");
            string op = Console.ReadLine()!;

            Console.Write(" Enter your second operand :");
            double secondOperand = ValidateNumberInput(Console.ReadLine()!);

            double result = CalculateEngine(firstOperand, op, secondOperand);
            Console.WriteLine($"{firstOperand} {op} {secondOperand} = {result}");

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        string choice = string.Empty;

        do
        {
            Console.Write("Do you want to perform another calculation? (y/n)! :");
            choice = Console.ReadLine()!.Trim().ToLower();
        } while (choice is not "y" && choice is not "n");

        flag = choice == "y";

    } while (flag);

    Console.WriteLine("Press any key to esit.....");
    Console.ReadKey();
    Console.WriteLine($"Thank you for using our simple calculator app .....Goodbye!");

}