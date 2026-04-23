
// 1. List<T>: Sıralı ve dinamik bir koleksiyon türüdür. Eleman ekleme, çıkarma ve erişim işlemleri kolaydır.
List<string> userList = new List<string>();

Console.WriteLine("-- List --\n");

// List'e eleman ekleme
userList.Add("Alice");
userList.Add("Bob");
userList.Add("Charlie");
userList.Add("Diana");

// List'e birden fazla eleman ekleme
userList.AddRange(new string[] { "Eve", "Frank" });

// List'teki belirli bir konuma eleman ekleme
userList.Insert(2, "Grace"); // 2. index'e "Grace" ekle

// List'teki elemanlara erişim
Console.WriteLine("List'teki elemanlar:");
foreach (var user in userList)
{
    Console.WriteLine(user);
}

// Toplam eleman sayısı
Console.WriteLine($"List'teki toplam eleman sayısı: {userList.Count}");

// List'ten eleman çıkarma
userList.Remove("Bob");
userList.RemoveAt(0); // İlk elemanı çıkar

// List'teki elemanları sıralama
userList.Sort();

// List'teki elemanları tersine çevirme
userList.Reverse();

// Listede eleman arama
bool containsCharlie = userList.Contains("Charlie");

// List'teki elemanları temizleme
userList.Clear();


// 2. Dictionary<TKey, TValue>: Anahtar-değer çiftlerini saklamak için kullanılır. Hızlı erişim sağlar.
Dictionary<int, string> userDictionary = new Dictionary<int, string>();
Console.WriteLine("\n-- Dictionary --\n");

// Dictionary'e eleman ekleme
userDictionary.Add(201, "Alice");
userDictionary.Add(202, "Bob");
userDictionary.Add(203, "Charlie");

// Dictionary'teki elemana erişim
string userName = userDictionary[202]; // 202 anahtarına karşılık gelen değeri al

// ConstainsKey ile anahtar kontrolü
bool hasKey202 = userDictionary.ContainsKey(202); // 202 anahtarının var olup olmadığını kontrol et

// Dictionary'teki elemanı silme
userDictionary.Remove(202); // 202 anahtarını ve karşılık gelen değeri sil

//KeyValuePair ile Dictionary elemanlarını dolaşma
foreach (KeyValuePair<int, string> kvp in userDictionary)
{
    Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
}

// 3. HashSet<T>: Benzersiz elemanları saklamak için kullanılır. Hızlı arama ve ekleme işlemleri sağlar.
HashSet<string> emails = new HashSet<string>();
Console.WriteLine("\n-- HashSet --\n");

// HashSet'e eleman ekleme
emails.Add("alice@example.com");
emails.Add("bob@example.com");
emails.Add("charlie@example.com");

// HashSet'e aynı elemanı eklemeye çalışma (değişiklik olmaz)
bool isAdded = emails.Add("alice@example.com");
Console.WriteLine(isAdded ? "Eleman eklendi." : "Eleman zaten mevcut."); // Eleman zaten mevcut.

// HashSet'teki elemanlara erişim
Console.WriteLine("HashSet'teki elemanlar:");
foreach (var email in emails)
{
    Console.WriteLine(email);
}


// 4. Queue<T>: İlk giren ilk çıkar (FIFO) prensibine göre çalışan bir koleksiyon türüdür. (Kuyruk)
Queue<string> processQueue = new Queue<string>();
Console.WriteLine("\n-- Queue --\n");

// Queue'ya eleman ekleme
processQueue.Enqueue("Process1");
processQueue.Enqueue("Process2");
processQueue.Enqueue("Process3");

// Queue'dan eleman çıkarma
string nextProcess = processQueue.Dequeue(); // İlk eklenen eleman çıkarılır
Console.WriteLine($"Çıkarılan işlem: {nextProcess}");

// Queue'daki elemanlara erişim
Console.WriteLine("Queue'daki işlemler:");
foreach (var process in processQueue)
{
    Console.WriteLine(process);
}

// Queue'daki ilk elemanı görüntüleme (Dequeue yapmadan)
string peekProcess = processQueue.Peek(); // İlk eklenen elemanı görüntüler
Console.WriteLine($"Queue'daki ilk işlem: {peekProcess}");

// 5. Stack<T>: Son giren ilk çıkar (LIFO) prensibine göre çalışan bir koleksiyon türüdür. (Yığın)
Stack<string> actionHistory = new Stack<string>();
Console.WriteLine("\n-- Stack --\n");

// Stack'e eleman ekleme
actionHistory.Push("Action1");
actionHistory.Push("Action2");
actionHistory.Push("Action3");

// Stack'ten eleman çıkarma
string lastAction = actionHistory.Pop(); // Son eklenen eleman çıkarılır
Console.WriteLine($"Çıkarılan işlem: {lastAction}");

// Stack'teki elemanlara erişim
Console.WriteLine("Stack'teki işlemler:");
foreach (var action in actionHistory)
{
    Console.WriteLine(action);
}
// Stack'teki son elemanı görüntüleme (Pop yapmadan)
string peekAction = actionHistory.Peek(); // Son eklenen elemanı görüntüler
Console.WriteLine($"Stack'teki son işlem: {peekAction}");


