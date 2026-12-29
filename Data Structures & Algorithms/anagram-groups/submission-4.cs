public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> gr = new();

        foreach(var s in strs){
            string sorted = ToSortedString(s);
            if (!gr.TryGetValue(sorted, out var list))
                gr[sorted] = list = new List<string>();
            list.Add(s);
        }

        return gr.Values.ToList();
    }

    public string ToSortedString(string s){
        char[] c = s.ToCharArray();
        Array.Sort(c);
        return new string(c);
    }
}
