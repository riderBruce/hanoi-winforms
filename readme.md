# Tower of Hanoi (WinForms)

A Windows Forms application that visualizes the **Tower of Hanoi** algorithm using animated disk movement.

## Features

- Recursive Tower of Hanoi algorithm
- Visual animation using WinForms buttons
- Adjustable number of disks
- Step-by-step disk movement with delay
- Asynchronous execution using `async / await`

## Key Implementation

```csharp
// Recursive Hanoi algorithm
private async Task Hanoi(int number, string start, string destination, string via)
{
    if (number == 1)
    {
        await MoveDisk(1, start, destination);
    }
    else
    {
        await Hanoi(number - 1, start, via, destination);
        await MoveDisk(number, start, destination);
        await Hanoi(number - 1, via, destination, start);
    }
}

// Animate disk movement
private async Task MoveDisk(int number, string start, string destination)
{
    List<int> source = MatchList(start);
    int diskNumber = source.Last();
    source.RemoveAt(source.Count - 1);

    List<int> dest = MatchList(destination);
    dest.Add(diskNumber);

    await Task.Delay(500);
    DisplayDisks();
}
```

## Refelection

This project helped me clearly understand recursion by visualizing each recursive step as a physical disk movement.
Using async / await allowed the UI to remain responsive while showing the algorithm step by step.

I also learned how algorithm logic, UI layout, and animation timing must work together in a WinForms application.

## How to run

1. Open the `.sln` file in Visual Studio.
2. Press **F5** to run.
3. Enter the number of disks.
4. Click Run.

## Status

Completed (school assignment and additional practice).

## Screenshot

![Tower of Hanoi Demo](screenshots/hanoi-tower.gif)

```

```
