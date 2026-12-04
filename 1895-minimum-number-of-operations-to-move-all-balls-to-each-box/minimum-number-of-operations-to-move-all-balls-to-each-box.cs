public class Solution {
  public int[] MinOperations(string boxes) {
    var answer = new int[boxes.Length];
    var balls = 0;
    var moves = 0;

    for (var i = 0; i < boxes.Length; i++) {
      answer[i] += moves;

      if (boxes[i] == '1') {
        balls++;
      }

      moves += balls;
    }

    balls = 0;
    moves = 0;

    for (var i = boxes.Length - 1; i > -1; i--) {
      answer[i] += moves;

      if (boxes[i] == '1') {
        balls++;
      }

      moves += balls;
    }

    return answer;
  }
}