// See https://aka.ms/new-console-template for more information
using System.Text;

class Program
{
    public static void Main()
    {
        //reverse();
        //RemoveDuplicate();
        //AllCharPrint();
         RemoveDuplicates();
        //ReverseString();
        //even();
        //occurrence();
        //reverseint();
        //fibonacci();
        // prime();
        //palindrome();
        //secondlargestNo();

        string input = "This is vikash Kumar";
        string[] arr = input.Split(' ');
        string output = string.Empty;

        for (int i = 0; i < arr.Length; i++)
        {
            //for (int j = arr[i].Length-1; j >= 0; j--)
            //{
            //    output += arr[i][j];
            //}
            output+= ReverseStringEachWord(arr[i])+" ";
        }
        Console.WriteLine(output);
    }
    public static string ReverseStringEachWord(string str)
    {
        string output = string.Empty;
        for (int i = str.Length - 1; i >= 0; i--)
        {
            output += str[i];
        }
        return output;
    }
    public static void secondlargestNo()
    {
        int[] input = { 5,20, 15, 30, 6, 40, 40 };
        int max1, max2;
        max1 = max2 = input[0];
        for (int i = 1; i < input.Length; i++)
        {
            if (input[i] > max1)
            {
                max2 = max1;
                max1 = input[i];
            }

            //else if (input[i] > max2)
            //{
            //    max2 = input[i];
            //}
        }   
        Console.WriteLine(max1);
        Console.WriteLine(max2);

       // var output= input.Distinct().OrderByDescending(x => x).Take(2).Skip(1).ToArray();
      // Console.WriteLine(output);
    }

    //Reverse string program
    public static void reverse()
    {
        string input = "Vikash";
        //string input1 = "this is my interview";
        //char[] chars = input.ToCharArray();
        string output = string.Empty;
        for (int i = input.Length - 1; i >= 0; i--)
        {
            output += input[i];
        }

        Console.WriteLine(output);

    }

    //Reverse each word of the string
    public static void ReverseString()
    {
        string input = "This is vikash Kumar";
        string output = string.Empty;

        output = string.Join(' ', input.Split(' ').Select(x => new string(x.Reverse().ToArray())));
        Console.WriteLine(output);
    }

    //Reverse int[]
    public static void reverseint()
    {
        int[] input = { 1, 2, 3, 4, 5 };
        int[] output = new int[input.Length];
        for (int i = 0; i < input.Length; i++)
        {
            output[i] = input[input.Length - i - 1];
        }
        foreach (var item in output)
        {
            Console.WriteLine(item);
        }
    }
    //remove duplicate from sting
    public static void RemoveDuplicate()
    {
        string input = " Welcome to the Interview";
        char[] arr = input.ToCharArray();
        string output = string.Empty;
        for (int i = 0; i < arr.Length; i++)
        {
            if (!output.Contains(arr[i]))
            {
                output += arr[i];
            }
        }
        Console.WriteLine(output);
    }

    //Remove Duplicates from int[]
    public static void RemoveDuplicates()
    {
        int[] input = { 1, 2, 1, 2, 5, 4, 5, 6, 4, 3 };
        Array.Sort(input);
        int[] output = new int[input.Length];
        int j = 0;
        for (int i = 0; i < input.Length - 1; i++)
        {
            if (input[i] != input[i + 1])
            {   
                output[j++] = input[i];
            }
        }
        output[j++] = input[input.Length - 1];
        foreach (int item in output)
        {
            Console.WriteLine(item);
        }
    }

    // print all posible sub string
    public static void AllCharPrint()
    {
        string input = "ABCD";
        char[] chars = input.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            StringBuilder stringBuilder = new StringBuilder();
            for (int j = i; j < chars.Length; j++)
            {
                stringBuilder.Append(chars[j]);
                Console.WriteLine(stringBuilder.ToString());
            }

        }

    }

    //print char occurrence
    public static void occurrence()
    {
        string input = "occurrence";
        char[] chars = input.ToCharArray();
        Dictionary<char, int> dict = new Dictionary<char, int>();
        foreach (var item in chars)
        {
            if (!dict.ContainsKey(item))
            {
                dict.Add(item, 1);
            }
            else
            {
                dict[item]++;
            }
        }

        foreach (var item in dict)
        {
            Console.WriteLine("{0}-{1}", item.Key, item.Value);
        }
    }

    //print even number
    public static void even()
    {
        for (int i = 0; i < 10; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i);
            }
        }
    }

    //print fibonacci series
    public static void fibonacci()
    {
        int a = 0;
        int b = 1;
        int c;
        for (int i = 0; i < 10; i++)
        {
            c = a + b;
            Console.WriteLine(c);
            a = b;
            b = c;
        }

    }

    //Print prime number
    public static void prime()
    {
        for (int number = 1; number <= 10; number++)
        {
            int count = 0;
            for (int i = 1; i <= number; i++)
            {
                if (number % i == 0)
                {
                    count++;
                }
            }

            if (count == 2)
            {
                Console.WriteLine("prime number :{0}", number);
            }
        }
    }
    //check two string are palindrome
    public static void palindrome()
    {
        string input = "radar";
        int input1 = 121;
        string input2 = input1.ToString();
        char[] chars1 = input2.ToCharArray();
        char[] chars = input.ToCharArray();
        string output = string.Empty;
        for (int i = chars1.Length - 1; i >= 0; i--)
        {
            output += chars1[i];
        }
        if (input2 == output)
        {
            Console.WriteLine("Palindrome");
        }
        else
        {
            Console.WriteLine("Not Palindrome");
        }

    }
}




