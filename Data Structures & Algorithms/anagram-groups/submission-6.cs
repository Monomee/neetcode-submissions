public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> gr = new();
        

        foreach(var s in strs){
            string str = ToUniqueString(s);
            if (!gr.TryGetValue(str, out var list))
                gr[str] = list = new List<string>();
            list.Add(s);
        }

        return gr.Values.ToList();
    }

    public string ToUniqueString(string s){
        int[] a = new int[26];
        for(int i = 0; i < s.Length; i++) a[s[i] - 'a']++;
        return string.Join("*", a);
    }
}
