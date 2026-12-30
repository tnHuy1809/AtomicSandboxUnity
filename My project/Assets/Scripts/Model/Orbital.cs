using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class Orbital
{
    const int N = 2048;
    const double A0 = 0.529177; // Å

    readonly int n, l, m, am;
    readonly double a, rMax;
    readonly double[] radial, polar;

    public Orbital(int n, int l, int m, double z = 1)
    {
        if (n < 1 || l < 0 || l >= n || Math.Abs(m) > l)
            throw new ArgumentException("Cần n ≥ 1, 0 ≤ l < n, |m| ≤ l");
        this.n = n; this.l = l; this.m = m; am = Math.Abs(m);
        a = A0 / z;
        rMax = a * (2 * n * n + 10 * n);
        radial = Cdf(0, rMax, r => { double v = r * R(r); return v * v; });
        polar = Cdf(-1, 1, x => { double v = P(x); return v * v; });
    }

    public Vector3 Sample(out bool positive)
    {
        double r = Invert(radial, 0, rMax);
        double x = Invert(polar, -1, 1);

        float phi;
        double t;
        do
        {
            phi = Random.value * 2f * Mathf.PI;
            t = m > 0 ? Math.Cos(am * phi) : m < 0 ? Math.Sin(am * phi) : 1;
        } while (Random.value > t * t);

        positive = R(r) * P(x) * t >= 0; // dấu của ψ
        float s = (float)Math.Sqrt(Math.Max(0, 1 - x * x));
        // trục z trong vật lý = trục y của Unity
        return (float)r * new Vector3(s * Mathf.Cos(phi), (float)x, s * Mathf.Sin(phi));
    }

    double R(double r)
    {
        double rho = 2 * r / (n * a);
        int k = n - l - 1, alpha = 2 * l + 1;
        double prev = 1, cur = k == 0 ? 1 : 1 + alpha - rho;
        for (int i = 1; i < k; i++)
            (prev, cur) = (cur, ((2 * i + 1 + alpha - rho) * cur - (i + alpha) * prev) / (i + 1));
        return Math.Pow(rho, l) * Math.Exp(-rho / 2) * cur;
    }

    double P(double x)
    {
        double pmm = 1, s = Math.Sqrt(Math.Max(0, 1 - x * x));
        for (int i = 1; i <= am; i++) pmm *= -(2 * i - 1) * s;
        if (l == am) return pmm;
        double prev = pmm, cur = x * (2 * am + 1) * pmm;
        for (int i = am + 2; i <= l; i++)
            (prev, cur) = (cur, (x * (2 * i - 1) * cur - (i + am - 1) * prev) / (i - am));
        return cur;
    }

    static double[] Cdf(double min, double max, Func<double, double> density)
    {
        var c = new double[N + 1];
        double h = (max - min) / N;
        for (int i = 0; i < N; i++) c[i + 1] = c[i] + density(min + (i + 0.5) * h);
        return c;
    }

    static double Invert(double[] c, double min, double max)
    {
        double u = Random.value * c[N];
        int i = Array.BinarySearch(c, u);
        if (i < 0) i = ~i;
        i = Mathf.Clamp(i, 1, N);
        double f = c[i] > c[i - 1] ? (u - c[i - 1]) / (c[i] - c[i - 1]) : 0;
        return min + (i - 1 + f) * (max - min) / N;
    }

    public double PeakRadius()
    {
        double best = 0, peak = 0;
        for (int i = 1; i <= N; i++)
        {
            double r = rMax * i / N, v = r * R(r);
            if (v * v > best) { best = v * v; peak = r; }
        }
        return peak;
    }

    public double MaxRadius => rMax;

    public double RadialCumulativeProbability(double radius)
    {
        if (radius <= 0) return 0;
        if (radius >= rMax) return 1;

        double position = radius / rMax * N;
        int index = (int)position;
        double fraction = position - index;
        double cumulative = radial[index] + (radial[index + 1] - radial[index]) * fraction;
        return cumulative / radial[N];
    }
}
