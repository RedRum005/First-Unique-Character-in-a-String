string s = new string("aaaffggryug");


Solution solution = new Solution();
Console.WriteLine(solution.FirstUniqChar(s));
Console.ReadLine();

public class Solution
{
    Dictionary<Char, int> count = new Dictionary<char, int>();

    public int FirstUniqChar(string s)
    {
        foreach (var item in s)
        {
            if (count.ContainsKey(item))
            {
                count[item]++;
            }
            else
            {
                count[item] = 1;
            }
        }

        for (int i = 0; i < s.Length; i++)
        {
            if (count[s[i]] == 1)
            {
                return i;
            }
        }
        return -1;
    }
}