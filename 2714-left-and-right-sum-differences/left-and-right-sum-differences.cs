public class Solution {
  public int[] LeftRightDifference(int[] nums) {
    var answer = new int[nums.Length];

    for (var i = 1; i < nums.Length; i++) {
      answer[i] = answer[i - 1] + nums[i - 1];
    }

    var right = 0;
    for (var i = nums.Length - 1; i > -1; i--) {
      answer[i] = Math.Abs(right - answer[i]);
      right += nums[i];
    }

    return answer;
  }
}