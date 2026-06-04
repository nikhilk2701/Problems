class MoveElementsByk
{
    public static void MoveElements(int[] arr, int k)
    {
        int n = arr.Length;
        k = k % n; // Handle cases where k is greater than n

        Reverse(arr, 0, n - 1); // Reverse the entire array
        Reverse(arr, 0, k - 1); // Reverse the first k elements
        Reverse(arr, k, n - 1); // Reverse the remaining elements
    }

    private static void Reverse(int[] arr, int start, int end)
    {
        while (start < end)
        {
            int temp = arr[start];
            arr[start] = arr[end];
            arr[end] = temp;
            start++;
            end--;
        }
    }
}