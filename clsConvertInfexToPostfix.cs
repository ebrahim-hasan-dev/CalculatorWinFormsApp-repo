using System;
using System.Collections.Generic;


namespace Calculator
{
    public static class clsConvertInfexToPostfix
    {
        enum Operators { openbracket = 0, add = 1, sub = 1, multi = 2, div = 2 };

        static short GetPriorityOperator(char Operator)
        {
            switch (Operator)
            {
                case '+':
                    {
                        return (short)Operators.add;
                    }
                case '-':
                    {
                        return (short)Operators.sub;
                    }

                case '/':
                    {
                        return (short)Operators.div;
                    }
                case '*':
                    {
                        return (short)Operators.multi;
                    }
                case '(':
                    {
                        return (short)Operators.openbracket;
                    }
                default:
                    {
                        return 0;
                    }
            }
        }

        static bool DoesOperator_1HavePriorityOverOperator_2(char Operator1, char Operator2)
        {
            short op1 = GetPriorityOperator(Operator1);
            short op2 = GetPriorityOperator(Operator2);

            return op1 > op2;
        }

        static bool ItIsCharacterIDoNotNeed(char ch)
        {
            if (!char.IsDigit(ch) && ch != '/' && ch != '*' && ch != '-' && ch != '+' && ch != '(' && ch != ')' && ch != '.')
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static string ConvertInfixToPostfix(string ExpressionAsInfix)
        {
            string Postfix = "";

            Stack<char> s = new Stack<char>();

            for (short j = 0; j < ExpressionAsInfix.Length; j++)
            {
                if (ItIsCharacterIDoNotNeed(ExpressionAsInfix[j]))
                    continue;

                else if (char.IsDigit(ExpressionAsInfix[j]) || ExpressionAsInfix[j] == '.')
                {
                    Postfix += ExpressionAsInfix[j];

                    if (j + 1 >= ExpressionAsInfix.Length || (!char.IsDigit(ExpressionAsInfix[j + 1]) && ExpressionAsInfix[j + 1] != '.'))
                    {
                        // this -> ' ' must be here, becuase this function -> MakeSureWeAreGetFullNumber depend on excist space after number 
                        Postfix += ' ';
                    }
                    else
                    {
                        while (j + 1 < ExpressionAsInfix.Length && (char.IsDigit(ExpressionAsInfix[j + 1]) || ExpressionAsInfix[j + 1] == '.'))
                        {
                            ++j;
                            Postfix += ExpressionAsInfix[j];
                        }

                        // this -> ' ' must be here, becuase this function -> MakeSureWeAreGetFullNumber depend on excist space after number 
                        Postfix += ' ';
                    }
                }

                else if (ExpressionAsInfix[j] == '/' || ExpressionAsInfix[j] == '*' || ExpressionAsInfix[j] == '-' || ExpressionAsInfix[j] == '+' || ExpressionAsInfix[j] == '(')
                {
                    if (s.Count == 0 || ExpressionAsInfix[j] == '(')
                    {
                        s.Push(ExpressionAsInfix[j]);
                    }
                    else
                    {
                        while (!DoesOperator_1HavePriorityOverOperator_2(ExpressionAsInfix[j], s.Peek()))
                        {
                            Postfix += s.Pop();
                            Postfix += ' ';

                            if (s.Count == 0)
                                break;
                        }

                        s.Push(ExpressionAsInfix[j]);
                    }
                }

                else if (ExpressionAsInfix[j] == ')')
                {
                    while (s.Peek() != '(')
                    {
                        Postfix += s.Peek();
                        Postfix += ' ';
                        s.Pop();
                    }

                    s.Pop();
                }

            }

            while (s.Count != 0)
            {
                Postfix += s.Peek();
                s.Pop();
            }

            return Postfix;
        }


    }
}
