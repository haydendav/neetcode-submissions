public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var groups = new Dictionary<string, List<string>>();

        foreach(string str in strs) {
            int[] count = new int[26];

            foreach(char c in str) {
                count[c - 'a']++;
            }

            string key = string.Join(",", count);

            if (groups.ContainsKey(key)) {
                groups[key].Add(str);
            } else {
                groups[key] = new List<string>() { str };
            }
        }

        return groups.Values.ToList();
    }
}
