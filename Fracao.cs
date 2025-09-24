using System;
using System.Globalization;

public class Fracao
{
    public int Numerador { get; private set; }
    public int Denominador { get; private set; }

    public Fracao(int numerador, int denominador)
    {
        InicializarEsimplificar(numerador, denominador);
    }

    public Fracao(int numeroInteiro)
    {
        InicializarEsimplificar(numeroInteiro, 1);
    }

    public Fracao(string fracaoTexto)
    {
        string[] partes = fracaoTexto.Split('/');
        if (partes.Length != 2)
        {
            throw new FormatException("O texto da fração deve estar no formato 'numerador/denominador'.");
        }

        int num = int.Parse(partes[0]);
        int den = int.Parse(partes[1]);
        
        InicializarEsimplificar(num, den);
    }

    public Fracao(double numeroDecimal)
    {
        string textoDecimal = numeroDecimal.ToString(CultureInfo.InvariantCulture);
        int casasDecimais = 0;
        
        if (textoDecimal.Contains("."))
        {
            casasDecimais = textoDecimal.Length - textoDecimal.IndexOf('.') - 1;
        }

        int den = (int)Math.Pow(10, casasDecimais);
        int num = (int)(numeroDecimal * den);

        InicializarEsimplificar(num, den);
    }

    private void InicializarEsimplificar(int num, int den)
    {
        if (den == 0)
        {
            throw new ArgumentException("O denominador não pode ser zero.");
        }

        if (den < 0)
        {
            num *= -1;
            den *= -1;
        }

        int divisorComum = CalcularMDC(num, den);
        this.Numerador = num / divisorComum;
        this.Denominador = den / divisorComum;
    }

    private int CalcularMDC(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);

        while (b != 0)
        {
            int resto = a % b;
            a = b;
            b = resto;
        }
        return a;
    }

    public Fracao Somar(Fracao otherFraction)
    {
        int novoNumerador = (this.Numerador * otherFraction.Denominador) + (otherFraction.Numerador * this.Denominador);
        int novoDenominador = this.Denominador * otherFraction.Denominador;
        return new Fracao(novoNumerador, novoDenominador);
    }

    public Fracao Somar(int numeroInteiro) => Somar(new Fracao(numeroInteiro));

    public override string ToString() => $"{Numerador}/{Denominador}";

    public override bool Equals(object? obj)
    {
        if (obj is Fracao outra)
        {
            return this.Numerador == outra.Numerador && this.Denominador == outra.Denominador;
        }
        return false;
    }

    public override int GetHashCode() => HashCode.Combine(Numerador, Denominador);


    public static Fracao operator +(Fracao f1, Fracao f2) => f1.Somar(f2);
    public static Fracao operator +(Fracao f, int numero) => f.Somar(new Fracao(numero));
    public static Fracao operator +(Fracao f, double numero) => f.Somar(new Fracao(numero));
    public static Fracao operator +(Fracao f, string texto) => f.Somar(new Fracao(texto));

    public static bool operator ==(Fracao f1, Fracao f2) => f1.Equals(f2);
    public static bool operator !=(Fracao f1, Fracao f2) => !f1.Equals(f2);
    
    public static bool operator <(Fracao f1, Fracao f2) => (long)f1.Numerador * f2.Denominador < (long)f2.Numerador * f1.Denominador;
    public static bool operator >(Fracao f1, Fracao f2) => (long)f1.Numerador * f2.Denominador > (long)f2.Numerador * f1.Denominador;
    public static bool operator <=(Fracao f1, Fracao f2) => (long)f1.Numerador * f2.Denominador <= (long)f2.Numerador * f1.Denominador;
    public static bool operator >=(Fracao f1, Fracao f2) => (long)f1.Numerador * f2.Denominador >= (long)f2.Numerador * f1.Denominador;

    public bool IsPropria => Math.Abs(Numerador) < Denominador;
    public bool IsImpropria => Math.Abs(Numerador) >= Denominador;
    public bool IsAparente => IsImpropria && (Numerador % Denominador == 0);
    public bool IsUnitaria => Numerador == 1;
}