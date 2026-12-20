public class TwoSum
{
    public static void Main()
    {
        List<int[]> inputs = [
            [2,7,11,15],
            [3, 2, 4],  
            [3, 3],
            [-1, -3, 4, 5],
            [1, 2, 3], 
            [5],
        ];
        int[] targets = [9,6,6,2,10,10];
        List<int[]> solutions = [[0,1], [1, 2], [0, 1], [1, 3], [], []];

        for (int i = 0; i < inputs.Count; i++)
        {
            var answer = TwoSumAlgorithm(inputs[i], targets[i]);
            Console.WriteLine(i + ". "+ string.Join(',', answer) + " | " + string.Join(',', solutions[i]));
        }
    }

    public static int[] TwoSumAlgorithm(int[] nums, int target)
    {
        Dictionary<int, int> dict = new ();

        for (int i =0; i < nums.Length; i++)
        {
            dict[nums[i]] = i;
        }

        for(int i = 0; i < nums.Length; i++)
        {
            int pair = target - nums[i];
            if (dict.ContainsKey(pair) && dict[pair] != i)
            {
                return [i, dict[pair]];
            }
        }

        return [];
    }

    public static int[] TwoSumBetter(int[] nums, int target)
    {
        Dictionary<int, int> dict = new();

        for (int i = 0; i < nums.Length; i++)
        {
            int pair = target - nums[i];

            if (dict.TryGetValue(pair, out int index))
            {
                return [index, i];
            }

            dict[nums[i]] = i;
        }

        return [];
    }
}

