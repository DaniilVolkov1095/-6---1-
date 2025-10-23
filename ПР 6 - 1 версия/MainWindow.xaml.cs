using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ПР_6___1_версия
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        // Создаем экземпляры объектов класса (MyLorry)
        //MYCar car;
        //MYCar car2;
        MyLorry lorry;
        MyLorry lorry2;

        // Обработчик события кнопки "Показать информацию"
        private void btnShowInfo_Click(object sender, RoutedEventArgs e)
        {


            string info = ""; // Создаем пустую строку для дальнейшего хранения результатов
            // Проверка, созданы ли два грузовика
            if (lorry == null && lorry2 == null)
            {
                MessageBox.Show("Сначало создайте два автомобиля");
                return; // Выходим из метода

            }
            // Проверка, создан ли первый грузовик
            if (lorry == null)
            {
                MessageBox.Show("Сначало создайте первый грузовик");
                return; // Выходим из метода
            }
            // Проверка, создан ли второй автомобиль
            if (lorry2 == null)
            {
                MessageBox.Show("Сначало создайте второй грузовик");
                return; // Выходим из метода
            }

            info = info + " Первый грузовик - " + lorry.Show() + " и Второй грузовик - " + lorry2.Show();
            tbresult.Text = info.ToString(); // Выводим в результатирующий текст бокс ответ


        }
        // Обработчи события кнопки "Очистить результат"
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            // Очищаем все текстовые поля, дабы вручную их не очищать
            tbresult.Clear();
            tbinputbrand1.Clear();
            tbinputcylinders1.Clear();
            tbinputpower1.Clear();
            tbinputbrand2.Clear();
            tbunputcylinders2.Clear();
            tbinputpower2.Clear();
            tbinputcapacitycar1.Clear();
            tbinputcapacitycar2.Clear();


        }
        // Обработчик события кнопки "О программе"
        private void btnAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Практическая работа №6  , Волков Даниил ИСП-31, Использовать класс Саr (машина), характеризуемый торговой маркой (строка), \r\nчислом цилиндров, мощностью. Создать производный класс Lorry (грузовик), \r\nхарактеризуемый также грузоподъемностью кузова. Определить функции \r\nпереназначения марки и изменения грузоподъемности. ");
        }
        // Обработчик события кнопки "Выход"
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();

        }
        // Обработчик события кнопки создать объект
        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {

            // Проверяем, что поле марки не пустое
            if (string.IsNullOrWhiteSpace(tbinputbrand1.Text))
            {
                MessageBox.Show("Введите марку автомобиля");
                return;
            }
            // Пытаемся преобразовать данные в целые числа и также грузоподъемность в вещественный тип
            if (int.TryParse(tbinputcylinders1.Text, out int cylinders) &&
                int.TryParse(tbinputpower1.Text, out int power) && double.TryParse(tbinputcapacitycar1.Text, out double capacity1))
            {
                try // Создаем новый объект автомобиля с введенными параметрами
                {
                    lorry = new MyLorry(tbinputbrand1.Text, cylinders, power, capacity1);
                    MessageBox.Show("Грузовик создан успешно!"); // Сообщение об успехе
                }
                catch (ArgumentException ex) // Обрабатываем исключения (например, отрицательные числа)
                {
                    MessageBox.Show($"Ошибка создания грузовика: {ex.Message}");
                }

            }
            // Если не удалось преобразовать
            else
            {
                MessageBox.Show("Введите корректные числовые значения");
            }
        }
        // Обработчик для установки только марки
        private void btnSetBrand_Click(object sender, RoutedEventArgs e)
        {
            if (lorry == null && lorry2 == null)
            {
                MessageBox.Show("Сначало создайте оба грузовика");
                return;
            }
            if (lorry == null) // Проверка, существует ли автомобиль
            {
                MessageBox.Show("Сначала создайте первый грузовик");
                return;
            }
            if (lorry2 == null)
            {
                MessageBox.Show("Сначало создайте второй грузовик");
                return;
            }
            // Проверка, что строки пустые
            if (string.IsNullOrWhiteSpace(tbinputbrand1.Text) && string.IsNullOrWhiteSpace(tbinputbrand2.Text))
            {
                MessageBox.Show("Введите марки грузовиков");
                return;
            }


            try // Используем try-catch для обработки возможных исключений
            {

                // Вызываем метод SetParams для установки новых марок автомобилей
                lorry.SetParams(tbinputbrand1.Text);
                lorry2.SetParams(tbinputbrand2.Text);

                MessageBox.Show("Марки грузовиков успешно изменены!"); // Если все хорошо - выводим сообщение
                                                                       // Обновляем результат - показываем актуальную информацию об автомобиле


                //  Вызываем метод, который уже умеет показывать оба грузовика
                btnShowInfo_Click(sender, e);
            }
            catch (Exception ex)

            {
                // Выводим сообщение об ошибке
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        // Обработчик для установки марки и кол/ва цилиндров
        private void btnSetBrandCylinders_Click(object sender, RoutedEventArgs e)
        {
            // Проверка, что оба грузовика создано
            if (lorry == null && lorry2 == null)
            {
                MessageBox.Show("Сначало создайте оба автомобиль");
                return;
            }


            // Проверка, что 1 грузовик создан
            if (lorry == null)
            {
                MessageBox.Show("Сначала создайте объект автомобиля!");
                return;
            }
            // Проверка, что 2 грузовик создан
            if (lorry2 == null)
            {
                MessageBox.Show("Сначало создайте второй грузовик");
                return;
            }

            // Проверка, что строки пустые
            if (string.IsNullOrWhiteSpace(tbinputbrand1.Text) && string.IsNullOrWhiteSpace(tbinputbrand2.Text))
            {
                MessageBox.Show("Введите марки грузовиков");
                return;
            }
            // Если не удалось преобразовать в целочисленный тип
            if (!int.TryParse(tbinputcylinders1.Text, out int cylinders) || !int.TryParse(tbunputcylinders2.Text, out int cylinders2))
            {
                // Выводим сообщение
                MessageBox.Show("Введите корректное количество цилиндров");
                return;
            }
            // Если в строке есть значение марки и кол/во цилиндров корректное
            try
            {
                // Вызываем метод SetParams для установки новой марки автомобиля и кол/ва цилиндров
                lorry.SetParams(tbinputbrand1.Text, cylinders);
                lorry2.SetParams(tbinputbrand2.Text, cylinders2);
                MessageBox.Show("Марка и количество цилиндров успешно изменены!");
                // Обновляем результат - показываем актуальную информацию об автомобиле
                //tbresult.Text = car.Show();
                //tbresult.Text = car2.Show();
                //  Вызываем метод, который уже умеет показывать оба грузовика
                btnShowInfo_Click(sender, e);
            }
            // Если возникло исключение
            catch (ArgumentException ex)
            {
                // Выводим сообщение об ошибке
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
        // Обработчик для установки всех параметров
        private void btnSetAll_Click(object sender, RoutedEventArgs e)
        {
            // Проверка, что оба грузовика создано
            if (lorry == null && lorry2 == null)
            {
                MessageBox.Show("Сначало создайте оба грузовика");
                return;
            }


            // Проверка, что первый грузовик создан
            if (lorry == null)
            {
                MessageBox.Show("Сначала создайте оба грузовика!");
                return;
            }
            // Проверка, что 2 автомобиль создан
            if (lorry2 == null)
            {
                MessageBox.Show("Сначало создайте второй грузовик");
                return;
            }



            // Проверка на ввод корректных марок
            if (string.IsNullOrWhiteSpace(tbinputbrand1.Text) || string.IsNullOrWhiteSpace(tbinputbrand2.Text))
            {
                MessageBox.Show("Введите марки грузовиков");
                return;
            }
            // Проверка на ввод корректных значений
            if (!int.TryParse(tbinputcylinders1.Text, out int cylinders) ||
                !int.TryParse(tbinputpower1.Text, out int power) || !int.TryParse(tbunputcylinders2.Text, out int cylinders2) || !int.TryParse(tbinputpower2.Text, out int power2))
            {
                MessageBox.Show("Введите корректные числовые значения");
                return;
            }
            // Если значения корректные
            try
            {
                lorry.SetParams(tbinputbrand1.Text, cylinders, power);
                lorry2.SetParams(tbinputbrand2.Text, cylinders2, power2);
                MessageBox.Show("Все параметры грузовика успешно изменены!");
                //tbresult.Text = car.Show();
                //  Вызываем метод, который уже умеет показывать оба автомобиля
                btnShowInfo_Click(sender, e);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
        // Обработчик для установки кол/ва цилиндров и мощности
        private void btnSetCylindersPower_Click(object sender, RoutedEventArgs e)
        {
            // Проверка, что оба грузовика созданы
            if (lorry == null && lorry2 == null)
            {
                MessageBox.Show("Сначало создайте оба автомобиль");
                return;
            }


            // Проверка, что первый грузовик создан
            if (lorry == null)
            {
                MessageBox.Show("Сначала создайте первый грузовик!");
                return;
            }
            // Проверка, что 2 автомобиль создан
            if (lorry2 == null)
            {
                MessageBox.Show("Сначало создайте второй грузовик");
                return;
            }

            // Проверка, что данные некорректные
            if (!int.TryParse(tbinputcylinders1.Text, out int cylinders) ||
                !int.TryParse(tbinputpower1.Text, out int power) || !int.TryParse(tbunputcylinders2.Text, out int cylinders2) || !int.TryParse(tbinputpower2.Text, out int power2))
            {
                MessageBox.Show("Введите корректные числовые значения");
                return;
            }

            try
            {
                lorry.SetParams(cylinders, power);
                lorry2.SetParams(cylinders2, power2);
                MessageBox.Show("Количество цилиндров и мощность успешно изменены!");
                //tbresult.Text = car.Show();
                //  Вызываем метод, который уже умеет показывать оба автомобиля
                btnShowInfo_Click(sender, e);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }

        }
        // Обработчик для создания грузовика по умолчанию
        private void btnCreateDefault_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                lorry = new MyLorry(); // Используем конструктор по умолчанию
                MessageBox.Show("Грузовик по умолчанию создан успешно!\nМарка: Вольво, Цилиндры: 6, Мощность: 390 л.с.");
                // Выводим данные в текстовое поле
                tbresult.Text = lorry.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания грузовика: {ex.Message}");
            }
        }
        // Обработчик события "Очистить марки автомобилей"

        private void btnCleartbBrand_Click(object sender, RoutedEventArgs e)
        {
            tbinputbrand1.Clear();
            tbinputbrand2.Clear();
        }
        // Обработчик события "Очистить кол/во цилиндров автомобилей"

        private void btnCleartbCylinders_Click(object sender, RoutedEventArgs e)
        {
            tbinputcylinders1.Clear();
            tbunputcylinders2.Clear();
        }
        // Обработчик события "Очистить мощности грузовиков"
        private void btnCleartbPower_Click(object sender, RoutedEventArgs e)
        {
            tbinputpower1.Clear();
            tbinputpower2.Clear();
        }
        // Обработчик события "Создать второй грузовик"
        private void btnCreateCar2_Click(object sender, RoutedEventArgs e)
        {
            // Проверка, что строка пустая
            if (string.IsNullOrWhiteSpace(tbinputbrand2.Text))
            {
                MessageBox.Show("Введите марку второго грузовика");
                return;
            }
            // Проверка, что введенные числа корректные
            if (int.TryParse(tbunputcylinders2.Text, out int cylinders2) &&
                int.TryParse(tbinputpower2.Text, out int power2) && double.TryParse(tbinputcapacitycar2.Text, out double capacity2))
            {
                try
                {
                    // Создаем второй грузовик
                    lorry2 = new MyLorry(tbinputbrand2.Text, cylinders2, power2, capacity2);
                    MessageBox.Show("Второй грузовик создан успешно!"); // При успехе выводим это сообщение
                }
                catch (ArgumentException ex) // Если числа некорректные (отрицательные), выводим ошибку
                {
                    MessageBox.Show($"Ошибка создания грузовика: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Введите корректные числовые значения");
            }
        }
        // Обработчик события "Увелечения мощности второго грузовика
        private void btnincrease2_Click(object sender, RoutedEventArgs e)
        {
            if (lorry2 == null)
            {
                MessageBox.Show("Сначала создайте второй грузовик");
                return;
            }
            //lorry2++; 
            // Увеличим мощность на  1
            lorry2.IncreasePower();
            MessageBox.Show("Мощность 2 грузовика увеличина на 1 лс");
            //tbresult.Text = car.Show();
            //  Вызываем метод, который уже умеет показывать оба автомобиля
            btnShowInfo_Click(sender, e);
        }
        // Обработчик события "Увелечения мощности 1 авто"

        private void btnincrease_Click(object sender, RoutedEventArgs e)
        {
            if (lorry == null)
            {
                MessageBox.Show("Сначала создайте первый грузовик");
                return;
            }
            // lorry++
            lorry.IncreasePower(); // Увеличим мощность на  1
            MessageBox.Show("Мощность 1 автомобиля увеличина на 1 лс");
            // tbresult.Text = car.Show();
            // Вызываем метод, который уже умеет показывать оба автомобиля
            btnShowInfo_Click(sender, e);

        }
        // Обработчик события "Увелечение мощности двух грузовиков
        private void btnincreaseall_Click(object sender, RoutedEventArgs e)
        {
            if (lorry == null || lorry2 == null)
            {
                MessageBox.Show("Сначала создайте второй грузовик");
                return;
            }
            // lorry++
            lorry.IncreasePower();
            // lorry2++
            lorry2.IncreasePower();
            MessageBox.Show("Мощность двух грузовиков увеличина на 1 лс");
            // Вызываем метод, который уже умеет показывать оба автомобиля
            btnShowInfo_Click(sender, e);
        }
        // Обработчик события сравнение грузовиков
        private void btncompare_Click(object sender, RoutedEventArgs e)
        {
            if (lorry == null && lorry2 == null)
            {
                MessageBox.Show("Сначало создайте оба грузовика");
                return;

            }
            if (lorry == null)
            {
                MessageBox.Show("Сначало создайте первый грузовик");
                return;
            }
            if (lorry2 == null)
            {
                MessageBox.Show("Сначало создайте второй грузовик");
                return;
            }
            // Сравниваем
            if (lorry > lorry2)
            {
                MessageBox.Show("Первый грузовик круче второго");

            }
            else if (lorry < lorry2)
            {
                MessageBox.Show("Второй грузовик круче первого");

            }
            else
            {
                MessageBox.Show("Грузовики одинаковые");
            }
        }
        // Обработчик события "Очистить грузоподъемности
        private void btnClearCapacytis_Click(object sender, RoutedEventArgs e)
        {
            tbinputcapacitycar1.Clear();
            tbinputcapacitycar2.Clear();
        }
        // Обработчик события "Изменить грузоподъемности"
        private void btnSetCapacity_Click(object sender, RoutedEventArgs e)
        {
            // Проверка, что оба грузовика созданы
            if (lorry == null && lorry2 == null)
            {
                MessageBox.Show("Сначало создайте оба автомобиль");
                return;
            }


            // Проверка, что первый грузовик создан
            if (lorry == null)
            {
                MessageBox.Show("Сначала создайте первый грузовик!");
                return;
            }
            // Проверка, что 2 автомобиль создан
            if (lorry2 == null)
            {
                MessageBox.Show("Сначало создайте второй грузовик");
                return;
            }
            // Проверка, корректные ли значения мы вводим в грузоподъемность
            // Если не корректные
            if (double.TryParse(tbinputcapacitycar1.Text, out double capacity) && double.TryParse(tbinputcapacitycar2.Text, out double capacity2))
            {
                try
                {
                    // Изменяем грузоподъемность первого грузовика
                    lorry.SetParamsCapacity(capacity);

                    // Изменяем грузоподъемность второго грузовика
                    lorry2.SetParamsCapacity(capacity2);

                    MessageBox.Show("Грузоподъемность успешно изменена!");

                    // Обновляем отображение информации
                    btnShowInfo_Click(sender, e);
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show($"Ошибка изменения грузоподъемности: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Введите корректные значения грузоподъемности");
                return;
            }
        }
    }
}




        
    


