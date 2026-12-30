public class Solution {
    public int LengthOfLongestSubstring(string s) {
        var map = new Dictionary<char, int>();
        var length = 0;
        var start = 0;

        for (int i = 0; i < s.Length; i++) {
            var c = s[i];

            if (map.TryGetValue(c, out var currentIndex)) {
                start = Math.Max(start, currentIndex + 1);
            }

            map[c] = i;
            length = Math.Max(length, i - start + 1);
        }

        return length;
    }
}
