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
  public ListNode MergeNodes(ListNode head) {
    head = head.next;

    var node1 = head;
    var node2 = node1;

    while (node2 != null) {
      var sum = 0;

      while (node2.val != 0) {
        sum += node2.val;
        node2 = node2.next;
      }

      node1.val = sum;
      node2 = node2.next;
      node1.next = node2;
      node1 = node1.next;
    }

    return head;
  }
}