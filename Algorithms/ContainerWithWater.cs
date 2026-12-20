
public class ContainerWithWater
{
    public static void Main()
    {
        List<int[]> inputs = [
            [6,9,10,6,2,14,5,6],
            [50,52,51],
            [1, 2, 3, 100, 100],
            [1,8,12,2,5,4,8,3,10],
            [1,8,6,2,5,4,8,3,7],
            [1, 1]  ,
            [4, 3, 2, 1, 4] ,
            [1, 2, 1] ,
            [1, 2, 3, 4, 5] ,
            [0, 0, 0]  ,
        ];
        List<int> solutions = [42, 100, 100, 60,49,1,16,2,6,0];

        for (int i = 0; i < inputs.Count; i++)
        {
            var answer = MaxArea(inputs[i]);
            if (!answer.Equals(solutions[i]))
            {
                Console.WriteLine(i + ". " + false + ": " + answer + " " + solutions[i]);
                continue;
            }
            Console.WriteLine(i + ". " + true);
        }
    }

    public static int MaxArea(int[] height)
    {
        int max = 0;
        int left = 0;
        int right = height.Length - 1;

        while (left < right)
        {
            int volume = Math.Min(height[left], height[right]) * (right - left);
            max = Math.Max(volume, max);

            if (height[left] < height[right])
            {
                left++;
            }
            else
            {
                right--;
            }
        }
        return max;
    }

    public static int MaxAreaIncorrect(int[] height)
    {
        int max = 0;
        int left = 0;
        int right = 1;
        bool x = false;
        int mark = 0;

        while (right < height.Length)
        {
            int volume = Math.Min(height[left], height[right]) * (right - left);
            max = Math.Max(volume, max);

            if(height[left] < height[right])
            {
                if (x)
                {
                    int volume2 = Math.Min(height[mark], height[right]) * (right - mark);
                    if (volume2 >= max)
                    {
                        max = volume2;
                        left = mark;
                        mark = right;
                    }
                    if(mark < left)
                        x = false;
                }
                else
                {
                    x = true;
                    mark = right;
                }
            }
            right++;
        }
        return max;
    }
}

