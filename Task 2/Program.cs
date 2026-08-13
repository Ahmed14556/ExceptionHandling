namespace Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                 string str = Console.ReadLine();
                 string result = Vowels(str);
                bool isVowels = false;
                for(int i = 0; i < str.Length; i++)
                {
                    if (str[i] == 'a' || str[i] == 'e' || str[i] == 'i' || str[i] == 'o' || str[i] == 'u')
                    {
                        isVowels = true;
                        break;
                    }
                }
                if (isVowels == false)
                {
                    throw new Exception("Not vowels");
                }
            } 
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Finishing");
            }
        }  
        static string Vowels(string str)
        {
            return str;
        }
    }
}
