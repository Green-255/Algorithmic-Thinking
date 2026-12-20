
public class GroupAnagrams
{
    public static void Main()
    {
        List<string[]> inputs = [
            ["eat", "tea", "tan", "ate", "nat", "bat",],
            ["a"],
            ["", ""], 
            ["ab", "ba", "abc", "cab"],
            ["aab", "aba", "abb"],
        ];
        List<List<string[]>> solutions = [[["eat","tea","ate"], ["tan","nat"], ["bat"]], [["a"]], [["", ""]], [["ab", "ba"], ["abc", "cab"]], [["aab", "aba"], ["abb"]]];

        for (int i = 0; i < inputs.Count; i++)
        {
            var answer = Anagrams(inputs[i]);
            if (!answer.Equals(solutions[i]))
            {
                Console.WriteLine(i + ". " + false + ": " + answer + " " + solutions[i]);
                continue;
            }
            Console.WriteLine(i + ". " + true);
        }
    }
    public static IList<IList<string>> Anagrams(string[] strs)
    {
        Dictionary<(int,int), string[]> dict = new();
        foreach (string str in strs)
        {
            int len = str.Length;
            int sum = 0;
            sum = str.Sum(c=>c);
            //foreach(char c in str)
            //{
            //    sum += c;
            //}


            if (dict.ContainsKey((len, sum)))
            {
                dict[(len,sum)].Append(str);
            }
            else
            {
                dict[(len, sum)] = [str];
            }
        }

        IList<IList<string>> list = new List<IList<string>>();
        foreach (string[] str in dict.Values)
        {
            list.Append(str);
        }

        return list;
    }


    public static IList<IList<string>> GroupAnagramsDict(string[] strs)
    {
        Dictionary<string, IList<string>> dict = new();

        foreach (string str in strs)
        {
            char[] chars = str.ToCharArray();
            Array.Sort(chars);

            string key = new string(chars);

            if (!dict.ContainsKey(key))
            {
                dict[key] = new List<string>();
            }

            dict[key].Add(str);
        }

        return dict.Values.ToList();
    }

    public static IList<IList<string>> GroupAnagramsDictFrequesncy(string[] strs)
    {
        Dictionary<string, IList<string>> dict = new();

        foreach (string str in strs)
        {
            int[] frequency = new int[26];

            foreach (char c in str)
            {
                frequency[c - 'a']++;
            }

            string key = string.Join(",", frequency);

            if (!dict.ContainsKey(key))
            {
                dict[key] = new List<string>();
            }

            dict[key].Add(str);
        }

        return dict.Values.ToList();
    }
}
