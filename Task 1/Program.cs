namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>();
            try
            {
                while (true)
                {
                    int num = Convert.ToInt32(Console.ReadLine());
                    for(int i = 0; i < list.Count; i++)
                    {
                        if(num == list[i])
                        {
                            throw new Exception("Duplicate number");
                        }
                    }
                    list.Add(num);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Finishing");
            }
        }
    }
}
