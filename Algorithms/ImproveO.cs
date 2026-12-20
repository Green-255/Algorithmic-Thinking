    

public class ImproveO
{
    public static void Main()
    {
        List<int[]> inputs = [
            [2,4,1,3]
            //[4, 2, 9, 1, 5],
            //[-5, -2, 7, 3],
            //[3, 3, 3],
            //[-8, -3],
        ];
        List<int> solutions = [8,6,9,7];

        for (int i = 0; i < inputs.Count; i++)
        {
            var answer = SumExceptSelf(inputs[i]);
            if (answer[i] != solutions[i])
            {
                Console.WriteLine(i + ". " + false + ": " + answer + " " + solutions[i]);
                continue;
            }
            Console.WriteLine(i + ". " + true);
        }
    }

    public static int[] SumExceptSelf(int[] nums)
    {
        int[] result = new int[nums.Length];
        int sum = nums.Sum();
        for (int i = 0; i < nums.Length; i++)
        {
            result[i] = sum - nums[i];
        }

        return result;
    }


    public static int MaxAbsoluteDiff(int[] nums)
    {
        int high = int.MinValue;
        int low = int.MaxValue;

        for (int i = 0; i < nums.Length; i++)
        {
            high = high < nums[i] ? nums[i] : high;
            low = low > nums[i] ? nums[i] : low;
        }

        return high - low;
    }
}
