namespace _20._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var outputFile= new StreamWriter("output.txt");
            for(int i =100; i > 0; i--)
            {
                if(i % 2 == 0)
                {
                    outputFile.WriteLine(i);
                }
            }
            outputFile.Close();
        }
    }
}
