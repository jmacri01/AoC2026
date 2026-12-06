<Query Kind="Program" />

string input = @"";

void Main()
{
	var currentPos = 'r';
	
	var totalDist = 0;
	
	foreach (var targetPos in input)
	{
		totalDist += Travel(currentPos, targetPos);
		currentPos = targetPos;
	}
	
	System.Console.Out.WriteLine(totalDist);
}

int Travel(char currPos, char targetPos)
{
	var map = new Dictionary<char, int>
	{
		{'r', 1},
		{'o', 2},
		{'y', 3},
		{'g', 4},
		{'b', 5},
		{'v', 6},
	};
	
	var dist = map[targetPos] - map[currPos];
	return dist <= 0 ? dist + map.Count() : dist;
}