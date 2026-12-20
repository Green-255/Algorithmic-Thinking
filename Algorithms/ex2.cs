
public class ex2
{
    public static void Main()
    {
        List<int[]> inputs = [
            [1, 2, 3, 4, 5],
            [3, 3, 3, 3],
            [1, 2, 3],
            [-2, 2, -1, 1],
        ];
        List<int> targets = [5, 6, 10, 0];
        List<long> solutions = [2,6,0,2];

        for (int i = 0; i < inputs.Count; i++) {
            var answer = CountPairsPreix(inputs[i], targets[i]);
            if (answer != solutions[i])
            {
                Console.WriteLine(i + ". " + false + ": " + answer + " " + solutions[i]);
                continue;
            }
            Console.WriteLine(i + ". " + true);
        }
    }

    private static long CountPairs(int[] nums, int target)
    {
        int count = 0;
        for (int i = 0; i < nums.Count() - 1; i++)
        {
            for (int j = i + 1; j < nums.Count(); j++)
            {
                if (nums[i] + nums[j] == target && i < j)
                {
                    count++;
                }
            }
        }
        return count;
    }

    private static long CountPairsPreix(int[] nums, int target)
    {
        long count = 0;
        Dictionary<int, int> dict = new ();
        for (int i = 0; i < nums.Length; i++)
        {
            if (dict.TryGetValue(target - nums[i], out int frequency)){
                count += frequency;
            }

            if (dict.ContainsKey(nums[i]))
            {
                dict[nums[i]]++;
            }
            else
            {
                dict[nums[i]] = 1;
            }
        }
        return count;
    }

    /// at first I thought of doing a nested double loop because I need to check an element with all following elements. but then I thought what if I simply store visited values and search them by nums[i] - target. so I created an array and a loop with array.Contains(). but then I relised a problem where there can be multiple instances where nums[i]-target is in the array, so the array and array.Contains() turned out to be invalid solution. This was the time I remembered an optimal solution for an excercise that you have came up with in another chat, which used prefixes. So I implemented that here. This switch changed it from time O(n^2) to O(n) and I am also aware that it changed space from O(1) to O(n). if this is the correct solution, I dont think it can be improved.
}
