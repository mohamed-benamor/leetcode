public class Solution {
  public int MinElement(int[] nums) {
    var min = int.MaxValue;

    for (var i = 0; i < nums.Length; i++) {
      var sum = 0;

      while (nums[i] > 0) {
        sum += nums[i] % 10;
        nums[i] /= 10;
      }

      min = Math.Min(min, sum);
    }

    return min;
  }
}