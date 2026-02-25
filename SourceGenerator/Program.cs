namespace SourceGenerator
{
    // Best guide: https://andrewlock.net/creating-a-source-generator-part-6-saving-source-generator-output-in-source-control/
    public class Program
    {
        static void Main(string[] args)
        {
            var x = new SpecificApiClient();

            x.HelloWorld("Hello");

            var y = new SecondApiClient();

            y.HelloWorld("Hi", 2);
        }
    }
}
