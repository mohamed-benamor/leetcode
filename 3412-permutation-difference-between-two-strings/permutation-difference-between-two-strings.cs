public class Solution {
  public int FindPermutationDifference(string s, string t) {
    var alphabet = new int[26];
    var solution = 0;

    for (var i = 0; i < t.Length; i++) {
      alphabet[t[i] - 'a'] = i;
    }

    for (var i = 0; i < s.Length; i++) {
      solution += Math.Abs(i - alphabet[s[i] - 'a']);
    }

    return solution;
  }
}