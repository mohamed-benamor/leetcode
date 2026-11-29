public class Solution {
  public int AlternatingSum(int[] nums) {
    var solution = 0;
    var flip = false;

    foreach (var num in nums) {
      solution += flip ? -num : num;
      flip = !flip;
    }

    return solution;
  }
}