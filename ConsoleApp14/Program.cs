Money m1 = new Money(10, 70);
Money m2 = new Money(5, 50);

Money m3 = m1 + m2;

Console.WriteLine($"{m3.Rubles} рублей {m3.Kopecks} копеек");
class Money
{
    public int Rubles;
    public int Kopecks;

    public Money(int rubles, int kopecks)
    {
        this.Rubles = rubles;
        this.Kopecks = kopecks;
    }

    public static Money operator +(Money a, Money b)
    {
        int TotalKopecks = a.Kopecks + b.Kopecks;
        int rubles = a.Rubles + b.Rubles;

        if (TotalKopecks >= 100)
        {
            rubles += TotalKopecks / 100;
            TotalKopecks %= 100;
        }
        return new Money(rubles, TotalKopecks);
    }
}