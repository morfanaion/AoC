using AoC._2026._07._1;
using System.Text.RegularExpressions;

const string ResultTerm = "__RESULT__";
const double Epsilon = 1e-9;

Regex inputRegex = RegexHelper.GetLineRegex();
HashSet<string> termsHashSet = new HashSet<string>();
List<Dictionary<string, double>> xEquations = new List<Dictionary<string, double>>();
List<Dictionary<string, double>> yEquations = new List<Dictionary<string, double>>();
foreach (string line in File.ReadAllLines("input.txt"))
{
    Match match = inputRegex.Match(line);
    if (!match.Success)
    {
        throw new InvalidDataException(line);
    }
    string nodeName = match.Groups["nodename"].Value;
    switch (match.Groups["type"].Value)
    {
        case "at":
            // 1 * nodeName = position
            termsHashSet.Add(nodeName);
            xEquations.Add(new Dictionary<string, double>() { [nodeName] = 1.0, [ResultTerm] = double.Parse(match.Groups["xcoord"].Value) });
            yEquations.Add(new Dictionary<string, double>() { [nodeName] = 1.0, [ResultTerm] = double.Parse(match.Groups["ycoord"].Value) });
            break;
        case "between":
            termsHashSet.Add(nodeName);
            string firstNode = match.Groups["firstNode"].Value;
            termsHashSet.Add(firstNode);
            string secondNode = match.Groups["secondNode"].Value;
            termsHashSet.Add(secondNode);
            xEquations.Add(new Dictionary<string, double>() { [nodeName] = -2.0, [firstNode] = 1, [secondNode] = 1, [ResultTerm] = 0.0 });
            yEquations.Add(new Dictionary<string, double>() { [nodeName] = -2.0, [firstNode] = 1, [secondNode] = 1, [ResultTerm] = 0.0 });
            break;
        default:
            termsHashSet.Add(nodeName);
            double x = double.Parse(match.Groups["xvalue"].Value);
            double y = double.Parse(match.Groups["yvalue"].Value);

            if (match.Groups["xoperand"].Value == "-")
                x *= -1;

            if (match.Groups["yoperand"].Value == "-")
                y *= -1;

            string otherNode = match.Groups["offsetNode"].Value;
            termsHashSet.Add(otherNode);
            xEquations.Add(new Dictionary<string, double>() { [nodeName] = 1.0, [otherNode] = -1.0, [ResultTerm] = x });
            yEquations.Add(new Dictionary<string, double>() { [nodeName] = 1.0, [otherNode] = -1.0, [ResultTerm] = y });
            break;
    }
}

List<string> terms = termsHashSet.ToList();

double? solvedX = SolveForVariable(terms, xEquations, "SHOVEL");
double? solvedY = SolveForVariable(terms, yEquations, "SHOVEL");
if (!solvedX.HasValue || !solvedY.HasValue)
{
    Console.WriteLine("Could not solve");
}
else
{
    Console.WriteLine($"{solvedX},{solvedY}");
}

double? SolveForVariable(List<string> terms, List<Dictionary<string, double>> rawEquations, string targetTerm)
{
    int numVars = terms.Count;
    int numEquations = rawEquations.Count;

    // create the matrix for gaussian elimination
    double[,] matrix = new double[numEquations, numVars + 1];
    for (int row = 0; row < numEquations; row++)
    {
        foreach (KeyValuePair<string, double> kvp in rawEquations[row])
        {
            if (kvp.Key == ResultTerm)
            {
                matrix[row, numVars] = kvp.Value;
            }
            else
            {
                matrix[row, terms.IndexOf(kvp.Key)] = kvp.Value;
            }
        }
    }

    // perform forward elimination
    List<int> pivotColumns = [];
    int pivotRow = 0;
    for (int column = 0; column < terms.Count; column++)
    {
        if (pivotRow >= numEquations)
            break;
        // first, find the row that has the highest absolute value for this column
        int bestRow = pivotRow;
        double maxValue = Math.Abs(matrix[bestRow, column]);

        for (int row = pivotRow + 1; row < numEquations; row++)
        {
            double value = Math.Abs(matrix[row, column]);
            if (value > maxValue)
            {
                bestRow = row;
                maxValue = value;
            }
        }

        // if that value is insignificant, skip this column
        if (maxValue < Epsilon)
        {
            continue;
        }

        // the row with the highest absolut value is to be our pivotrow... swap it out.
        if (bestRow != pivotRow)
        {
            for (int swapColumn = column; swapColumn <= numVars; swapColumn++)
            {
                (matrix[pivotRow, swapColumn], matrix[bestRow, swapColumn]) = (matrix[bestRow, swapColumn], matrix[pivotRow, swapColumn]);
            }
        }

        // now normalize the pivot row (means, make sure the value for this column is 1 in the pivot row and alter the other values accordingly
        double pivotValue = matrix[pivotRow, column];
        for (int normalizeColumn = column; normalizeColumn <= numVars; normalizeColumn++)
        {
            matrix[pivotRow, normalizeColumn] /= pivotValue;
        }

        // eliminate any value below the pivotrow for this column
        for (int row = pivotRow + 1; row < numEquations; row++)
        {
            double factor = matrix[row, column];
            if (Math.Abs(factor) < Epsilon)
            {
                continue;
            }


            for (int columnForElimination = column; columnForElimination <= numVars; columnForElimination++)
            {
                matrix[row, columnForElimination] -= factor * matrix[pivotRow, columnForElimination];
            }
        }

        pivotColumns.Add(column);
        pivotRow++;
    }

    // Check for inconsistent equations (0 = non-zero)
    for (int row = pivotRow; row < numEquations; row++)
    {
        if (Math.Abs(matrix[row, numVars]) > Epsilon)
        {
            Console.Error.WriteLine("Warning: System contains inconsistent/contradictory equations.");
            return null;
        }
    }

    // eliminate in reverse
    for (int row = pivotColumns.Count - 1; row >= 0; row--)
    {
        int column = pivotColumns[row];
        for (int eliminationRow = row - 1; eliminationRow >= 0; eliminationRow--)
        {
            double factor = matrix[eliminationRow, column];
            if (Math.Abs(factor) < Epsilon)
            {
                continue;
            }

            for (int eliminationColumn = column; eliminationColumn <= numVars; eliminationColumn++)
            {
                matrix[eliminationRow, eliminationColumn] -= factor * matrix[row, eliminationColumn];
            }
        }
    }

    int indexOfTarget = terms.IndexOf(targetTerm);
    if (indexOfTarget == -1)
    {
        Console.Error.WriteLine("Target could not be found in terms");
        return null;
    }

    int targetRow = pivotColumns.IndexOf(indexOfTarget);

    if (targetRow == -1)
    {
        return null; // target has no pivot
    }

    for (int column = 0; column < numVars; column++)
    {
        if (column == indexOfTarget)
        {
            continue;
        }

        if (Math.Abs(matrix[targetRow, column]) > Epsilon)
        {
            // cannot be determined, other variables in play
            return null;
        }
    }
    return matrix[targetRow, numVars];
}
