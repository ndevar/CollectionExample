// See https://aka.ms/new-console-template for more information
using System.Collections;
using System.Collections.Frozen;
using System.Collections.Immutable;

Console.WriteLine("Hello, World!");

// Array list example
ArrayList arrayList = new ArrayList();
arrayList.Add(1);
arrayList.Add("Two");   
arrayList.Add(3.0);
arrayList.Add("abc");
arrayList.Remove("Two");
Console.WriteLine("ArrayList contents:" + arrayList[0] + arrayList[1] + arrayList[2]);


//List example
List<string> stringList = new List<string>();
stringList.Add("Apple");
stringList.Add("Banana");
stringList.Add("Aam");
stringList.Remove("Banana");
string apple = stringList.Where( item => item.StartsWith("A")).First();
Console.WriteLine("First item starting with A: " + apple);
Console.WriteLine("List contents:" + stringList[0] + stringList[1]);

//Dictionary example
Dictionary<int, string> dictionary = new Dictionary<int, string>();
dictionary.Add(2, "Two");
dictionary.Add(1, "One");
dictionary.Add(3, "Three");
dictionary.Remove(3);
dictionary.TryGetValue(1, out string value);
bool containsValue = dictionary.ContainsKey(2);
Console.WriteLine("Dictionary contains key 2: " + containsValue);
Console.WriteLine("Value for key 1: " + value);
Console.WriteLine("Dictionary contents:");
foreach (var kvp in dictionary)
{

    Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
}
Console.WriteLine("Sorted Dictionary contents:");
SortedDictionary<int, string> sortedDictionary = new SortedDictionary<int, string>(dictionary);
sortedDictionary.Add(4, "Four");
sortedDictionary.Remove(4);
foreach (var kvp in sortedDictionary)
{
    Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
}
   //HashSet example
   HashSet<string> hashSet = new HashSet<string>();
    hashSet.Add("Apple");
    hashSet.Add("Banana");
    hashSet.Add("Apple"); // Duplicate, will not be added
    hashSet.Add("Aam");
hashSet.Remove("Banana");
bool containsApple = hashSet.Contains("Apple");
    Console.WriteLine("HashSet contains 'Apple': " + containsApple);
Console.WriteLine("HashSet contents:");
foreach (var item in hashSet)
{
    Console.WriteLine("HashSet itam:"+item);

}

SortedSet<string> sortedSet = new SortedSet<string>(hashSet);   
Console.WriteLine("SortedSet contents:");
sortedSet.Add( "Orange");
sortedSet.Remove("Aam");
foreach (var item in sortedSet)
{
    Console.WriteLine("HashSet itam:" + item);

}

//Queue example
Queue<double> queue = new Queue<double>();
queue.Enqueue(1.1);
queue.Enqueue(2.2);
queue.Dequeue();;
Console.WriteLine("Queue contents:");
foreach (var item in queue)
{
    Console.WriteLine("Queue item:" + item);
}
// stack example    
Stack<char> stack = new Stack<char>();
stack.Push('A');
stack.Push('B');
stack.Pop();
Console.WriteLine("Stack contents:");
foreach (var item in stack)
{
    Console.WriteLine("Stack item:" + item);
}

//Linked list example
LinkedList<string> linkedList = new LinkedList<string>();
linkedList.AddLast("First");
linkedList.AddLast("beforeFirst");  
linkedList.AddLast("Second");
linkedList.Remove("First");
Console.WriteLine("LinkedList contents:");
linkedList.First.Value = "NewFirst";
foreach (var item in linkedList)
{
    Console.WriteLine("LinkedList item:" + item);
}

//sortedList example    

SortedList<int, string> sortedList = new SortedList<int, string>();
sortedList.Add(2, "Two");
sortedList.Add(1, "One");
sortedList.Add(3, "Three");
sortedList.GetKeyAtIndex(0); // this is the main difference between Dictionary and SortedList. Here u can access with index
sortedList.Remove(2);
Console.WriteLine("SortedList contents:");
foreach (var kvp in sortedList)
{
    Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
}
//ImmutableList , ImmutableDictionary and FrozenSet examples are immutable sets that provide thread-safe, read-only collections.
//Adding or removing items creates a new instance of the collection.


//concurent collections are designed for multi-threaded scenarios and provide better performance in such cases.
//there are concurrentlist, concurrentdictionary, concurrentqueue and concurrentstack in C#,.
//
//
//Concurrentbag is another
//collection that allows duplicate items and is optimized for scenarios where multiple threads are adding
//and removing items concurrently which
//is index based.
//
//
//BlockingCollection is a thread-safe collection that supports bounding and blocking operations.
//It is part of the System.Collections.Concurrent namespace and is useful for producer-consumer scenarios. it can wait for data





