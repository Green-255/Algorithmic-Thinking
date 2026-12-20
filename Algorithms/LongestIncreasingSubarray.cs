

public class LongestIncreasingSubarrayy
{
    public static void Main()
    {
        List<int[]> inputs = [
            [1, 3, 5, 4, 7],
            [2, 2, 2, 2],
            [5, 4, 3, 2, 1],
            [1, 2, 3, 4, 5],
            [1, 3, 2, 4, 6, 8, 1],
            [],
            [-1,0,-9,-5,0,1,2,3]
        ];
        List<int> solutions = [3,1,1,5,4,0];

        for (int i = 0; i < inputs.Count; i++)
        {
            var answer = LongestIncreasingSubarray(inputs[i]);
            if (answer != solutions[i])
            {
                Console.WriteLine(i + ". " + false + ": " + answer + " " + solutions[i]);
                continue;
            }
            Console.WriteLine(i + ". " + true);
        }
    }

    public static int LongestIncreasingSubarray(int[] nums)
    {
        int count = 1;
        int max = 0;

        if (nums.Length == 1)
            return 1;

        for (int i = 1; i < nums.Length; i++)
        {
            if (nums[i-1] < nums[i])
            {
                count++;
            }
            else
            {
                count = 1;
            }
            max = max < count ? count : max;
        }

        return max;
    }

}
