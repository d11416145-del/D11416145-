using System;
using System.Collections.Generic;

enum Color { Red, Green, Blue }
struct Point { public int X; public int Y; }
class ReadonlyDemo { public readonly int Value = 123; }
class StaticDemo { public static int Value = 456; }

class Program
{
    static void Main(string[] args)
    {
        // 1. 整數型別 int
        int a = 10;
        Console.WriteLine($"int a = {a}");

        // 2. 浮點型別 double
        double b = 3.14;
        Console.WriteLine($"double b = {b}");

        // 3. 字元型別 char
        char c = 'A';
        Console.WriteLine($"char c = {c}");

        // 4. 字串型別 string
        string d = "Hello";
        Console.WriteLine($"string d = {d}");

        // 5. 布林型別 bool
        bool e = true;
        Console.WriteLine($"bool e = {e}");

        // 6. 長整數 long
        long f = 1234567890L;
        Console.WriteLine($"long f = {f}");

        // 7. 短整數 short
        short g = 32000;
        Console.WriteLine($"short g = {g}");

        // 8. 無號整數 uint
        uint h = 4000000000;
        Console.WriteLine($"uint h = {h}");

        // 9. 無號長整數 ulong
        ulong i = 9000000000000000000UL;
        Console.WriteLine($"ulong i = {i}");

        // 10. 無號短整數 ushort
        ushort j = 65000;
        Console.WriteLine($"ushort j = {j}");

        // 11. 單精度浮點 float
        float k = 1.23F;
        Console.WriteLine($"float k = {k}");

        // 12. 十六進位表示法
        int l = 0xFF;
        Console.WriteLine($"int l (hex) = {l}");

        // 13. 二進位表示法
        int m = 0b1010;
        Console.WriteLine($"int m (binary) = {m}");

        // 14. 常數 const
        const double PI = 3.14159;
        Console.WriteLine($"const PI = {PI}");

        // 15. 變數命名規則
        int studentAge = 20;
        Console.WriteLine($"studentAge = {studentAge}");

        // 16. 預設值 default
        int n = default;
        Console.WriteLine($"int n default = {n}");

        // 17. Nullable 型別
        int? o = null;
        Console.WriteLine($"int? o = {o}");

        // 18. var 型別 (編譯器自動推斷)
        var p = "資管系";
        Console.WriteLine($"var p = {p}");

        // 19. dynamic 型別
        dynamic q = 123;
        Console.WriteLine($"dynamic q = {q}");
        q = "Hello dynamic";
        Console.WriteLine($"dynamic q = {q}");

        // 20. 型別轉換 (int to double)
        int r = 5;
        double s = r;
        Console.WriteLine($"int r = {r}, double s = {s}");

        // 21. 顯式型別轉換 (double to int)
        double t = 9.99;
        int u = (int)t;
        Console.WriteLine($"double t = {t}, int u = {u}");

        // 22. ToString 方法
        int v = 100;
        string w = v.ToString();
        Console.WriteLine($"int v = {v}, string w = {w}");

        // 23. Parse 方法
        string x = "200";
        int y = int.Parse(x);
        Console.WriteLine($"string x = {x}, int y = {y}");

        // 24. TryParse 方法
        string z = "300";
        if (int.TryParse(z, out int aa))
            Console.WriteLine($"TryParse success: {aa}");
        else
            Console.WriteLine("TryParse fail");

        // 25. 字串插值 $
        string name = "李真妮";
        int age = 21;
        Console.WriteLine($"姓名: {name}, 年齡: {age}");

        // 26. 字串連接
        string info = name + " " + age;
        Console.WriteLine($"info = {info}");

        // 27. 字元陣列
        char[] bb = { 'A', 'B', 'C' };
        Console.WriteLine($"char[] bb = {string.Join(",", bb)}");

        // 28. 整數陣列
        int[] cc = { 1, 2, 3, 4, 5 };
        Console.WriteLine($"int[] cc = {string.Join(",", cc)}");

        // 29. 多維陣列
        int[,] dd = { { 1, 2 }, { 3, 4 } };
        Console.WriteLine($"dd[0,0]={dd[0,0]}, dd[1,1]={dd[1,1]}");

        // 30. 列舉 enum
        Color ee = Color.Green;
        Console.WriteLine($"enum Color ee = {ee}");

        // 31. 結構 struct
        Point ff = new Point { X = 10, Y = 20 };
        Console.WriteLine($"struct Point ff: X={ff.X}, Y={ff.Y}");

        // 32. 物件 object
        object gg = "Hello Object";
        Console.WriteLine($"object gg = {gg}");

        // 33. is 型別判斷
        if (gg is string)
            Console.WriteLine("gg is string");

        // 34. as 型別轉換
        object hh = "資管系";
        string ii = hh as string;
        Console.WriteLine($"as string ii = {ii}");

        // 35. 型別推斷 (var)
        var jj = 123.45;
        Console.WriteLine($"var jj = {jj}");

        // 36. 字串長度
        string kk = "Hello";
        Console.WriteLine($"kk.Length = {kk.Length}");

        // 37. 字串分割
        string ll = "A,B,C";
        string[] mm = ll.Split(',');
        Console.WriteLine($"Split: {string.Join("|", mm)}");

        // 38. 字串取代
        string nn = ll.Replace("B", "Z");
        Console.WriteLine($"Replace: {nn}");

        // 39. 字串轉大寫
        string oo = ll.ToUpper();
        Console.WriteLine($"ToUpper: {oo}");

        // 40. 字串轉小寫
        string pp = ll.ToLower();
        Console.WriteLine($"ToLower: {pp}");

        // 41. 字串去空白
        string qq = "  Hello  ";
        Console.WriteLine($"Trim: '{qq.Trim()}'");

        // 42. 字串包含
        bool rr = ll.Contains("B");
        Console.WriteLine($"Contains B: {rr}");

        // 43. 字串起始判斷
        bool ss = ll.StartsWith("A");
        Console.WriteLine($"StartsWith A: {ss}");

        // 44. 字串結尾判斷
        bool tt = ll.EndsWith("C");
        Console.WriteLine($"EndsWith C: {tt}");

        // 45. 字串插入
        string uu = ll.Insert(1, "X");
        Console.WriteLine($"Insert: {uu}");

        // 46. 字串移除
        string vv = ll.Remove(1, 1);
        Console.WriteLine($"Remove: {vv}");

        // 47. 字串比較
        int ww = string.Compare("A", "B");
        Console.WriteLine($"Compare A B: {ww}");

        // 48. 字串格式化
        string xx = string.Format("{0} {1}", name, age);
        Console.WriteLine($"Format: {xx}");

        // 49. 字串轉數字
        int yy = Convert.ToInt32("123");
        Console.WriteLine($"Convert.ToInt32: {yy}");

        // 50. 數字轉字串
        string zz = Convert.ToString(456);
        Console.WriteLine($"Convert.ToString: {zz}");

        // 51. 變數作用域
        {
            int scopeVar = 999;
            Console.WriteLine($"scopeVar = {scopeVar}");
        }
        // Console.WriteLine(scopeVar); // 這行會錯誤，因為 scopeVar 只在區塊內有效

        // 52. 變數重新賦值
        int reassign = 1;
        reassign = 2;
        Console.WriteLine($"reassign = {reassign}");

        // 53. 變數運算
        int sum = 5 + 3;
        Console.WriteLine($"sum = {sum}");

        // 54. 變數自增
        int inc = 10;
        inc++;
        Console.WriteLine($"inc = {inc}");

        // 55. 變數自減
        int dec = 10;
        dec--;
        Console.WriteLine($"dec = {dec}");

        // 56. 變數複合運算
        int mul = 2;
        mul *= 5;
        Console.WriteLine($"mul = {mul}");

        // 57. 變數除法
        int div = 10;
        div /= 2;
        Console.WriteLine($"div = {div}");

        // 58. 變數餘數
        int mod = 10 % 3;
        Console.WriteLine($"mod = {mod}");

        // 59. 變數比較
        bool compare = (5 > 3);
        Console.WriteLine($"compare = {compare}");

        // 60. 變數邏輯運算
        bool logic = (true && false);
        Console.WriteLine($"logic = {logic}");

        // 61. 變數條件運算
        int cond = (5 > 3) ? 100 : 200;
        Console.WriteLine($"cond = {cond}");

        // 62. 變數複合型別 (Tuple)
        var tuple = (X: 1, Y: 2);
        Console.WriteLine($"tuple: X={tuple.X}, Y={tuple.Y}");

        // 63. 變數陣列長度
        int[] arr = { 1, 2, 3 };
        Console.WriteLine($"arr.Length = {arr.Length}");

        // 64. 變數 foreach 迴圈
        foreach (var item in arr)
            Console.WriteLine($"foreach arr: {item}");

        // 65. 變數 for 迴圈
        for (int i1 = 0; i1 < arr.Length; i1++)
            Console.WriteLine($"for arr[{i1}] = {arr[i1]}");

        // 66. 變數 switch 判斷
        int sw = 2;
        switch (sw)
        {
            case 1: Console.WriteLine("switch: 1"); break;
            case 2: Console.WriteLine("switch: 2"); break;
            default: Console.WriteLine("switch: default"); break;
        }

        // 67. 變數 null 判斷
        string nullStr = null;
        if (nullStr == null)
            Console.WriteLine("nullStr is null");

        // 68. 變數空字串判斷
        string emptyStr = "";
        if (string.IsNullOrEmpty(emptyStr))
            Console.WriteLine("emptyStr is empty");

        // 69. 變數最大值/最小值
        Console.WriteLine($"int.MaxValue = {int.MaxValue}, int.MinValue = {int.MinValue}");

        // 70. 變數溢位 (執行階段)
        int overflow = unchecked(int.MaxValue + 1);
        Console.WriteLine($"overflow = {overflow}");

        // 71. 變數 checked 溢位偵測
        try
        {
            int val = int.MaxValue;
            int checkedOverflow = checked(val + 1);
            Console.WriteLine($"checkedOverflow = {checkedOverflow}");
        }
        catch (OverflowException)
        {
            Console.WriteLine("checkedOverflow: 溢位例外");
        }

        // 72. 變數 unchecked 溢位忽略
        int uncheckedOverflow = unchecked(int.MaxValue + 1);
        Console.WriteLine($"uncheckedOverflow = {uncheckedOverflow}");

        // 73. 變數 readonly (用欄位示範)
        var readonlyObj = new ReadonlyDemo();
        Console.WriteLine($"readonlyObj.Value = {readonlyObj.Value}");

        // 74. 變數 static (用類別欄位示範)
        Console.WriteLine($"StaticDemo.Value = {StaticDemo.Value}");

        // 75. 變數全域宣告
        // (C# 12 支援頂層陳述式，所有變數皆在主程式範圍)

        // 76. 變數區域宣告
        {
            int localVar = 789;
            Console.WriteLine($"localVar = {localVar}");
        }

        // 77. 變數初始化
        int initVar;
        initVar = 1000;
        Console.WriteLine($"initVar = {initVar}");

        // 78. 變數複製
        int copyVar = initVar;
        Console.WriteLine($"copyVar = {copyVar}");

        // 79. 變數參考型別
        string refStr1 = "abc";
        string refStr2 = refStr1;
        refStr2 = "def";
        Console.WriteLine($"refStr1 = {refStr1}, refStr2 = {refStr2}");

        // 80. 變數值型別
        int val1 = 1;
        int val2 = val1;
        val2 = 2;
        Console.WriteLine($"val1 = {val1}, val2 = {val2}");

        // 81. 變數陣列初始化
        int[] arrInit = new int[3] { 7, 8, 9 };
        Console.WriteLine($"arrInit = {string.Join(",", arrInit)}");

        // 82. 變數 List 集合
        var list = new List<int> { 10, 20, 30 };
        Console.WriteLine($"list = {string.Join(",", list)}");

        // 83. 變數 Dictionary 集合
        var dict = new Dictionary<string, int> { ["A"] = 1, ["B"] = 2 };
        Console.WriteLine($"dict[A] = {dict["A"]}");

        // 84. 變數 null 合併運算子
        string nullMerge = null;
        string resultMerge = nullMerge ?? "預設值";
        Console.WriteLine($"resultMerge = {resultMerge}");

        // 85. 變數 out 參數
        void OutTest(out int x) { x = 1234; }
        OutTest(out int outVar);
        Console.WriteLine($"outVar = {outVar}");

        // 86. 變數 ref 參數
        void RefTest(ref int x) { x += 1; }
        int refVar = 10;
        RefTest(ref refVar);
        Console.WriteLine($"refVar = {refVar}");

        // 87. 變數 params 參數
        void ParamsTest(params int[] nums) { Console.WriteLine($"params: {string.Join(",", nums)}"); }
        ParamsTest(1, 2, 3);

        // 88. 變數陣列 foreach
        foreach (int item in arrInit)
            Console.WriteLine($"arrInit foreach: {item}");

        // 89. 變數型別推斷 (var)
        var inferred = 123;
        Console.WriteLine($"inferred = {inferred}");

        // 90. 變數型別推斷 (匿名型別)
        var anon = new { Name = "資管", Score = 100 };
        Console.WriteLine($"anon: Name={anon.Name}, Score={anon.Score}");

        // 91. 變數型別轉換 (Convert)
        string strNum = "88";
        int intNum = Convert.ToInt32(strNum);
        Console.WriteLine($"intNum = {intNum}");

        // 92. 變數型別轉換 (int.Parse)
        int parsedNum = int.Parse(strNum);
        Console.WriteLine($"parsedNum = {parsedNum}");

        // 93. 變數型別轉換 (TryParse)
        if (int.TryParse(strNum, out int tryNum))
            Console.WriteLine($"tryNum = {tryNum}");

        // 94. 變數型別轉換 (ToString)
        string numStr = intNum.ToString();
        Console.WriteLine($"numStr = {numStr}");

        // 95. 變數型別轉換 (double.Parse)
        double doubleNum = double.Parse("3.1415");
        Console.WriteLine($"doubleNum = {doubleNum}");

        // 96. 變數型別轉換 (bool.Parse)
        bool boolNum = bool.Parse("true");
        Console.WriteLine($"boolNum = {boolNum}");

        // 97. 變數型別轉換 (char.Parse)
        char charNum = char.Parse("Z");
        Console.WriteLine($"charNum = {charNum}");

        // 98. 變數型別轉換 (Enum.Parse)
        Color colorEnum = Enum.Parse<Color>("Red");
        Console.WriteLine($"colorEnum = {colorEnum}");

        // 99. 變數型別轉換 (Enum.TryParse)
        if (Enum.TryParse<Color>("Blue", out Color tryColor))
            Console.WriteLine($"tryColor = {tryColor}");

        // 100. 變數型別轉換 (object)
        object objNum = 123;
        Console.WriteLine($"objNum = {objNum}");
    }
}
