
public class Medium3
{
    public static void Main()
    {
        List<int[]> inputs = [
            [-2,1,-3,4,-1,2,1,-6,4],
            [1, 2, 3, 4],
            [-3, -1, -5],
            [5, -10, 7, 3],
            [5, -2, 3, -1, 4],
            [1],
        ];
        List<int> solutions = [6,10,-1,10,9,1];

        for (int i = 0; i < inputs.Count; i++)
        {
            int answer = MaxSubarraySum(inputs[i]);
            if (answer != solutions[i])
            {
                Console.WriteLine(i + ". " + false + ": " + answer + " " + solutions[i]);
                continue;
            }
            Console.WriteLine(i + ". " + true);
        }
    }

    private static int MaxSubarraySum(int[] array)
    {
        int sum = 0;
        int maxSum = int.MinValue;
        //LinkedList<int> deque = new LinkedList<int>();

        for(int i = 0; i < array.Length; i ++)
        {
            sum += array[i];
            
            if(sum <= 0)
            {
                //deque = new LinkedList<int>();
                maxSum = array[i] > maxSum ? array[i] : maxSum;
                sum = 0;
                continue;
            }

            if(sum  > maxSum)
            {
                maxSum = sum;
            }
            //deque.AddLast(array[i]);
        }

        return maxSum;
    }
    /// here I tried to think of a solution using sliding window and `LinkedList deque`, but as I was implmenting the idea, I ve noticed that I dont really use the `deque`. So this solution's idea is to drop sequence when the sum becomes negative or zero, but save the maximum sum which was already met. And so, negative sequesnces are removed in the begining while worse sums at the end simply get ignored because maxSum is saved. Time complexity: O(n), space complexity: O(1). If this is a correct solution, then I dont think it can be improved.
}

