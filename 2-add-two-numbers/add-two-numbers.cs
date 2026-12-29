/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
public class Solution {
    public ListNode AddTwoNumbers(ListNode l1, ListNode l2) {
        var list = new ListNode(0);
        var current = list;

        while (l1 != null || l2 != null) {
            if (l1 != null) {
                current.val += l1.val;
                l1 = l1.next;
            }

            if (l2 != null) {
                current.val += l2.val;
                l2 = l2.next;
            }

            if (l1 != null || l2 != null) {
                current.next = new ListNode(current.val > 9 ? 1 : 0);
                current.val = current.val > 9 ? current.val - 10 : current.val;
                current = current.next;
            }
        }

        if (current.val > 9) {
            current.next = new ListNode(1);
            current.val = current.val - 10;
        }

        return list;
    }
}