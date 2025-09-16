namespace Week3ChallengeLabs
{
    public class PalindromeChecker
    {
        public static bool IsPalindrome(string s)
        {
            int left = 0, right = s.Length - 1;
            while (left < right)
            {
                if (s[left] != s[right])
                    return false;
                left++;
                right--;
            }
            return true;
        }
    }

    // 2. Sum of digits in string
    public class DigitSummer
    {
        public static int SumDigitsInString(string s)
        {
            int sum = 0;
            foreach (char c in s)
            {
                if (char.IsDigit(c))
                    sum += c - '0';  // convert char digit to int
            }
            return sum;
        }
    }

    // 3. Two Sum (find indices)
    public class TwoSumSolver
    {
        public static int[] TwoSum(int[] nums, int target)
        {
            var dict = new Dictionary<int, int>(); // value -> index
            for (int i = 0; i < nums.Length; i++)
            {
                int complement = target - nums[i];
                if (dict.ContainsKey(complement))
                {
                    return new int[] { dict[complement], i };
                }
                if (!dict.ContainsKey(nums[i]))
                    dict[nums[i]] = i;
            }
            return Array.Empty<int>(); // should not reach here
        }
    }

    // 4. Remove "AB" or "CD"
    public class StringReducer
    {
        public static int MinLength(string s)
        {
            bool changed = true;
            while (changed)
            {
                string replaced = s.Replace("AB", "").Replace("CD", "");
                changed = replaced.Length != s.Length;
                s = replaced;
            }
            return s.Length;
        }
    }

    // ===== Program =====
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Palindrome
            Console.WriteLine("Palindrome:");
            Console.WriteLine($"eye -> {PalindromeChecker.IsPalindrome("eye")}");
            Console.WriteLine($"home -> {PalindromeChecker.IsPalindrome("home")}");
            Console.WriteLine();

            // 2. Sum digits
            Console.WriteLine("SumDigits:");
            Console.WriteLine($"1q2w3e -> {DigitSummer.SumDigitsInString("1q2w3e")}");
            Console.WriteLine($"L0r3m.1p5um -> {DigitSummer.SumDigitsInString("L0r3m.1p5um")}");
            Console.WriteLine($"\"\" -> {DigitSummer.SumDigitsInString("")}");
            Console.WriteLine();

            // 3. Two sum
            Console.WriteLine("TwoSum:");
            int[] nums = { 2, 7, 11, 15 };
            int target = 9;
            int[] result = TwoSumSolver.TwoSum(nums, target);
            Console.WriteLine($"[{string.Join(",", result)}]");
            Console.WriteLine();

            // 4. String Reducer
            Console.WriteLine("StringReducer:");
            Console.WriteLine($"ABFCACDB -> {StringReducer.MinLength("ABFCACDB")}");
            Console.WriteLine($"ACBBD -> {StringReducer.MinLength("ACBBD")}");
        }
    }
}
