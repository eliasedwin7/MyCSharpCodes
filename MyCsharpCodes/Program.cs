using System.Text;
using MyCsharpCodes;



class Program {

    static void Main(string[] args) {
        string str1 = "abc";
        string str2 = "123456";
        string result = Utilities.mergeStrings(str1, str2);
        Console.WriteLine(result); // Output: a1b2c3456
    }
}