public class ArrayIntersection
{
    public static void Main()
    {
        List<int[]> inputs1 = [
            [1, 2, 2, 1],
            [4, 9, 5],
            [1, 2],
            [],
        ];
        List<int[]> inputs2 = [
            [2, 2],
            [9, 4, 9, 8, 4],
            [3, 4],
            [1, 2],
        ];
        List<List<int>> solutions = [[2],[4,9],[],[]];

        for (int i = 0; i < inputs1.Count; i++)
        {
            var answer = Intersection(inputs1[i], inputs2[i]);
            if (answer.Equals(solutions[i]))
            {
                Console.WriteLine(i + ". " + false + ": " + answer + " " + solutions[i]);
                continue;
            }
            Console.WriteLine(i + ". " + true);
        }
    }

    public static int[] Intersection(int[] nums1, int[] nums2)
    {
        HashSet<int> h1 = new HashSet<int>(nums1);
        HashSet<int> h2 = new HashSet<int>(nums2);
        h1.IntersectWith(h2);

        return h1.ToArray();
    }

}
