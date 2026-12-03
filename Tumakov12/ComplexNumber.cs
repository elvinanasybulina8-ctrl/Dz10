using System;

namespace TumakovLabs
{
    public class ComplexNumber
    {
        public double Real { get; set; }
        public double Imaginary { get; set; }

        public ComplexNumber(double real = 0, double imaginary = 0)
        {
            this.Real = real;
            this.Imaginary = imaginary;
        }

        public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.Real + b.Real, a.Imaginary + b.Imaginary);
        }

        public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.Real - b.Real, a.Imaginary - b.Imaginary);
        }

        public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)
        {
            double realPart = a.Real * b.Real - a.Imaginary * b.Imaginary;
            double imagPart = a.Real * b.Imaginary + a.Imaginary * b.Real;
            return new ComplexNumber(realPart, imagPart);
        }

        public static bool operator ==(ComplexNumber a, ComplexNumber b)
        {
            if ((object)a == null || (object)b == null)
            {
                return object.ReferenceEquals(a, b);
            }
            return a.Equals(b);
        }

        public static bool operator !=(ComplexNumber a, ComplexNumber b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (!(obj is ComplexNumber))
            {
                return false;
            }

            ComplexNumber other = (ComplexNumber)obj;
            return Math.Abs(this.Real - other.Real) < Double.Epsilon &&
                   Math.Abs(this.Imaginary - other.Imaginary) < Double.Epsilon;
        }

        public override int GetHashCode()
        {
            return Real.GetHashCode() ^ Imaginary.GetHashCode();
        }

        public override string ToString()
        {
            if (Imaginary >= 0)
            {
                return $"{Real}+{Imaginary}i";
            }
            else
            {
                return $"{Real}{Imaginary}i";
            }
        }
    }
}
