using Serquiña.SE.Constructors.Practice;

StudentGrade angelosGrade =
    new StudentGrade(454569, "Angelo Wabas", "SEAIT", 2);

Console.WriteLine($"Student ID: {angelosGrade.StudentId}");
Console.WriteLine($"Name: {angelosGrade.Name}");
Console.WriteLine($"School: {angelosGrade.School}");
Console.WriteLine($"Year: {angelosGrade.Year}");
Console.WriteLine("===-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-");

angelosGrade.AddScore(75);
angelosGrade.AddScore(68);
angelosGrade.AddScore(89);
angelosGrade.AddScore(67);
Console.WriteLine("Scores added successfully.");

string scores = string.Join(", ", angelosGrade.GetScores());
Console.WriteLine($"Scores: [{scores}]");