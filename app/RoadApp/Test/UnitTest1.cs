using Microsoft.VisualStudio.TestPlatform.TestHost;
namespace Test
{
    public class UnitTest1
    {
        private static int n;
        [Fact]
        public void FindMinÂistance()
        {
            //Arrange
            n = 3;
            double inf = double.MaxValue;

            double[,] graph = { 
                { inf, 0,    4.07, 1.05 }, 
                { inf, 4.07, 0,    0.6 }, 
                { inf, 1.05, 0.6,  0 }   
            };

            int startPoint = 1;
            int endPoint = 2;

            // Act
            double[] distances = Program.Dijkstra(graph, startPoint);
            //Assert
            Assert.Equal(1.65, distances[endPoint], 2);
        }
    }
}