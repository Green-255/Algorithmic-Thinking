public class Equilibrium
{
    public static void Main()
    {
        List<int[]> inputs = [
            [1, 7, 3, 6, 5, 6],
            [1, 2, 3],
            [2, 1, -1],
            [0, 0, 0],
            [5],
            [],
            [-1, -1, 0, 1, 1, 0],
        ];
        List<int> solutions = [3, -1, 0, 0, 0,-1, 5];

        for (int i = 0; i < inputs.Count; i++)
        {
            var answer = EquilibriumIndex2(inputs[i]);
            if (answer != solutions[i])
            {
                Console.WriteLine(i + ". " + false + ": " + answer + " " + solutions[i]);
                continue;
            }
            Console.WriteLine(i + ". " + true);
        }
    }

    public static int EquilibriumIndex(int[] nums)
    {
        if (nums.Length < 3)
            return -1;

        int leftSum = nums[0];
        int rightSum = nums.Sum() - leftSum;

        for (int i = 1; i < nums.Length - 1; i++)
        {
            rightSum -= nums[i];
            if (leftSum == rightSum)
            {
                return i;
            }
            leftSum += nums[i];
        }
        return -1;
    }

    public static int EquilibriumIndex2(int[] nums)
    {
        int leftSum = 0;
        int rightSum = nums.Sum();

        for (int i = 0; i < nums.Length; i++)
        {
            rightSum -= nums[i];
            if (leftSum == rightSum)
            {
                return i;
            }
            leftSum += nums[i];
        }
        return -1;
    }

}
