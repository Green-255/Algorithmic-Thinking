public class MinSubarraySum
{
    public static void Main()
    {
        List<int[]> inputs = [
            [2, 3, 1, 2, 4, 3],
            [1, 4, 4] ,
            [1, 1, 1, 1]    ,
            [1, 2, 3, 4, 5] ,
            [1, 2, 3]   ,
            [10]   ,
        ];
        List<int> ks = [7,4,10,11,6,5];
        List<int> solutions = [2,1,0,3,3,1];

        for (int i = 0; i < inputs.Count; i++)
        {
            var answer = MinSubarrayLength(inputs[i], ks[i]);
            if (!answer.Equals(solutions[i]))
            {
                Console.WriteLine(i + ". " + false + ": " + answer + " " + solutions[i]);
                continue;
            }
            Console.WriteLine(i + ". " + true);
        }
    }
    /// left increments when removing from left satisfies requrement; right moves through all elements. First version has right++ at the start of the loop, which would intuitively look as invalid, but in this case it performs two minor opperations at once: incrementing value of right, allowing it be initialized only once, and incrementing the difference between right and left by 1.

    public static int MinSubarrayLength(int[] nums, int target)
    {
        int left = 0;
        int right = 0;
        int sum = 0;
        int minSize = int.MaxValue;

        while (right < nums.Length)
        {
            sum += nums[right];
            right++;

            if (sum < target)
                continue;

            while (sum - nums[left] >= target)
            {
                sum -= nums[left];
                left++;
            }

            minSize = Math.Min(minSize, right - left);
        }

        return sum >= target ? minSize : 0;
    }
    public static int MinSubarrayLengthSlightlyBetter(int[] nums, int target)
    {
        int left = 0;
        int sum = 0;
        int minSize = int.MaxValue;

        for (int right = 0; right < nums.Length; right++)
        {
            sum += nums[right];

            while (sum >= target)
            {
                minSize = Math.Min(minSize, right - left + 1);

                sum -= nums[left];
                left++;
            }
        }

        return minSize == int.MaxValue ? 0 : minSize;
    }
}
