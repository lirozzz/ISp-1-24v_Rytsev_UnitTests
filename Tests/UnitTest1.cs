using System;
using ISp_1_24v_Rytsev_temp;

namespace Tests
{
    public class UnitTest1
    {
        [Fact]
        public void History_ShouldBeEmpty()
        {
            // Arrange
            RytsevConverter converter = new RytsevConverter();

            // Act
            List<ConversionRecord> history = converter.GetHistory();

            // Assert
            Assert.Empty(history);
        }
        [Fact]
        public void CelsiaToFarengeit_PositiveValue()
        {
            // Arrange
            double celsia = 25;
            double expected = 77;
            RytsevConverter converter = new RytsevConverter();

            // Act
            double result = converter.CelsiaToFarengeit(celsia);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void CelsiaToFarengeit_NegativeValue()
        {
            // Arrange
            double celsia = -3;
            double expected = 26.6;
            RytsevConverter converter = new RytsevConverter();

            // Act
            double result = converter.CelsiaToFarengeit(celsia);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void CelsiaToFarengeit_ZeroValue()
        {
            // Arrange
            double celsia = 0;
            double expected = 32;
            RytsevConverter converter = new RytsevConverter();

            // Act
            double result = converter.CelsiaToFarengeit(celsia);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void FarengeitToCelsia_PositiveValue()
        {
            // Arrange
            double farengeit = 77;
            double expected = 25;
            RytsevConverter converter = new RytsevConverter();

            // Act
            double result = converter.FarengeitToCelsia(farengeit);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void FarengeitToCelsia_NegativeValue()
        {
            // Arrange
            double farengeit = -4;
            double expected = -20;
            RytsevConverter converter6 = new RytsevConverter();

            // Act
            double result = converter6.FarengeitToCelsia(farengeit);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void FarengeitToCelsia_ZeroValue()
        {
            // Arrange
            double farengeit = 32;
            double expected = 0;
            RytsevConverter converter = new RytsevConverter();

            // Act
            double result = converter.FarengeitToCelsia(farengeit);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void MetrToPadi_PositiveValue()
        {
            // Arrange
            double metr = 10;
            double expected = 56.243; // 10 / 0.1778 = 56.243
            RytsevConverter converter = new RytsevConverter();

            // Act
            double result = converter.MetrsToPadi(metr);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void MetrToPadi_NegativeValue()
        {
            // Arrange
            double metr = -5;
            double expected = -28.1215; // -5 / 0.1778 = -28.1215
            RytsevConverter converter = new RytsevConverter();

            // Act
            double result = converter.MetrsToPadi(metr);

            // Assert
            Assert.Equal(expected, result, 4);
        }

        [Fact]
        public void MetrToPadi_ZeroValue()
        {
            // Arrange
            double metr = 0;
            double expected = 0;
            RytsevConverter converter = new RytsevConverter();

            // Act
            double result = converter.MetrsToPadi(metr);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void PadiToMetr_PositiveValue()
        {
            // Arrange
            double padi = 56.243;
            double expected = 10; // 56.243 * 0.1778 = 10
            RytsevConverter converter = new RytsevConverter();

            // Act
            double result = converter.PadiToMetrs(padi);

            // Assert
            Assert.Equal(expected, result, 3);
        }

        [Fact]
        public void PadiToMetr_NegativeValue()
        {
            // Arrange
            double padi = -28.1215;
            double expected = -5; // -28.1215 * 0.1778 = -5
            RytsevConverter converter = new RytsevConverter();

            // Act
            double result = converter.PadiToMetrs(padi);

            // Assert
            Assert.Equal(expected, result, 3);
        }

        [Fact]
        public void PadiToMetr_ZeroValue()
        {
            // Arrange
            double padi = 0;
            double expected = 0;
            RytsevConverter converter = new RytsevConverter();

            // Act
            double result = converter.PadiToMetrs(padi);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void KilogramsToFunti_PositiveValue()
        {
            // Arrange
            double kg = 5;
            double expected = 11.025; // 5 * 2.205 = 11.025
            RytsevConverter converter = new RytsevConverter();

            // Act
            double result = converter.KilogramsToFunti(kg);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void KilogramsToFunti_NegativeValue()
        {
            // Arrange
            double kg = -3;
            double expected = -6.615; // -3 * 2.205 = -6.615
            RytsevConverter converter = new RytsevConverter();

            // Act
            double result = converter.KilogramsToFunti(kg);

            // Assert
            Assert.Equal(expected, result, 3);
        }

        [Fact]
        public void KilogramsToFunti_ZeroValue()
        {
            // Arrange
            double kg = 0;
            double expected = 0;
            RytsevConverter converter = new RytsevConverter();

            // Act
            double result = converter.KilogramsToFunti(kg);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void FuntiToKilograms_PositiveValue()
        {
            // Arrange
            double fun = 11.025;
            double expected = 5; // 11.025 / 2.205 = 5
            RytsevConverter converter = new RytsevConverter();

            // Act
            double result = converter.FuntiToKilograms(fun);

            // Assert
            Assert.Equal(expected, result, 3);
        }

        [Fact]
        public void FuntiToKilograms_NegativeValue()
        {
            // Arrange
            double fun = -6.615;
            double expected = -3; // -6.615 / 2.205 = -3
            RytsevConverter converter = new RytsevConverter();

            // Act
            double result = converter.FuntiToKilograms(fun);

            // Assert
            Assert.Equal(expected, result, 3);
        }

        [Fact]
        public void FuntiToKilograms_ZeroValue()
        {
            // Arrange
            double fun = 0;
            double expected = 0;
            RytsevConverter converter = new RytsevConverter();

            // Act
            double result = converter.FuntiToKilograms(fun);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void History_ContainsRecords()
        {
            // Arrange
            double celsia = 25;
            double metr = 10;
            double kg = 5;
            RytsevConverter converter = new RytsevConverter();

            // Act
            converter.CelsiaToFarengeit(celsia);
            converter.MetrsToPadi(metr);
            converter.KilogramsToFunti(kg);

            List<ConversionRecord> history = converter.GetHistory();

            // Assert - используем ТОЧНО такие же названия, как в конвертере
            Assert.Contains(history, r => r.InputValue == 25 && r.ConversionType == "Цельсия-фаренгейт" && r.Result == 77);
            Assert.Contains(history, r => r.InputValue == 10 && r.ConversionType == "Метры-Пяди" && Math.Abs(r.Result - 56.243) < 0.001);
            Assert.Contains(history, r => r.InputValue == 5 && r.ConversionType == "Килограммы-фунты" && Math.Abs(r.Result - 11.025) < 0.001);
        }

        [Fact]
        public void History_IsEmpty()
        {
            // Arrange
            RytsevConverter converter = new RytsevConverter();

            // Выполняем несколько операций конвертации
            converter.CelsiaToFarengeit(25);
            converter.MetrsToPadi(10);
            converter.KilogramsToFunti(5);

            // Проверяем, что история не пуста перед очисткой
            Assert.NotEmpty(converter.GetHistory());

            // Act
            converter.ClearHistory();
            var history = converter.GetHistory();

            // Assert
            Assert.Empty(history);
        }

    }
}