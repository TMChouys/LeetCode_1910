namespace LeetCode_1910
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("輸入字串:");
            string str1 = Console.ReadLine();

            Console.WriteLine("輸入欲剔除的字串:");
            string str2 = Console.ReadLine();

            Console.WriteLine("剔除後的完整字串:");
            Console.WriteLine(RemoveOccurrences(str1, str2));
        }

        static string RemoveOccurrences(string s, string part)
        {
            while (s.Contains(part))
            {
                int index = s.IndexOf(part);
                s = s.Remove(index, part.Length);
            }
            return s;
        }
    }
}
