
public class ex1
{
    public static void Main()
    {
        List<int[]> inputs = [
            [4, 7, 2, 9, 9, 5, 3],
            [5, 2, 8, 3],
            [4, 4, 4],
            [-5, -2, -8, -3],
            [1],
            [2, 1, 2],
            [2,int.MinValue],
        ];
        List<int?> solutions = [7, 5, null, -3, null, 1,int.MinValue];

        for (int i = 0; i < inputs.Count; i++) {
            Console.WriteLine(SecondLargesDistinctElementa(inputs[i]) == solutions[i]);
        }
    }

    private static int? SecondLargesDistinctElement(int[] array)
    {
        int max = int.MinValue;
        int? answer = null;
        foreach (int i in array)
        {
            if (i > max)
            {
                answer = max;
                max = i;
            }
            else if (i < max && i > answer)
            {
                answer = i;
            }
        }

        return answer == int.MinValue ? null : answer;
    }
    /// Here I didnt come up with a nice-looking solution, i'm talking specifically about the .MinValue, which is there to solve instances of array with multiple same-value arrays, like [4,4,4,4] or arrays with a single element in it. My goal simply was to use only one loop. Time complexity: O(n), space complexity: O(1).
    private static int? SecondLargesDistinctElementa(int[] array)
    {
        int max = array[0];
        int? answer = null;
        foreach (int i in array)
        {
            if (i > max)
            {
                answer = max;
                max = i;
            }
            else if (i < max && i > answer)
            {
                answer = i;
            }
        }

        return answer;
    }
}
