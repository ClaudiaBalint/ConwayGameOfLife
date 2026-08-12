using ConwayGameOfLife;

namespace ConwaysGameOfLifeTestSuite
{
    [TestClass]
    public sealed class GameOfLifeRulesTests
    {
        [TestMethod]
        public void DeadUniverseEvolvesIntoDeadUniverse()
        {
            GameOfLife deadUniverse = new GameOfLife(new List<Tuple<int, int>>());
            GameOfLife nextUniverse = deadUniverse.Evolve();

            Assert.AreEqual(deadUniverse, nextUniverse);
        }

        [TestMethod]
        public void SingleCellUniverseEvolvesIntoDeadUniverse()
        {
            List<Tuple<int, int>> univTuple = new List<Tuple<int, int>>() { new Tuple<int, int>(1, 1) };
            GameOfLife singleCellUniverse = new GameOfLife(univTuple);
            GameOfLife nextUniverse = singleCellUniverse.Evolve();

            Assert.AreEqual(nextUniverse, new GameOfLife(new List<Tuple<int, int>>()));
        }

        [TestMethod]
        public void DoubleCellUniverseEvolvesIntoDeadUniverse()
        {
            List<Tuple<int, int>> univTuple =
                new List<Tuple<int, int>>() {
                    new Tuple<int, int>(1, 1),
                    new Tuple<int, int>(1, 2) };
            GameOfLife singleCellUniverse = new GameOfLife(univTuple);
            GameOfLife nextUniverse = singleCellUniverse.Evolve();

            Assert.AreEqual(nextUniverse, new GameOfLife(new List<Tuple<int, int>>()));
        }

        [TestMethod]
        public void CellWith3NeighboringCellsUniverse()
        {
            List<Tuple<int, int>> univTuple =
                new List<Tuple<int, int>>() {
                    new Tuple<int, int>(1, 1),
                    new Tuple<int, int>(2, 2),
                new Tuple<int, int>(3, 3)};
            GameOfLife singleUniverse = new GameOfLife(univTuple);
            GameOfLife nextUniverse = singleUniverse.Evolve();

            Assert.AreEqual(nextUniverse, new GameOfLife(new List<Tuple<int, int>>() { new Tuple<int, int>(2, 2) }));
        }

        [TestMethod]
        public void DeadCellWith3LiveCellsRevives()
        {
            List<Tuple<int, int>> univTuple =
                new List<Tuple<int, int>>() {
                    new Tuple<int, int>(1, 1),
                    new Tuple<int, int>(2, 2),
                new Tuple<int, int>(3, 3)};
            GameOfLife singleUniverse = new GameOfLife(univTuple);
            GameOfLife nextUniverse = singleUniverse.Evolve();

            Assert.AreEqual(nextUniverse, new GameOfLife(new List<Tuple<int, int>>() { new Tuple<int, int>(2, 2) }));
        }

        [TestMethod]
        public void OverPopulateCellDies()
        {
            List<Tuple<int, int>> univTuple =
                new List<Tuple<int, int>>() {
                    new Tuple<int, int>(1, 1),
                    new Tuple<int, int>(2, 2),
                    new Tuple<int, int>(1, 3),
                    new Tuple<int, int>(3, 1),
                new Tuple<int, int>(3, 3)};
            GameOfLife singleUniverse = new GameOfLife(univTuple);
            GameOfLife nextUniverse = singleUniverse.Evolve();

            Assert.AreEqual(nextUniverse, new GameOfLife(new List<Tuple<int, int>>() {
                    new Tuple<int, int>(1, 2),
                    new Tuple<int, int>(2, 1),
                    new Tuple<int, int>(2, 3),
                    new Tuple<int, int>(3, 2)}));
        }
    }
}
