public class SumOfSubarray
{
    public static void Main()
    {
        List<int[]> inputs = [
            [2, 1, 5, 1, 3, 2],
            [1, 2, 3, 4, 5],
            [-5, -2, -3, -1],
            [5, 2, 8],
            [1, 2, 3],
        ];
        List<int> ks = [3,2,2,1,3];
        List<int> solutions = [9,9,-4,8,6];

        for (int i = 0; i < inputs.Count; i++)
        {
            var answer = MaxSubarraySum(inputs[i], ks[i]);
            if (!answer.Equals(solutions[i]))
            {
                Console.WriteLine(i + ". " + false + ": " + answer + " " + solutions[i]);
                continue;
            }
            Console.WriteLine(i + ". " + true);
        }
    }

    public static int MaxSubarraySum(int[] nums, int k)
    {
        int window = 0;
        for(int i = 0; i < k; i++)
        {
            window += nums[i];
        }
        int max = window;

        for (int i = k; i < nums.Length; i++)
        {
            window = window - nums[i - k] + nums[i];
            max = Math.Max(max, window);
        }

        return max;
    }
}
