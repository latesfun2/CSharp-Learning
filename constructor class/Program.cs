class Money
{
    int rub;
    int kop;

    public Money(string amount, string unit)
    {
        int number = int.Parse(amount);

        if (number >= 0)
        {
            if (unit == "р.")
            {
                rub = number;
            }
            else if (unit == "коп.")
            {
                if (number > 99)
                {
                    rub = (number / 100);
                    kop = (number % 100);
                }
                else
                    kop = number;
            }
            else
                Console.WriteLine();
        }
        else Console.WriteLine("Не может быть отрицательным!");
    }

    public Money(string amount1, string unit1, string amount2, string unit2)
    {
        int number1 = int.Parse(amount1);
        int number2 = int.Parse(amount2);

        if (number1 >= 0 && number2 >= 0)
        {
            if (unit1 == "коп." && unit2 == "р.")
            {
                Console.WriteLine("Рубли и копейки перепутаны местами!");
            }
            else
            {
                rub = number1;

                if (number2 > 99)
                {
                    rub += (number2 / 100);
                    kop = (number2 % 100);
                }
                else
                    kop = number2;
            }
        }
        else Console.WriteLine("Не может быть отрицательным!");
    }

    public static Money Sum(Money a, Money b)
    {
        int total1 = a.rub * 100 + a.kop;
        int total2 = b.rub * 100 + b.kop;

        int sum = total1 + total2;
        return new Money(sum.ToString(), "коп.");
    }

    public static Money Difference(Money a, Money b)
    {
        int total1 = a.rub * 100 + a.kop;
        int total2 = b.rub * 100 + b.kop;

        int sum = total1 - total2;
        return new Money(sum.ToString(), "коп.");
    }

    public void Print() 
    { 
        if (rub != 0)
            Console.WriteLine($"{rub} р. {kop} коп."); 
        else
            Console.WriteLine($"{kop} коп.");
    }

    public void PrintTransferCost(double commission)
    {
        double total = rub * 100 + kop;
        total += total * commission;
        Money result = new Money(Math.Round(total, 0).ToString(), "коп.");
        result.Print();
    }
}
