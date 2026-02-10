namespace _12_4_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int size = 5;
            Student myClass = new Student(size);
            myClass[1] = "陳會安";
            myClass[3] = "陳允傑";
            myClass[4] = "江小魚";
            string output = "";
            for (int i = 0; i < size; i++)
            {
                output += myClass[i] + "\n";
            }
            Console.WriteLine(output);
            Console.Read();
        }
    }
}
