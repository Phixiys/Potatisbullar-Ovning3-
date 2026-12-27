using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;
using Template_Task_3.StackAndHeap;

namespace Template_Task_3;

internal class Program
{
    // Dictionary: snabb uppslagning av produkter via produktkod (key = kod, value = produkt)
    static Dictionary<string, Product> products = new Dictionary<string, Product>();

    // List: enkel logg över vad som hänt i programmet — ordnad och växer dynamiskt
    static List<string> logMessages = new List<string>();

    // Queue: FIFO — kunder betjänas i den ordning de ställde sig i kön
    static Queue<Customer> customerQueue = new Queue<Customer>();

    // Stack: LIFO — används för att kunna ångra den senaste försäljningen
    static Stack<Sale> saleHistory = new Stack<Sale>();

    static string ReadLine => Console.ReadLine() ?? string.Empty;

    static void Main(string[] args)
    {
        //ToDo implementera
        SeedProducts();

        bool running = true;

        do
        {
            PrintMenu();

            Console.Write("Välj: ");
            string choice = ReadLine;

            Console.WriteLine();

            switch (choice)
            {
                case MenuConstants.ShowProducts:
                    PrintProducts();
                    break;

                case MenuConstants.FindProduct:
                    FindProduct();
                    break;

                case MenuConstants.AddProduct:
                    AddProduct();
                    break;

                case MenuConstants.ChangeStock:
                    ChangeStock();
                    break;

                case MenuConstants.GetBetterPrice:
                    Console.Write("Ange produktkod: ");
                    GetPriceBetter(ReadLine.ToUpper());
                    break;

                case MenuConstants.AddCustomerToQueue:
                    AddCustomerToQueue();
                    break;

                case MenuConstants.ServeNextCustomer:
                    ServeNextCustomer();
                    break;

                case MenuConstants.PrintCustomerQueue:
                    PrintCustomerQueue();
                    break;

                case MenuConstants.SellProduct:
                    SellProduct();
                    break;

                case MenuConstants.UndoLastSale:
                    UndoLastSale();
                    break;

                case MenuConstants.PrintLog:
                    PrintLog();
                    break;

                case MenuConstants.ArrayLab:
                    ArrayLab();
                    break;

                case MenuConstants.ListLab:
                    ListLab();
                    break;

                case MenuConstants.ReverseTextLab:
                    ReverseTextLab();
                    break;

                case MenuConstants.WordCountLab:
                    WordCountLab();
                    break;

                case MenuConstants.ParenthesesLab:
                    ParenthesesLab();
                    break;

                case MenuConstants.MemoryLab:
                    MemoryLab();
                    break;

                case MenuConstants.RecursionLab:
                    RecursionLab();
                    break;

                case MenuConstants.SaveLogToFile:
                    SaveLogToFile();
                    break;

                case MenuConstants.Exit:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Felaktigt val.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
            Console.Clear();
        }
        while (running);
    }

    static void PrintMenu()
    {
        Console.WriteLine(MenuConstants.Title);
        Console.WriteLine();

        foreach (MenuItem item in MenuConstants.Items)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();
    }

    #region Dictionary

    // ============================================================
    // DEL 1 - PRODUKTER OCH DICTIONARY
    // ============================================================

    static void SeedProducts()
    {
        products["KAFFE"] = new Product("KAFFE", "Kaffe", 15.00m, 50);
        products["TE"] = new Product("TE", "Te", 12.00m, 40);
        products["BUL"] = new Product("BUL", "Bulle", 18.00m, 30);
        products["MCK"] = new Product("MCK", "Macka", 35.00m, 20);
        products["JUICE"] = new Product("JUICE", "Juice", 22.00m, 25);
        products["KAKA"] = new Product("KAKA", "Chokladkaka", 20.00m, 35);
        products["FIKA"] = new Product("FIKA", "Fikabröd", 25.00m, 15);
        products["MJOLK"] = new Product("MJOLK", "Mjölk", 14.00m, 60);
        products["SODA"] = new Product("SODA", "Läsk", 16.00m, 45);
        products["SALLAD"] = new Product("SALLAD", "Sallad", 55.00m, 10);
    }

    static void PrintProducts()
    {
        Console.WriteLine("=== Produkter ===");
        decimal totalValue = 0;
        foreach (KeyValuePair<string, Product> pair in products)
        {
            Console.WriteLine(pair.Value);
            totalValue += pair.Value.Price * pair.Value.Stock;
        }
        Console.WriteLine($"Totalt lagervärde: {totalValue} kr");


        // Fråga:
        // Varför passar Dictionary bra för ett produktregister?
        // Svar: Dictionary ger snabb uppslagning via unik nyckel (produktkoden)
        // utan att man behöver loopa igenom alla produkter.
        // Nycklarna är unika vilket passar ett register.
    }

    static void FindProduct()
    {
        Console.WriteLine("Ange produktkod: ");
        string code = ReadLine.ToUpper();

        if (products.TryGetValue(code, out Product? product))
            Console.WriteLine(product);
        else
            Console.WriteLine($"Ingen produkt med kod {code} hittades");


        // Fråga:
        // Varför är TryGetValue bättre än att skriva products[code] direkt?
        // Svar: products[code] kastar KeyNotFoundException om nyckeln saknas.
        // TryGetValue returnerar false istället,
        // och uppslagningen och kontrollen görs i ett enda steg (en sökning, ingen krasch).
    }

    static void AddProduct()
    {
        string code = InputHelpers.ReadString("Produktkod: ").ToUpper();
        if (products.ContainsKey(code))
        {
            Console.WriteLine("Koden finns redan");
            return;
        }

        string name = InputHelpers.ReadString("Namn: ");
        decimal price = InputHelpers.ReadDecimal("Pris: ");
        int stock = InputHelpers.ReadInt("Lagersaldo: ");

        products[code] = new Product(code, name, price, stock);
        logMessages.Add($"Product tillagd: {code} ({name})");
        Console.WriteLine("Produkten lades till.");

        // Fråga:
        // Vad är nyckeln och vad är värdet i products?
        // Svar: Nyckeln är produktkoden (string), värdet är Product-objektet.
    }

    static void ChangeStock()
    {
        Console.Write("Ange produktkod");
        string code = ReadLine.ToUpper();

        if (!products.TryGetValue(code, out Product? product))
        {
            Console.WriteLine("Produkten finns inte.");
            return;
        }

        int newStock = InputHelpers.ReadInt("Nytt lagersaldo: ");
        if (newStock < 0)
        {
            Console.WriteLine("Saldot kan inte vara negativt!");
            return;
        }

        int old = product.Stock;
        product.Stock = newStock;
        logMessages.Add($"Lagersaldo för {code} ändrat från {old} till {newStock}");
        Console.WriteLine("Lagersaldo uppdaterat");
    }

    static decimal GetPriceBetter(string code)
    {
        Dictionary<string, decimal> prices = new()
        {
            ["KAF"] = 15,
            ["TE"] = 12,
            ["BUL"] = 18,
            ["MCK"] = 35
        };

        decimal price = prices.TryGetValue(code, out decimal p) ? p : -1;
        Console.WriteLine(price == -1 ? "Okänd produktkod." : $"Pris: {price} kr");
        return price;

        // Svar: För en femte produkt lägger man bara till en rad i dictionaryn, medan
        // if/else kräver en ny gren. Dictionary är kortare, tydligare och snabbare
        // (uppslagning direkt via nyckel istället för att testa ett villkor i taget).

    }

    #endregion

    #region Queue

    // ============================================================
    // DEL 2 - QUEUE
    // ============================================================

    static void AddCustomerToQueue()
    {
        string name = InputHelpers.ReadString("Kundens namn: ");
        customerQueue.Enqueue(new Customer(name));
        Console.WriteLine($"{name} lades till på plats {customerQueue.Count}.");
        logMessages.Add($"Kund i kö: {name}");

        // Svar: FIFO = First In, First Out. Den som kom först blir betjänad först.
    }

    static void ServeNextCustomer()
    {
        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kön är tom.");
            return;
        }
        Customer c = customerQueue.Dequeue();
        Console.WriteLine($"Betjänar {c.Name}.");
        logMessages.Add($"Betjänade {c.Name}");

        // Svar: En kö ska vara rättvis (först till kvarn). En Stack är LIFO, så den
        // sist ankomne skulle betjänas först och de som väntat längst skulle aldrig komma
        // till.
    }

    static void PrintCustomerQueue()
    {
        Console.WriteLine("=== Kundkö ===");
        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kön är tom.");
            return;
        }
        int i = 1;
        foreach (Customer c in customerQueue)
            Console.WriteLine($"{i++}. {c}");
    }

    #endregion

    #region Stack

    // ============================================================
    // DEL 3 - STACK OCH FÖRSÄLJNING
    // ============================================================

    static void SellProduct()
    {
        if (customerQueue.Count == 0)
            {
                Console.WriteLine("Ingen kund i kön.");
                return;
            }
            Customer customer = customerQueue.Peek();

            Console.Write("Ange produktkod: ");
            string code = ReadLine.ToUpper();

            if (!products.TryGetValue(code, out Product? product))
            {
                Console.WriteLine("Produkten finns inte.");
                return;
            }
            if (product.Stock <= 0)
            {
                Console.WriteLine("Slut i lager.");
                return;
            }

            product.Stock--;
            saleHistory.Push(new Sale(product.Code, product.Name, product.Price, customer.Name));
            logMessages.Add($"{customer.Name} köpte {product.Name}");

            // Kunden tas bort ur kön efter köpet. Då är kunden färdigbetjänad,
            // och nästa i kön ska få sin tur.
            customerQueue.Dequeue();

            Console.WriteLine("Köp genomfört.");

            // Svar: Det senaste köpet är det vi vill kunna ångra först. Stack är LIFO,
            // och Pop ger då automatiskt den senaste försäljningen.
    }

    static void UndoLastSale()
    {
        if (saleHistory.Count == 0)
        {
            Console.WriteLine("Inget att ångra.");
            return;
        }
        Sale sale = saleHistory.Pop();
        if (products.TryGetValue(sale.ProductCode, out Product? product))
            product.Stock++;
        logMessages.Add($"Ångrade: {sale}");
        Console.WriteLine($"Ångrade: {sale}");

        // Svar: LIFO = Last In, First Out. Det som lades dit sist tas bort först.
    }

    static void ReverseTextLab()
    {
        Console.WriteLine("=== Stack-labb: vänd text ===");
        Console.Write("Skriv en text: ");
        Stack<char> stack = new();
        foreach (char c in ReadLine) stack.Push(c);
        Console.WriteLine(new string(stack.ToArray()));
    }

    #endregion

    #region List

    // ============================================================
    // DEL 4 - LIST
    // ============================================================

    static void PrintLog()
    {
        Console.WriteLine("=== Logg ===");
        if (logMessages.Count == 0)
        {
            Console.WriteLine("Inga loggmeddelanden finns.");
            return;
        }
        foreach (string m in logMessages) Console.WriteLine(m);

        // Svar: En List behåller ordningen (kronologiskt), växer dynamiskt och man
        // behöver inte veta antalet i förväg. Man lägger bara till med Add.
    }

    static void ListLab()
    {
        Console.WriteLine("=== List-labb ===");

        List<string> shoppingList = new List<string>();

        PrintListInfo(shoppingList, "Start");

        shoppingList.Add("Mjölk");
        PrintListInfo(shoppingList, "Efter Mjölk");

        shoppingList.Add("Bröd");
        PrintListInfo(shoppingList, "Efter Bröd");

        shoppingList.Add("Smör");
        PrintListInfo(shoppingList, "Efter Smör");

        shoppingList.Add("Ost");
        PrintListInfo(shoppingList, "Efter Ost");

        shoppingList.Add("Yoghurt");
        PrintListInfo(shoppingList, "Efter Yoghurt");

        shoppingList.Remove("Smör");
        PrintListInfo(shoppingList, "Efter Remove");

        // TODO:
        // Lägg till minst 4 egna varor med en loop.
        // Skriv ut hela listan.
        foreach (string item in new[] { "Ägg", "Kaffe", "Pasta", "Tomat" })
            shoppingList.Add(item);
        foreach (string s in shoppingList) Console.WriteLine(s);
        PrintListInfo(shoppingList, "Efter egna varor");

        // Fråga 1:
        // Vad betyder Count?
        // Svar: Count är antalet element som faktiskt finns i listan just nu.

        // Fråga 2:
        // Vad betyder Capacity?
        // Svar: Capacity är hur många element listans interna array ryms innan den måste
        // bytas ut mot en större.

        // Fråga 3:
        // Varför ökar inte Capacity med exakt 1 varje gång?
        // Svar: Att allokera en ny array för varje Add vore slött. När arrayen är full
        // dubblas Capacity (0 → 4 → 8 → 16 ...). Då räcker det med få omallokeringar.

        // Fråga 4:
        // Minskar Capacity automatiskt när element tas bort?
        // Svar: Nej. Remove minskar Count men inte Capacity. (TrimExcess() kan krympa den.)
    }

    static void PrintListInfo(List<string> list, string message)
    {
        Console.WriteLine($"{message}: Count = {list.Count}, Capacity = {list.Capacity}");
    }

    #endregion

    #region Array

    // ============================================================
    // DEL 5 - ARRAY
    // ============================================================

    static void ArrayLab()
    {
        Console.WriteLine("=== Array-labb ===");

        string[] weekdays = ["Måndag", "Tisdag", "Onsdag", "Torsdag", "Fredag"];

        // TODO:
        // Skriv ut alla veckodagar med en for-loop.
        // Tips: använd weekdays.Length för att veta hur många element det finns.
        for (int i = 0; i < weekdays.Length; i++) Console.WriteLine(weekdays[i]);

        // TODO:
        // Skriv ut alla veckodagar med foreach.
        foreach (string day in weekdays) Console.WriteLine(day);

        Console.WriteLine("TODO: Implementera utskrifter i ArrayLab.");

        // Fråga 1:
        // När passar en array bättre än en List?
        // Svar: När antalet element är känt och fast. Arrayen är snabb, minnessnål och enkel.

        // Fråga 2:
        // Vad händer om du försöker skriva weekdays[5]?
        // Svar: Arrayen har index 0–4, så weekdays[5] kastar IndexOutOfRangeException.

        // Fråga 3:
        // Varför måste arrayens storlek anges från början?
        // Svar 3: Arrayen ligger som ett sammanhängande minnesblock. Storleken måste vara känd
        // så att rätt mängd minne kan reserveras direkt, och den kan inte ändras efteråt.
    }

    #endregion

    #region Blandat_Stack_Heap_mm

    // ============================================================
    // DEL 6 - DICTIONARY SOM RÄKNARE
    // ============================================================

    static void WordCountLab()
    {
        Console.WriteLine("=== Dictionary-labb: räkna ord ===");

        Console.WriteLine("Skriv en mening:");
        string text = Console.ReadLine() ?? "";

        //ToDo: Skriv koden för CountWords
        Dictionary<string, int> wordCounts = CountWords(text);

        Console.WriteLine("Resultat:");

        foreach (KeyValuePair<string, int> pair in wordCounts)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        // Fråga:
        // Varför passar Dictionary bra när vi ska räkna ord?
        // Svar: Varje ord kan vara en unik nyckel och antalet dess värde.
        // Dictionary hittar en nyckel snabbt utan att söka igenom alla ord.
    }

    static Dictionary<string, int> CountWords(string text)
    {
        Dictionary<string, int> wordCounts = new(StringComparer.OrdinalIgnoreCase);

        char[] separators = { ' ', ',', '.', '!', '?', ';', ':' };
        string[] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);

        foreach (string word in words)
        {
            if (wordCounts.ContainsKey(word))
            {
                wordCounts[word]++;
            }
            else
            {
                wordCounts[word] = 1;
            }
        }


        // Fråga:
        // Vad är nyckeln och vad är värdet i wordCounts?
        // Svar: Nyckeln är ordet (string), värdet är antalet förekomster (int).

        return wordCounts;
    }

    // ============================================================
    // DEL 7 - PARENTESKONTROLL - Använd lämpliga datastrukturer
    // ============================================================

    static void ParenthesesLab()
    {
        Console.WriteLine("=== Kontrollera parenteser ===");

        // Testfall att prova:
        // ([{}])                         true
        // ({)}                           false
        // List<int> lista = new();       true
        // (]                             false
        // ((()))                         true
        // (()                            false
        // (                              false
        // )                              false
        Console.WriteLine("Skriv en kodrad eller parentessträng:");
        string input = ReadLine;

        //ToDo skriv koden för CheckParantheses
        bool isCorrect = CheckParentheses(input);

        if (isCorrect)
        {
            Console.WriteLine("Strängen är välformad.");
        }
        else
        {
            Console.WriteLine("Strängen är INTE välformad.");
        }


    }

    static bool CheckParentheses(string text)
    {
        Dictionary<char, char> pairs = new() { [')'] = '(', [']'] = '[', ['}'] = '{' };
        Stack<char> open = new();

        foreach (char c in text)
        {
            if (c is '(' or '[' or '{')
                open.Push(c);
            else if (pairs.TryGetValue(c, out char expected))
            {
                if (open.Count == 0 || open.Pop() != expected)
                    return false;
            }
        }
        return open.Count == 0;


        // Fråga: Varför är Dictionary + Stack bättre än bara Stack med if/else för matchningen?
        // Svar: Stacken (LIFO) passar eftersom den senast öppnade parentesen måste stängas först.
        // Dictionaryn ersätter tre if/else med en enda uppslagning, och det blir lätt att lägga till fler parentestyper.
    }

    // ============================================================
    // DEL 8 - STACKEN OCH HEAPEN
    // ============================================================

    static void MemoryLab()
    {
        Console.WriteLine("=== Value type: int ===");

        int number1 = 10;
        int number2 = number1;

        number2 = 99;

        Console.WriteLine($"number1: {number1}");
        Console.WriteLine($"number2: {number2}");

        Console.WriteLine();
        Console.WriteLine("=== Value type: struct ===");

        ScoreValue score1 = new ScoreValue(10);
        ScoreValue score2 = score1;

        score2.Points = 99;

        Console.WriteLine($"score1.Points: {score1.Points}");
        Console.WriteLine($"score2.Points: {score2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: class ===");

        ScoreReference refScore1 = new ScoreReference(10);
        ScoreReference refScore2 = refScore1;

        refScore2.Points = 99;

        Console.WriteLine($"refScore1.Points: {refScore1.Points}");
        Console.WriteLine($"refScore2.Points: {refScore2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: Product ===");

        Product product1 = new Product("KAF", "Kaffe", 15, 20);
        Product product2 = product1;

        product2.Stock = 0;

        Console.WriteLine(product1);
        Console.WriteLine(product2);

        // Fråga 1:
        // Varför ändras inte number1 när number2 ändras?
        // Svar: int är en value type. "number2 = number1" kopierar värdet, så de är två oberoende variabler.

        // Fråga 2:
        // Varför ändras inte score1.Points när score2.Points ändras?
        // Svar: struct är också en value type. score2 är en egen kopia, så ändringen påverkar inte score1.

        // Fråga 3:
        // Varför ändras product1.Stock när product2.Stock ändras?
        // Svar: Product är en class. product2 = product1 kopierar bara referensen, så båda pekar på samma objekt på heapen

        // Fråga 4:
        // Är Product en value type eller reference type?
        // Svar: Reference type (den är en class).

        // Fråga 5:
        // Vad ligger på heapen i Product-exemplet?
        // Svar: Själva Product-objektet med dess fält (Code, Name, Price, Stock).
        // Stackens variabler product1/product2 håller bara referensen.

        // Fråga 6:
        // Vad innebär det att två variabler kan peka på samma objekt?
        // Svar: Att en ändring via en variabel syns via den andra, eftersom det bara finns ETT objekt.
        // Objektet städas bort av GC först när ingen referens finns kvar.

        // Fråga 7:
        // Vad är skillnaden mellan stacken i minnet och Stack<T> som datastruktur?
        // Svar: Stacken i minnet är den automatiska minnesytan för metodanrop och lokala value types.
        // Stack<T> är en datastruktur (LIFO) som man använder i sin kod, och dess innehåll ligger på heapen.
    }

    #endregion

    #region ExtraUppgifter


    // ============================================================
    // DEL 9 - REKURSION OCH ITERATION EXTRA om tid finns
    // ============================================================

    static void RecursionLab()
    {
        Console.WriteLine("=== Rekursion och iteration ===");

        Console.Write("Ange n: ");

        if (!int.TryParse(ReadLine, out int n))
        {
            Console.WriteLine("Du måste skriva ett heltal.");
            return;
        }

        if (n <= 0)
        {
            Console.WriteLine("n måste vara större än 0.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"RecursiveOdd({n}) = {RecursiveOdd(n)}");

        // TODO:
        // När du har implementerat metoderna nedan kan du avkommentera raderna.

        // Console.WriteLine($"RecursiveEven({n}) = {RecursiveEven(n)}");
        // Console.WriteLine($"IterativeEven({n}) = {IterativeEven(n)}");
        // Console.WriteLine($"FactorialRecursive({n}) = {FactorialRecursive(n)}");
        // Console.WriteLine($"SumRecursive({n}) = {SumRecursive(n)}");
        // Console.WriteLine($"SumIterative({n}) = {SumIterative(n)}");
        // Console.WriteLine($"FibonacciRecursive({n}) = {FibonacciRecursive(n)}");
        // Console.WriteLine($"FibonacciIterative({n}) = {FibonacciIterative(n)}");

        Console.WriteLine();
        Console.WriteLine("Trace av rekursion:");
        RecursiveOddWithTrace(n);

        Console.WriteLine();
        Console.WriteLine("Trace med indrag (visar rekursionsdjup):");
        RecursiveOddWithDepth(n, 0);

        // Fråga 1:
        // Vad är ett basfall?
        Console.WriteLine("Svar 1: TODO - skriv ditt svar här");

        // Fråga 2:
        // Varför måste en rekursiv metod ha ett basfall?
        Console.WriteLine("Svar 2: TODO - skriv ditt svar här");

        // Fråga 3:
        // Vad händer på stacken när en metod anropar sig själv?
        Console.WriteLine("Svar 3: TODO - skriv ditt svar här");

        // Fråga 4:
        // Vilken version är mest minnesvänlig: rekursion eller iteration? Varför?
        Console.WriteLine("Svar 4: TODO - skriv ditt svar här");
    }

    static int RecursiveOdd(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }

        if (n == 1)
        {
            return 1;
        }

        return RecursiveOdd(n - 1) + 2;
    }

    static int RecursiveEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException med meddelandet "n måste vara större än 0."
        // Om n == 1, returnera 2.
        // Annars returnera RecursiveEven(n - 1) + 2.
        //
        // Exempel:
        // RecursiveEven(1) = 2
        // RecursiveEven(2) = 4
        // RecursiveEven(3) = 6

        return 0;
    }

    static int IterativeEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException.
        // Använd en for-loop för att räkna fram det n:te jämna talet.
        //
        // Exempel:
        // IterativeEven(1) = 2
        // IterativeEven(2) = 4
        // IterativeEven(3) = 6

        return 0;
    }

    static int FactorialRecursive(int n)
    {
        // TODO:
        // Fakultet:
        // 5! = 5 * 4 * 3 * 2 * 1 = 120
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0 eller n == 1, returnera 1.
        // Annars returnera n * FactorialRecursive(n - 1).

        return 0;
    }

    static int SumRecursive(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med rekursion.
        //
        // SumRecursive(5)
        // = 5 + 4 + 3 + 2 + 1
        // = 15

        return 0;
    }

    static int SumIterative(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med en loop.

        return 0;
    }

    static int FibonacciRecursive(int n)
    {
        // TODO:
        // Fibonacci:
        // 0, 1, 1, 2, 3, 5, 8, 13 ...
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0, returnera 0.
        // Om n == 1, returnera 1.
        // Annars returnera FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2).

        return 0;
    }

    static int FibonacciIterative(int n)
    {
        // TODO:
        // Implementera Fibonacci med loop.
        // Denna version ska vara mer minnesvänlig än den rekursiva.

        return 0;
    }

    static int RecursiveOddWithTrace(int n)
    {
        Console.WriteLine($"Anropar RecursiveOddWithTrace({n})");

        if (n == 1)
        {
            Console.WriteLine("Basfall nått. Returnerar 1.");
            return 1;
        }

        int result = RecursiveOddWithTrace(n - 1) + 2;

        Console.WriteLine($"RecursiveOddWithTrace({n}) returnerar {result}");

        return result;
    }

    static int RecursiveOddWithDepth(int n, int depth)
    {
        string indentation = new string(' ', depth * 2);

        Console.WriteLine($"{indentation}RecursiveOddWithDepth({n})");

        // TODO:
        // Lägg till basfall: om n == 1, skriv ut med indrag att basfallet nåtts och returnera 1.
        // Annars: anropa RecursiveOddWithDepth(n - 1, depth + 1) rekursivt.
        // Spara resultatet, skriv ut med indrag vad metoden returnerar, och returnera resultatet.
        // Jämför utskriften med RecursiveOddWithTrace — vad tillför indraget?

        return 0;
    }

    // ============================================================
    // DEL 10 - FILHANTERING, EXTRA
    // ============================================================

    static void SaveLogToFile()
    {
        // TODO:
        // Kontrollera om logMessages är tom — skriv meddelande om den är det.
        // Annars: spara alla loggmeddelanden till en fil som heter "logg.txt".
        // Skriv ut hur många rader som sparades och var filen finns.
        //
        // Tips:
        // File.WriteAllLines("logg.txt", logMessages);
        // Console.WriteLine($"Sparade {logMessages.Count} rader till logg.txt");

        Console.WriteLine("TODO: Implementera SaveLogToFile.");
    }

    #endregion
}
