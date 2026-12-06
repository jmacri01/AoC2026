<Query Kind="Program" />

string input = @"";

void Main()
{
	var instructions = input.GroupBy(x => x).ToDictionary(x => x.Key, x => x.Count());

	var currentPos = 'r';
	
	var totalDist = 0;
	
	while(instructions.Any(x => x.Value > 0))
	{
		var nextInstruction = GetNextLargestInstruction(instructions, currentPos);
		instructions[nextInstruction]--;
		totalDist += Travel(currentPos, nextInstruction);
		currentPos = nextInstruction;
	}
	
	System.Console.Out.WriteLine(totalDist);
}

char GetNextLargestInstruction(Dictionary<char, int> instructionLookup, char currPos)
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
	
	if (instructionLookup.ContainsKey(currPos) && instructionLookup[currPos] > 0)
	{
		return currPos;
	}
	
	return GetNextLargestInstruction(instructionLookup, GetPrevMapPos(currPos));
}

char GetPrevMapPos(char currPos)
{
	var map = new Dictionary<char, char>
	{
		{'r', 'v'},
		{'o', 'r'},
		{'y', 'o'},
		{'g', 'y'},
		{'b', 'g'},
		{'v', 'b'},
	};
	
	return map[currPos];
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