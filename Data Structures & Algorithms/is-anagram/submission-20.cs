public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length) return false;
        // Solve1:
        Dictionary<char, int> c = new();
        for(int i = 0; i < s.Length; i++){
            if (!c.ContainsKey(s[i])) c.Add(s[i], 1);
            else c[s[i]] += 1;

            if (!c.ContainsKey(t[i])) c.Add(t[i], -1);
            else c[t[i]] -= 1;
        }
        foreach (var (key, value) in c)
        {
            if (value != 0) return false;
        }

        return true;
        // Solve2:
    }
}
