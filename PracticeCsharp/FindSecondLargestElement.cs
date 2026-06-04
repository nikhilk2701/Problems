class FindSecondLargestEelement
{
    public static int FindSecondLargest(int[] arr)
    {
        int largest = int.MinValue;
        int secondLargest = int.MinValue;

        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] > largest)
            {
                secondLargest = largest;
                largest = arr[i];
            }
            else if (arr[i] > secondLargest && arr[i] != largest)
            {
                secondLargest = arr[i];
            }
        }
        return secondLargest;
    }
}