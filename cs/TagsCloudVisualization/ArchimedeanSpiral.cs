namespace TagsCloudVisualization;

public class ArchimedeanSpiral
{
    private readonly double _k;

    public ArchimedeanSpiral(double k)
    {
        _k = k;
    }

    public static double GetX(double rho, double phi) => rho * Math.Cos(phi);

    public static double GetY(double rho, double phi) => rho * Math.Sin(phi);

    public double GetX(double phi) => GetRho(phi) * Math.Cos(phi);

    public double GetY(double phi) => GetRho(phi) * Math.Sin(phi);

    public double GetRho(double phi) => phi * _k;
}
