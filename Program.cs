class Program
{
    static void Main(string[] args)
    {

        int[] intArray = { 1, 2, 3, 4, 5 };
        double[] doubleArray = { 1.1, 2.2, 3.3, 4.4, 5.5 };
        string[] stringArray = { "martin", "line", "thomas", "iselin" };

        displayElements(intArray);
        displayElements(doubleArray);
        displayElements(stringArray);

        Console.ReadKey();

    }
    public static void displayElements<T>(T[] array)
    {
        foreach (T element in array)
        {
            Console.Write(element + " ");

        }
        Console.WriteLine();
    }
}



