public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        var map = new Dictionary<int, int>();

        map[nums[0]] = 0;

        for (var i = 1; i < nums.Length; i++) {
            var diff = target - nums[i];

            if (map.TryGetValue(diff, out int val)) {
                return [val, i];
            }

            map[nums[i]] = i;
        }

        return [-1, -1];
    }
}