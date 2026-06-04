class MergeTwoSortedArrays
{
    public static int[] MergeSortedArrays(int[] arr1, int[] arr2)
    {
        int i = 0, j = 0, k = 0;
        int[] mergedArray = new int[arr1.Length + arr2.Length];

        while (i < arr1.Length && j < arr2.Length)
        {
            if (arr1[i] < arr2[j])
            {
                mergedArray[k++] = arr1[i++];
            }
            else
            {
                mergedArray[k++] = arr2[j++];
            }
        }

        while (i < arr1.Length)
        {
            mergedArray[k++] = arr1[i++];
        }

        while (j < arr2.Length)
        {
            mergedArray[k++] = arr2[j++];
        }

        return mergedArray;
    }
}