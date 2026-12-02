public class Solution {
  public string TruncateSentence(string s, int k) {
    var words = s.Split(" ");

    return string.Join(" ", words[0..k]);
  }
}