using System;

namespace Tymakov12_DZ10.DOMZADANIE_12._1
{
    public class ComplexNumber
    {
        public double Real { get; set; }
        public double Imaginary { get; set; }

        public ComplexNumber(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        // Оператор сложения
        public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.Real + b.Real, a.Imaginary + b.Imaginary);
        }

        // Оператор вычитания
        public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.Real - b.Real, a.Imaginary - b.Imaginary);
        }

        // Оператор умножения
        public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)
        {
            double real = a.Real * b.Real - a.Imaginary * b.Imaginary;
            double imaginary = a.Real * b.Imaginary + a.Imaginary * b.Real;
            return new ComplexNumber(real, imaginary);
        }

        // Оператор равенства
        public static bool operator ==(ComplexNumber a, ComplexNumber b)
        {
            if (ReferenceEquals(a, b)) 
                return true;
            if (a is null || b is null) 
                return false;
            return a.Real == b.Real && a.Imaginary == b.Imaginary;
        }

        // Оператор неравенства
        public static bool operator !=(ComplexNumber a, ComplexNumber b)
        {
            return !(a == b);
        }

        // Переопределение метода Equals
        public override bool Equals(object obj)
        {
            return this == (obj as ComplexNumber);
        }

        // Переопределение метода GetHashCode
        public override int GetHashCode()
        {
            return (Real, Imaginary).GetHashCode();
        }

        // Переопределение метода ToString
        public override string ToString()
        {
            if (Imaginary == 0) 
                return Real.ToString();
            if (Real == 0) 
                return Imaginary.ToString() + "i";

            string sign = Imaginary > 0 ? "+" : "";
            return $"{Real}{sign}{Imaginary}i";
        }
    }
}