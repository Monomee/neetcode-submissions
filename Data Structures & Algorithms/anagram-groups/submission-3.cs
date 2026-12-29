public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> gr = new();

        foreach(var s in strs){
            string sorted = ToSortedString(s);
            if (!gr.ContainsKey(sorted)) gr.Add(sorted, new List<string>(){s});
            else gr[sorted].Add(s);
        }

        return gr.Values.ToList();
    }

    public string ToSortedString(string s){
        char[] c = s.ToCharArray();
        Array.Sort(c);
        return new string(c);
    }

    // public bool IsAnagram(string s1, string s2){
    //     if (s1.Length != s2.Length) return false;

    //     int[] s = new int[26];

    //     for (int i = 0; i < s1.Length; i++){
    //         s[s1[i] -'a'] += 1;
    //         s[s2[i] - 'a'] -= 1;
    //     }
    //     for (int i = 0; i < s.Length; i++){
    //         if (s[i] != 0) return false;
    //     }

    //     return true;
    // }
}
