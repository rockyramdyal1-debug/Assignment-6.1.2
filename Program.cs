var list = new LinkedList<string>();

list.AddFirst("Oldest");
list.AddLast("Youngest");

var middle = list.AddAfter(list.First, "Middle");

foreach (var item in list)
{
    Console.WriteLine(item);
}

