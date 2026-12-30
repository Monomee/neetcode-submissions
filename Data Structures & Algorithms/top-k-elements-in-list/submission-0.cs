public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> counts = new();
        PriorityQueue<int, int> topK = new();

        foreach (int num in nums)
        {
            counts.TryGetValue(num, out int c);
            counts[num] = c + 1;
        }

        foreach (var (num, count) in counts) 
        {
            if (topK.Count >= k){
                if (topK.TryPeek(out _, out int min) && count > min){
                    topK.EnqueueDequeue(num, count);
                }
            }else topK.Enqueue(num,count);
        }

        return topK.UnorderedItems.Select(item => item.Element).ToArray();
    }
}
