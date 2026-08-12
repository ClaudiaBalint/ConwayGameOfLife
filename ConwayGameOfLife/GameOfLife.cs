namespace ConwayGameOfLife
{
    public class GameOfLife
    {
        int[,] Universe;
        private object numberOfNeighbors;

        public GameOfLife(List<Tuple<int, int>> aliveCells)
        {
            Universe = new int[10, 10];
            foreach (Tuple<int, int> alive in aliveCells)
            {
                Universe[alive.Item1, alive.Item2] = 1;
            }
        }
        public GameOfLife Evolve()
        {
            GameOfLife nextUniverse = new GameOfLife(new List<Tuple<int, int>>());

            for (int i = 1; i < 9; i++)
            {
                for (int j = 1; j < 9; j++)
                {
                    int numberOfNeighbors = CountNeighbors(i, j);
                    if (Universe[i,j] == 1)
                    {
                        
                        nextUniverse.Universe[i,j] = numberOfNeighbors < 2 ? 0 : 1;
                        if(numberOfNeighbors > 3)
                        {
                            nextUniverse.Universe[i, j] = 0;
                        }
                    }
                    else
                    {
                        if (numberOfNeighbors == 3)
                        {
                            nextUniverse.Universe[i, j] = 1;
                        }
                    }
                }
            }
            return nextUniverse;
        }

        int CountNeighbors(int i, int j)
        {
            int[] dx = new int[] { -1, -1, -1, 0, 0, 1, 1, 1 };
            int[] dy = new int[] { -1, 0, 1, -1, 1, -1, 0, 1 };

            int countNeighbors = 0;

            for (int k = 0; k < 8; k++) 
            {
                int newX = i + dx[k];
                int newY = i + dy[k];
                countNeighbors += Universe[newX, newY];
            }
            return countNeighbors;
        }

        public override bool Equals(object? obj)
        {
            GameOfLife other = obj as GameOfLife;
            if(other == null) return false;

            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (this.Universe[i, j] != other.Universe[i, j]) return false;
                }
            }
            return true;
        }
    }
}
