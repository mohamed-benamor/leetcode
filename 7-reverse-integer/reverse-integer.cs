public class Solution {
    public int Reverse(int x) {
        var target = 0;

        while (x != 0) {
            var digit = x % 10;

            if (target > int.MaxValue / 10 || (target == int.MaxValue / 10 && digit > 7)) {
                return 0;
            }

            if (target < int.MinValue / 10 || (target == int.MinValue / 10 && digit < -8)) {
                return 0;
            }

            target = target * 10 + digit;
            x /= 10;
        }

        return target;
    }
}