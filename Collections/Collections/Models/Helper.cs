namespace Collections.Models
{
    public static class Helper
    {
        public static void GetAllNum(this List<int> nums)
        {
            foreach (var item in nums)
            {
                Console.WriteLine(item);

            }

        }
    }
}
