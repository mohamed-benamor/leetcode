public class Solution {
  public int CountConsistentStrings(string allowed, string[] words) {
    var set = new HashSet<char>(allowed);
    var count = 0;

    foreach (var word in words) {
      bool isConsistent = true;

      foreach (var c in word) {
        if (!set.Contains(c)) {
          isConsistent = false;
          break;
        }
      }

      if (isConsistent) {
        count++;
      }
    }

    return count;
  }
}