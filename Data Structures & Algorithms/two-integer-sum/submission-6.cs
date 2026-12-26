public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> c = new();

        for (int i = 0; i < nums.Length; i++){
            if (c.TryGetValue(target - nums[i], out int index)) return new int[] {index, i};
            c.TryAdd(nums[i], i);
        }

        return null;
    }
}
