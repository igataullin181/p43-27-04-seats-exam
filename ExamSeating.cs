static class ExamSeating
{
    // Условие: README.md, пункт 3.
    public static int[,] Arrange(int rows, int cols, int teams)
    {
        int[,] seats = new int[rows, cols];
        int placed = 0; // сколько студентов уже посажено

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                // Занимаем только клетки в шахматном порядке.
                if ((r + c) % 2 != 0) continue;

                // По два студента от каждой команды: 1, 1, 2, 2, 3, 3, ...
                int team = placed / 2 + 1;
                if (team > teams) return seats; // мест не хватило

                seats[r, c] = team;
                placed++;
            }
        }

        return seats;
    }
}