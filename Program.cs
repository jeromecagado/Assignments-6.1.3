namespace Assignments_6._1._3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] numArray = [0, 1, 0, 3, 1, 2];
            //int[] numArray = [0];
            Console.WriteLine($"[{string.Join(",", MoveZeroes(numArray))}]");
        }

        static int[] MoveZeroes(int[] nums)
        {
            if (nums.Length == 1)
            {
                return nums;
            }

            if (nums.Length < 0)
            {
                return [];
            }

            int j = 0; // keey track of zeroes
            for (int i = 0; i < nums.Length; i++) 
            {
                if (nums[i] != 0)
                {
                    if (i != j)
                    {
                        int temp = nums[j];
                        nums[j] = nums[i];
                        nums[i] = temp;
                    }
                    j++;
                }
            }
            return nums;
        }
    }
}
