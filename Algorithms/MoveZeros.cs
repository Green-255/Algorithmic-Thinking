public class MoveZeros
    {
        public static void Main()
        {
            List<int[]> inputs = [
                [1,2,3,0,2,0,0,5,5,6,6,8],
                [0, 0, 1],
                [1, 2, 3],
                [0, 0, 0],
                [0, -2, 0, 5, -1],
                [],
                [0,0,0,5,5,5]
            ];

            for (int i = 0; i < inputs.Count; i++)
            {
                MoveZeroesOptimal(inputs[i]);
                foreach (int x in inputs[i])
                    Console.Write(x + ",");
                Console.WriteLine();
        }
        }

    public static void MoveZeroes(int[] nums)
    {
        int left = 0;
        int right = 1;
        int gap = 0;

        while (left + gap < nums.Length)
        {
            while (nums[left] != 0)
            {
                left++;
                if (left == nums.Length)
                    return;
            }

            right = left + gap;

            do
            {
                right++;
                if (right >= nums.Length)
                    return;
            } while (nums[right] == 0);

            nums[left] = nums[right];
            nums[right] = 0;
            gap = right - left - 1;
            left++;
        }
    }

    public static void MoveZeroesOptimal(int[] nums)
    {
        int write = 0;

        for (int read = 0; read < nums.Length; read++)
        {
            if (nums[read] != 0)
            {
                (nums[write], nums[read]) =
                    (nums[read], nums[write]);

                write++;
            }
        }
    }

    public static void MoveZeroesS(int[] nums)
    {
        int[] arr = new int[nums.Length];
        int i = 0;

        foreach (int num in nums)
        {
            if(num != 0) {
                arr[i] = num; i++;
            }

        }
        arr.CopyTo(nums);

        foreach (int x in nums)
            Console.Write(x + ",");
        Console.WriteLine();
    }
}

