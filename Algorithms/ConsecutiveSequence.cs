
public class ConsecutiveSequence
{
    public static void Main()
    {
        List<int[]> inputs = [
            [100, 4, 200, 1, 3, 2],
            [0, 3, 7, 2, 5, 8, 4, 6, 0, 1],
            [1, 2, 2, 3],
            [1, 2, 3,4],
            [5, 10, 15],
            [],
            [-3, -1, -2, 5],
        ];
        List<int> solutions = [4,9,3,4,1,0,3];

        for (int i = 0; i < inputs.Count; i++)
        {
            var answer = LongestConsecutiveNlogN(inputs[i]);
            if (answer != solutions[i])
            {
                Console.WriteLine(i + ". " + false + ": " + answer + " " + solutions[i]);
                continue;
            }
            Console.WriteLine(i + ". " + true);
        }
    }

    public static int LongestConsecutiveNlogN(int[] nums)
    {
        int count = 1;
        int biggest = 1;

        if (nums.Length == 0)
            return 0;

        Array.Sort(nums);

        for (int i = 1; i < nums.Length; i++)
        {
            if (nums[i] == nums[i - 1])
                continue;

            if (nums[i] - nums[i - 1] == 1)
            {
                count++;
                biggest = biggest < count ? count : biggest;
            }
            else
                count = 1;
        }

        return biggest;
    }


    public static int LongestConsecutive(int[] nums)
    {
        bool[] arr = new bool[2000000000];

        foreach(int num in nums)
            arr[num+1000000000] = true;

        int count = 0;
        int maxCount = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i])
            {
                count++;
                maxCount = maxCount < count ? count : maxCount;
            }
            else
            {
                count = 0;
            }
        }
        return maxCount;
    }

    public static int LongestConsecutiveOptimal(int[] nums)
    {
        HashSet<int> set = new(nums);

        int maxCount = 0;

        foreach (int num in set)
        {
            if (set.Contains(num - 1))
                continue;

            int current = num;
            int count = 1;

            while (set.Contains(current + 1))
            {
                current++;
                count++;
            }

            maxCount = Math.Max(maxCount, count);
        }

        return maxCount;
    }
}
