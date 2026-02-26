using HomeWork4;

static void Main(string[] args)
{
    var life = new LifeSupportModule("Life Support", 10);
    var science = new ScienceModule("Science Lab", 20);

    life.Start();
    life.PerformDiagnostics();

    science.Start();
    science.PerformDiagnostics();
}