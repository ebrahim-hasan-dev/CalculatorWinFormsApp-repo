using System;
using System.Collections.Generic;


namespace Calculator
{
    internal class clsExpressionEvaluation
    {
        static double Calc(char ch, double num1, double num2)
        {
            switch (ch)
            {
                case '+':
                    {
                        return num1 + num2;
                    }
                case '-':
                    {
                        return num1 - num2;
                    }
                case '/':
                    {
                        return num1 / num2;
                    }
                case '*':
                    {
                        return num1 * num2;
                    }
                default:
                    return 0d;
            }

        }

        static double MakeSureWeAreGetFullNumber(string str, ref int index)
        {
            double num = 0d;

            short len = 1;

            for (int i = index + 1; i < str.Length; i++)
            {
                if (!char.IsDigit(str[i]) && str[i] != '.')
                {
                    string NumAsString = str.Substring(index, len);
                    double.TryParse(NumAsString, out num);
                    index = i;
                    break;
                }

                len++;
            }

            return num;
        }

        static public double PerformExpressionEvaluation(string ExpressionAsPostfix)
        {
            Stack<double> s = new Stack<double>();

            for (int i = 0; i < ExpressionAsPostfix.Length; i++)
            {
                if (char.IsDigit(ExpressionAsPostfix[i]))
                {
                    s.Push(MakeSureWeAreGetFullNumber(ExpressionAsPostfix, ref i));
                }

                else if (ExpressionAsPostfix[i] == '/' || ExpressionAsPostfix[i] == '*' || ExpressionAsPostfix[i] == '-' || ExpressionAsPostfix[i] == '+')
                {
                    double SecondOperand = s.Pop();

                    double FirstOperand = s.Pop();

                    s.Push(Calc(ExpressionAsPostfix[i], FirstOperand, SecondOperand));
                }
            }

            return s.Peek();

        }
    }
}
