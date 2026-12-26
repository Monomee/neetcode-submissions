public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length) return false;
        // Solve1:
        // Dictionary<char, int> c = new();
        // for(int i = 0; i < s.Length; i++){
        //     if (!c.ContainsKey(s[i])) c.Add(s[i], 1);
        //     else c[s[i]] += 1;

        //     if (!c.ContainsKey(t[i])) c.Add(t[i], -1);
        //     else c[t[i]] -= 1;
        // }
        // foreach (var (key, value) in c)
        // {
        //     if (value != 0) return false;
        // }

        // return true;
        
        // Solve2:
        int[] count = new int[26];
        for (int i = 0; i < s.Length; i++){
            count[s[i] - 'a']++;
            count[t[i] - 'a']--;
        }
        foreach (var x in count){
            if (x != 0) return false;
        }
        return true;
    }
}
