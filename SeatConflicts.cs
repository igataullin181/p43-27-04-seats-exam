using System.Collections.Generic;

static class SeatConflicts
{
    // Условие: README.md, пункт 1.
    public static int CountConflicts(int[,] seats)
    {
        return Conflicts(seats).Length;
    }

    // Условие: README.md, пункт 2.
    public static string[] Conflicts(int[,] seats)
    {
        int rows = seats.GetLength(0);
        int cols = seats.GetLength(1);
        var result = new List<string>();

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                int team = seats[r, c];
                if (team == 0) continue;

                // Сначала сосед справа.
                if (c + 1 < cols && seats[r, c + 1] == team)
                    result.Add($"команда {team}: ряд {r + 1} место {c + 1} и ряд {r + 1} место {c + 2}");

                // Потом сосед в следующем ряду.
                if (r + 1 < rows && seats[r + 1, c] == team)
                    result.Add($"команда {team}: ряд {r + 1} место {c + 1} и ряд {r + 2} место {c + 1}");
            }
        }

        return result.ToArray();
    }
}
