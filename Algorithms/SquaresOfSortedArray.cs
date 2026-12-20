public class SquaresOfSortedArray
{
    public static void Main()
    {
        List<int[]> inputs = [
            [-7,-3,1,2,5],
            [-4, -1, 0, 3, 10]  ,
            [-5, -3, -1]    ,
            [1, 2, 3]   ,
            [-2, 2, 2, 2, 2],
            []  ,
        ];
        List<int[]> solutions = [[1,4,9,25,49],[0, 1, 9, 16, 100], [1, 9, 25],[1, 4, 9],[4, 4,4,4,4],[]];

        for (int i = 0; i < inputs.Count; i++)
        {
            var answer = SortedSquaresBad(inputs[i]);
            if (!answer.Equals(solutions[i]))
            {
                Console.WriteLine(i + ". " + false + ": " + answer + " " + solutions[i]);
                continue;
            }
            Console.WriteLine(i + ". " + true);
        }
    }

    public static int[] SortedSquaresBad(int[] nums)
    {
        int[] answer = new int[nums.Length];

        int left = 0;
        int right = nums.Length - 1;
        int slot = 0;

        while (left <= right)
        {
            //int sl = nums[left] ^ 2;
            //int sr = nums[right] ^ 2;
            int sl = (int)Math.Pow(nums[left], 2);
            int sr = (int)Math.Pow(nums[right], 2);
            (answer[slot], answer[slot + 1]) = sl > sr ? (sl, sr) : (sr, sl);
            slot += 2;
            left++;
            right--;
        }

        Array.Reverse(answer);
        return answer;
    }

    public static int[] SortedSquaresAlsoBad(int[] nums)
    {
        int[] answer = new int[nums.Length];

        int left = 0;
        int right = nums.Length - 1;
        int slot = 0;

        while (left <= right)
        {
            int sl = (int)Math.Pow(nums[left], 2);
            int sr = (int)Math.Pow(nums[right], 2);

            while (sl > sr)
            {
                answer[slot] = sl;
                slot++;
                left++;
                sl = (int)Math.Pow(nums[left], 2);
            }
            while (sr > sl)
            {
                answer[slot] = sr;
                slot++;
                right--;
                sr = (int)Math.Pow(nums[right], 2);
            }

            if (sl == sr)
            {
                answer[slot] = sl;
                break;
            }

        }

        Array.Reverse(answer);
        foreach (int x in answer)
            Console.Write(x + ",");
        Console.WriteLine();
        return answer;
    }
    public static int[] SortedSquares(int[] nums)
    {
        int[] answer = new int[nums.Length];

        int left = 0;
        int right = nums.Length - 1;
        int slot = nums.Length - 1;

        while (left <= right)
        {
            int sl = (int)Math.Pow(nums[left], 2);
            int sr = (int)Math.Pow(nums[right], 2);

            if (sl > sr)
            {
                answer[slot] = sl;
                left++;
            }
            else
            {
                answer[slot] = sr;
                right--;
            }
            slot--;
        }
        //Array.Reverse(answer);

        //foreach (int x in answer)
        //    Console.Write(x + ",");
        //Console.WriteLine();
        return answer;
    }
}

