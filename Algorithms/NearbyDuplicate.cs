public class NearbyDuplicate
{
    public static void Main()
    {
        List<int[]> inputs = [
            [1,2,3,1,5],
            [1, 2, 3, 1],
            [1, 2, 3, 1],
            [1, 0, 1, 1],
            [1, 2, 3, 1, 2, 3],
            [1, 1],
            [1, 1],
            [],
        ];
        int[] ks = [3,3,2,1,2,0,1,5];
        bool[] solutions = [true,true, false,true,false,false,true,false];

        for (int i = 0; i < inputs.Count; i++)
        {
            var answer = ContainsNearbyDuplicateSlidingWindowHashSet(inputs[i], ks[i]);
            if (answer != solutions[i])
            {
                Console.WriteLine(i + ". " + false + ": " + answer + " " + solutions[i]);
                continue;
            }
            Console.WriteLine(i + ". " + true);
        }
    }

    public static bool ContainsNearbyDuplicateFixedK(int[] nums, int k)
    {
        if(k==0) return false;

        for (int i = 0; i < nums.Length - k; i++)
        {
            if(nums[i] == nums[i + k])
            {
                return true;
            }
        }
        return false;
    }


    public static bool ContainsNearbyDuplicateSlidingWindowHashSet(int[] nums, int k)
    {
        HashSet<int> set = new();

        for (int i = 0; i < nums.Length; i++)
        {
            if (!set.Add(nums[i]))
                return true;

            if (i >= k)
                set.Remove(nums[i - k]);
        }

        return false;
    }


    public static bool ContainsNearbyDuplicateDictionary(int[] nums, int k)
    {
        Dictionary<int, int> dict = new();

        for (int i = 0; i < nums.Length; i++)
        {
            if (dict.TryGetValue(nums[i], out int previousIndex))
            {
                if (i - previousIndex <= k)
                    return true;
            }

            dict[nums[i]] = i;
        }

        return false;
    }
}
