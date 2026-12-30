public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        // Solve 1
        // Dictionary<int, int> freq = new();
        // PriorityQueue<int, int> topK = new();

        // foreach (int num in nums)
        // {
        //     freq.TryGetValue(num, out int c);
        //     freq[num] = c + 1;
        // }

        // foreach (var (num, count) in freq) 
        // {
        //     if (topK.Count >= k){
        //         if (topK.TryPeek(out _, out int min) && count > min){
        //             topK.EnqueueDequeue(num, count);
        //         }
        //     }else topK.Enqueue(num,count);
        // }

        // return topK.UnorderedItems.Select(item => item.Element).ToArray();

        // Solve 2
        Dictionary<int, int> freq = new();
        List<int>[] bucket = new List<int>[nums.Length];

        foreach(int n in nums){
            freq.TryGetValue(n, out int count);
            freq[n] = count + 1;
        }

        foreach (var (num, count) in freq){
            (bucket[count - 1] ??= new List<int>()).Add(num);
        }

        int[] result = new int[k];
        for (int i = bucket.Length - 1; i >= 0; i--){
            if (bucket[i] == null || bucket[i].Count == 0) continue;
            foreach(int r in bucket[i]){
                if (k > 0){
                    result[k - 1] = r;
                    k--;
                }else return result;
            }
        }

        return result;
    }
}
