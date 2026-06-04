class MoveAllZerosToEnd
{
    public static int[] MoveZerosToEnd(int[] arr)
    {
        int count = 0;
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] != 0)
            {
                arr[count++] = arr[i];
            }
        }
        while (count < arr.Length)
        {
            arr[count++] = 0;
        }
        return arr;
    }
}