using Xunit;

public class PascalTriangleTests
{
    [Fact]
    public void Generate_ReturnsCorrectTriangle_For4Rows()
    {
        int[][] t = PascalTriangle.PascalTriangle.Generate(4);

        Assert.Equal(new int[] { 1 }, t[0]);
        Assert.Equal(new int[] { 1, 1 }, t[1]);
        Assert.Equal(new int[] { 1, 2, 1 }, t[2]);
        Assert.Equal(new int[] { 1, 3, 3, 1 }, t[3]);
    }

    [Fact]
    public void FirstAndLastElementsAlwaysOne()
    {
        int[][] t = PascalTriangle.PascalTriangle.Generate(7);

        for (int i = 0; i < 7; i++)
        {
            Assert.Equal(1, t[i][0]);
            Assert.Equal(1, t[i][i]);
        }
    }
}