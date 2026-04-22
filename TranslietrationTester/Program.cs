using TranslietrationTester;

Console.WriteLine("Are egg and add isomorphic? {0}", Utilities.IsPossibleTransliteration("egg", "add")); // Expected: true
Console.WriteLine("Are ab and aa isomorphic? {0}", Utilities.IsPossibleTransliteration("ab", "aa")); // Expected: false
Console.WriteLine("Are paper and title isomorphic? {0}", Utilities.IsPossibleTransliteration("paper", "title")); // Expected: true
Console.WriteLine("Are egg and run isomorphic? {0}", Utilities.IsPossibleTransliteration("egg", "run")); // Expected: false
Console.WriteLine("Are generic and habitat isomorphic? {0}", Utilities.IsPossibleTransliteration("generic", "habitat")); // Expected: false