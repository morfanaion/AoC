
using AoC._2026._05._2;
using System.Collections;

List<IButton> buttons = new List<IButton>();
foreach (string buttonDefinition in File.ReadAllText("input.txt").Split(' '))
{
    switch (buttonDefinition[1])
    {
        case '*':
            buttons.Add(new MultiplierButton(int.Parse(buttonDefinition.Substring(2, buttonDefinition.Length - 3))));
            break;
        case '/':
            buttons.Add(new DividerButton(int.Parse(buttonDefinition.Substring(2, buttonDefinition.Length - 3))));
            break;
        case 'o':
            buttons.Add(new OctalButton());
            break;
        case 'b':
            buttons.Add(new BackspaceButton());
            break;
        case '0': 
        case '1': 
        case '2': 
        case '3': 
        case '4': 
        case '5': 
        case '6': 
        case '7': 
        case '8': 
        case '9': 
            string strippedButtonDefinition = buttonDefinition.Substring(1, buttonDefinition.Length - 2);
            if (strippedButtonDefinition.Contains("->"))
            {
                string[] parts = strippedButtonDefinition.Split("->");
                buttons.Add(new ReplacementButton(int.Parse(parts[0]), int.Parse(parts[1])));
            }
            else
            {
                buttons.Add(new AppendButton(int.Parse(strippedButtonDefinition)));
            }
            break;

    }
}

List<int> result = [0];
List<int> numbersToTry = [0];
List<int> newNumbersFound = new List<int>();
while(numbersToTry.Count > 0)
{
    foreach (IButton button in buttons)
    {
        foreach (int number in numbersToTry)
        {
            int pressReult = button.Press(number);
            if (!result.Contains(pressReult))
            {
                result.Add(pressReult); 
                newNumbersFound.Add(pressReult);
            }
        }
    }
    numbersToTry = newNumbersFound;
    newNumbersFound = new List<int>();
}
Console.WriteLine(result.Sum());