using System;
using System.Collections.Generic;

namespace ExpertSystem
{
    [Serializable]
    public class ExpertSystemData
    {
        public List<Proposition> Propositions = new List<Proposition>();
        public List<int> rules = new List<int>(); // Весовые коэффициенты

        // Доп. задание: сохранение текстов исходов
        public string Outcome1Text = "Птица";
        public string Outcome2Text = "Кот";
    }
}