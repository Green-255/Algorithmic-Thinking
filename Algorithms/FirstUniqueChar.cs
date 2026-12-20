public class FirstUniqueChar
{
    public static void Main()
    {
        List<string> inputs = [
            "leetcode",
            "loveleetcode",
            "aabb",
            "a",
            "aabbc",
            "",
        ];
        List<int> solutions = [0,2,-1,0,4,-1];

        for (int i = 0; i < inputs.Count; i++)
        {
            var answer = FirstUniqueCharacter(inputs[i]);
            if (answer != solutions[i])
            {
                Console.WriteLine(i + ". " + false + ": " + answer + " " + solutions[i]);
                continue;
            }
            Console.WriteLine(i + ". " + true);
        }
    }

    public static int FirstUniqueCharacter(string s)
    {
        Dictionary<char, int> dict = new ();

        foreach(char symbol in s)
        {
            if (dict.ContainsKey(symbol))
            {
                dict[symbol]++;
            }
            else
            {
                dict.Add(symbol, 1);
            }
        }

        for (int i = 0; i < s.Length; i++)
        {
            if (dict[s[i]] == 1)
                return i;
        }

        return -1;
    }

}
