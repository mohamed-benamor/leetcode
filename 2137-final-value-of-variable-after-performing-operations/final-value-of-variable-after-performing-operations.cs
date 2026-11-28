public class Solution {
  public int FinalValueAfterOperations(string[] operations) {
    var x = 0;

    foreach (var operation in operations) {
      if (operation[1] == '-') {
        x--;
      } else {
        x++;
      }
    }

    return x;
  }
}