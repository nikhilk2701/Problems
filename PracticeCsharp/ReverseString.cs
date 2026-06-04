using System.Text;
public class ReverseString
{
    public static string ReverseStringRecursive(string str)
    {
        if (str.Length <= 1) return str;
        return ReverseStringRecursive(str.Substring(1)) + str[0];
    }
    public static string ReverseStringIterative(string str)
    {
        char[] charArray = str.ToCharArray();
        Array.Reverse(charArray);
        return new string(charArray);
    }

    public static string ReverseStringUsingStack(string str)
    {
        Stack<char> stack = new Stack<char>();
        foreach (char c in str)
        {
            stack.Push(c);
        }
        char[] reversedArray = new char[str.Length];
        for (int i = 0; i < reversedArray.Length; i++)
        {
            reversedArray[i] = stack.Pop();
        }
        return new string(reversedArray);
    }

    public static string ReverseStringUsingStringBuilder(string str)
    {

        StringBuilder sb = new StringBuilder();
        for (int i = str.Length - 1; i >= 0; i--)
        {
            sb.Append(str[i]);
        }
        return sb.ToString();
    }
}