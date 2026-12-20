
public class SubstringNoRepeating
{
    public static void Main()
    {
        List<string> inputs = [
            "abcabcbb" ,
            "bbbbb",
            "pwwkew"  ,
            "abba",
            "dvdf" ,
            "tmmzuxt" ,
            "",
        ];
        List<int> solutions = [3,1,3,2,3,5,0];

        for (int i = 0; i < inputs.Count; i++)
        {
            var answer = LongestSubstring(inputs[i]);
            if (!answer.Equals(solutions[i]))
            {
                Console.WriteLine(i + ". " + false + ": " + answer + " " + solutions[i]);
                continue;
            }
            Console.WriteLine(i + ". " + true);
        }
    }

    public static int LongestSubstring(string s)
    {
        int max = 0;
        int left = 0;
        int right = 0;
        HashSet<char> set = new();

        while (right < s.Length)
        {
            if(!set.Contains(s[right]))
            {
                set.Add(s[right]);
                right++;
                max = Math.Max(max, right - left);
                continue;
            }

            while (set.Contains(s[right]))
            {
                set.Remove(s[left]);
                left++;
            }
        }

        return max;
    }

    public static int LongestSubstringSimplyfied(string s)
    {
        int max = 0;
        int left = 0;

        HashSet<char> set = new();

        for (int right = 0; right < s.Length; right++)
        {
            while (set.Contains(s[right]))
            {
                set.Remove(s[left]);
                left++;
            }

            set.Add(s[right]);

            max = Math.Max(max, right - left + 1);
        }

        return max;
    }
}
