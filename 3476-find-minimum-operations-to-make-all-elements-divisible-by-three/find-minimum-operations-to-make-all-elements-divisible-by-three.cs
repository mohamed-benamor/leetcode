public class Solution {
  public int MinimumOperations(int[] nums) {
    var operations = 0;

    foreach (var num in nums) {
      if (num % 3 != 0) {
        operations++;
      }
    }

    return operations;
  }
}