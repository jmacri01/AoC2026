<Query Kind="Program" />

string input = @"";

void Main()
{
	var grid = input.Split('\n').Select(x => x.Trim()).ToList();
	
	var numSquares = 0;
	
	for(int x = 0; x < grid.Count; ++x)
	{
		for(int y = 0; y < grid[x].Length; ++y)
		{
			numSquares += NumSquares(grid, x, y);
		}
	}
	
	System.Console.WriteLine(numSquares);
}

int NumSquares(List<string> grid, int x, int y)
{
	if (grid[x][y] == '.')
	{
		return 0;
	}

	var cnt = 0;
	
	for(int j = y + 1; j < grid[x].Length; ++j)
	{
		if (grid[x][j] == '#')
		{
			cnt += NumBottomSquareCoords(grid, x, y, j);
		}
	}
	
	return cnt;
}

int NumBottomSquareCoords(List<string> grid, int topRow, int topLeftCol, int topRightCol)
{
	var bottomRow = topRow + (topRightCol - topLeftCol);
	if (bottomRow < grid.Count && grid[bottomRow][topLeftCol] == '#' && grid[bottomRow][topRightCol] == '#')
	{
		return 1;
	}
	
	return 0;
}