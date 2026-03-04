namespace ISp_1_24v_Rytsev_temp
{



    public class ConversionRecord
    {
        public double InputValue { get; set; }
        public string ConversionType { get; set; }
        public double Result { get; set; }
    }

    public class RytsevConverter
    {
        // Список для хранения записей
        private List<ConversionRecord> ConversionHistory { get; set; } = new List<ConversionRecord>();

        //Получение историй опраций
        public List<ConversionRecord> GetHistory()
        {
            return ConversionHistory;
        }
        // Метод для очистки истории
        public void ClearHistory()
        {
            ConversionHistory.Clear();
        }

        // Приватный метод для сохранения записи
        private void SaveRecord(double input, string type, double result)
        {
            ConversionHistory.Add(new ConversionRecord
            {
                InputValue = input,
                ConversionType = type,
                Result = result
            });
        }

        // Цельсий в Фаренгейт
        public double CelsiaToFarengeit(double celsia)
        {
            double result = (celsia * 1.8) + 32;
            SaveRecord(celsia, "Цельсия-фаренгейт", result);
            return result;
        }

        // Фаренгейт в Цельсий
        public double FarengeitToCelsia(double farengeit)
        {
            double result = (farengeit - 32) / 1.8;
            SaveRecord(farengeit, "Фарегнейт-Цельсия", result);
            return result;
        }

        // Метры в пяди
        public double MetrsToPadi(double metr)
        {
            double result = Math.Round(metr / 0.1778,4);
            SaveRecord(metr, "Метры-Пяди", result);
            return result;
        }

        // Пяди в метры
        public double PadiToMetrs(double padi)
        {
            double result = padi * 0.1778;
            SaveRecord(padi, "Пяди-метры", result);
            return result;
        }

        // Килограммы в фунты
        public double KilogramsToFunti(double kg)
        {
            double result = kg * 2.205;
            SaveRecord(kg, "Килограммы-фунты", result);
            return result;
        }

        // Фунты в килограммы
        public double FuntiToKilograms(double fun)
        {
            double result = fun / 2.205;
            SaveRecord(fun, "Фунты-килограммы", result);
            return result;
        }


    }
}

