class ReverseArray
{
    public static void ReverseArrayinPlace<T>(T[] arr)
    {
        int left = 0;
        int right = arr.Length - 1;
        while (left < right)
        {
            T temp = arr[left];
            arr[left] = arr[right];
            arr[right] = temp;
            left++;
            right--;
        }
        Console.WriteLine(string.Join(", ", arr));
    }

    public static T[] ReverseArrayUsingNewArray<T>(T[] arr)
    {
        T[] reversedArr = new T[arr.Length];
        for (int i = 0; i < arr.Length; i++)
        {
            reversedArr[i] = arr[arr.Length - 1 - i];
        }
        return reversedArr;
    }
}