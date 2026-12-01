public class Solution {
  public string ConvertDateToBinary(string date) {
    var dateParts = date.Split("-");

    for (var i = 0; i < dateParts.Length; i++) {
      dateParts[i] = int.Parse(dateParts[i]).ToString("B");
    }

    return string.Join("-", dateParts);
  }
}