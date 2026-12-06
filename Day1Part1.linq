<Query Kind="Program" />

string input = @"";

void Main()
{
	var sanitizedInput = input.Split('\n').Select(x => x.Trim());
	
	var elCountDict = new Dictionary<string, int>();
	
	foreach (var el in sanitizedInput)
	{
		if (elCountDict.ContainsKey(el) == false)
		{
			elCountDict.Add(el, 0);
		}
		
		elCountDict[el]++;
	}
	
	var finalProduct = elCountDict.OrderByDescending(x => x.Value).Take(3).Select(x => int.Parse(x.Key)).Aggregate((a, b) => a * b);
	
	System.Console.Out.WriteLine(finalProduct);
}