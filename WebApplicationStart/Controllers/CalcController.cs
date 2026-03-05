using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebApplicationStart.Controllers
{
    public class CalcController : Controller
    {
        public string Index(double a = 0, double b = 0,string с = "+")
        {
            с = System.Net.WebUtility.UrlDecode(с);
            double result = 0;
            switch (с)
            {
                case "+": result = a + b; break;
                case "-": result = a - b; break;
                case "*": result = a * b; break;
                case "/": if (b == 0) return "Ошибка: Деление на ноль невозможно"; result = a / b; break;
                default: return "Ошибка: Некорректная операция. Допустимые операции: +, -, *, /\r\nПример: https://localhost:5001/calc/index?a=1&b=3&c=+";
            }
            return $"{a} {с} {b} = {result}";
        }
    }
}