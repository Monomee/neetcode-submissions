
public class Solution {
    public bool hasDuplicate(int[] nums) {
       if (nums.Length <= 0 || nums == null) return false;

       HashSet<int> c = new();
       for (int i = 0; i < nums.Length; i++){
            if (c.Contains(nums[i])) return true;
            else c.Add(nums[i]);
       }

        return false;
    }
}