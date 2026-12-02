public class ParkingSystem {
  private readonly int[] parking = new int[3];

  public ParkingSystem(int big, int medium, int small) {
    parking[0] = big;
    parking[1] = medium;
    parking[2] = small;
  }
  
  public bool AddCar(int carType) {
    if (parking[carType - 1] > 0) {
      parking[carType - 1]--;
      return true;
    }

    return false;
  }
}

/**
 * Your ParkingSystem object will be instantiated and called as such:
 * ParkingSystem obj = new ParkingSystem(big, medium, small);
 * bool param_1 = obj.AddCar(carType);
 */