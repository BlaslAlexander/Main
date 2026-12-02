//Alexander Blasl
// Mission Game 

Console.Clear();

Console.WriteLine("==============================");
Console.WriteLine("       MISSION GAME");
Console.WriteLine("==============================");

Console.Write("Wie heißt du, Agent? ");
string name = Console.ReadLine()!;

int points = 0;
int room = 1;
int correctAnswers = 0;

Console.WriteLine();
Console.WriteLine($"Willkommen, Agent {name}!");
Console.WriteLine("Du musst 7 Räume schaffen.");
Console.WriteLine("Beantworte die Fragen richtig, um Punkte zu sammeln.");

Thread.Sleep(1500);

// Hauptschleife: Die Räume werden nacheinander gestartet.

while (room <= 7)
{
    Console.WriteLine();
    Console.WriteLine("==============================");
    Console.WriteLine($"RAUM {room}");
    Console.WriteLine("==============================");

    bool correct = false;

    if (room == 1)
    {
        Console.WriteLine("MISSION: Der Zahlencode");
        Console.WriteLine("Wie viel ist 15 + 27?");

        int answer = int.Parse(Console.ReadLine()!);

        if (answer == 42)
        {
            correct = true;
        }
    }
    else if (room == 2)
    {
        Console.WriteLine("MISSION: Die Geldkassette");
        Console.WriteLine("Ein Schlüssel kostet 2.50 Euro.");
        Console.Write("Wie viel kosten 4 Schlüssel? ");

        double answer = double.Parse(Console.ReadLine()!);

        double result = 2.50 * 4;

        if (answer == result)
        {
            correct = true;
        }
    }
    else if (room == 3)
    {
        Console.WriteLine("MISSION: Die Geheimzahl");
        Console.WriteLine("Gib eine Zahl ein, die grösser als 50 ist.");

        int answer = int.Parse(Console.ReadLine()!);

        if (answer > 50)
        {
            correct = true;
        }
    }
    else if (room == 4)
    {
        Console.WriteLine("MISSION: Der Computer");
        Console.WriteLine("Wie viel ist 9 * 8?");

        int answer = int.Parse(Console.ReadLine()!);

        if (answer == 72)
        {
            correct = true;
        }
    }
    else if (room == 5)
    {
        Console.WriteLine("MISSION: Die Sicherheitskontrolle");
        Console.WriteLine("Gib den Geheimcode 1234 ein.");

        int answer = int.Parse(Console.ReadLine()!);

        if (answer == 1234)
        {
            correct = true;
        }
    }
    else if (room == 6)
    {
        Console.WriteLine("MISSION: Der Tresor");
        Console.WriteLine("Du hast 100 Euro.");
        Console.Write("Wie viel bleibt nach einem Einkauf fuer 37 Euro? ");

        double answer = double.Parse(Console.ReadLine()!);

        double result = 100 - 37;

        if (Math.Round(answer, 2) == result)
        {
            correct = true;
        }
    }
    else if (room == 7)
    {
        Console.WriteLine("MISSION: Die letzte Tür");
        Console.WriteLine("Du hast 3 Versuche.");
        Console.WriteLine("Finde die Zahl: 6 * 7");

        int attempts = 0;
        int answer = 0;

        do
        {
            Console.Write("Deine Antwort: ");
            answer = int.Parse(Console.ReadLine()!);

            attempts++;

            if (answer != 42)
            {
                Console.WriteLine("Falsch! Versuche es erneut.");
            }

        } while (answer != 42 && attempts < 3);

        if (answer == 42)
        {
            correct = true;
        }
    }

    // Punkte vergeben

    if (correct == true)
    {
        Console.ForegroundColor = ConsoleColor.Green;

        Console.WriteLine("Richtig! Du hast den Raum geschafft.");
        Console.WriteLine("+10 Punkte");

        points += 10;
        correctAnswers++;

        Console.ResetColor();
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;

        Console.WriteLine("Falsch! Du bekommst keine Punkte.");

        Console.ResetColor();
    }

    Console.WriteLine($"Dein Punktestand: {points}");

    room++;

    if (room <= 7)
    {
        Console.WriteLine("Weiter zum naechsten Raum...");
        Thread.Sleep(1000);
    }
}

// Ende des Spiels

Console.WriteLine();
Console.WriteLine("==============================");
Console.WriteLine("       SPIEL BEENDET");
Console.WriteLine("==============================");

Console.WriteLine($"Agent: {name}");
Console.WriteLine($"Geschaffte Raeume: {correctAnswers} von 7");
Console.WriteLine($"Gesamtpunkte: {points} von 70");

if (points >= 60)
{
    Console.WriteLine("Rang: TOP AGENT!");
}
else if (points >= 40)
{
    Console.WriteLine("Rang: GUTER AGENT!");
}
else if (points >= 20)
{
    Console.WriteLine("Rang: JUNGER AGENT!");
}
else
{
    Console.WriteLine("Rang: TRAININGSBEDARF!");
}

Console.WriteLine();
Console.WriteLine("Mission abgeschlossen!");

