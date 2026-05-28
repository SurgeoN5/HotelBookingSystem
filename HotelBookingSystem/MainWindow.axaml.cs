using Avalonia.Controls;
using System;

namespace HotelBookingSystem
{
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
        }



        private void ReadyBt_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTb.Text))
            {
                ItogLb.Content = "Введите имя";
                return;
            }
            string name = NameTb.Text;

            if (string.IsNullOrWhiteSpace(CityTb.Text))
            {
                ItogLb.Content = "Введите Город";
                return;
            }
            string city = CityTb.Text;

            if (DateInDP.SelectedDate == null || DateOutDP.SelectedDate == null)
            {
                ItogLb.Content = "Выберите даты проживания";
                return;
            }

            if (DateInDP.SelectedDate < DateTime.Now.Date)
            {
                ItogLb.Content = "Дата заезда не может быть меньше сегодняшней даты";
                return;
            }

            if(DateOutDP.SelectedDate < DateInDP.SelectedDate)
            {
                ItogLb.Content = "Дата выезда не может быть раньше даты заезда";
                return;
            }
            DateTime DateIn = DateInDP.SelectedDate.Value.Date;
            DateTime DateOut = DateOutDP.SelectedDate.Value.Date;

            int days = (DateOut - DateIn).Days;
            int price = days * 4500;
            double totalPrice = price;
            int DateToTrip = (DateIn - DateTime.Today).Days;
            if (days > 7 && DateToTrip < 3)
            {
                totalPrice *= 0.95;
            }
            else if (days > 7)
            {
                totalPrice *= 0.9;
            }
            else if (DateToTrip < 3)
            {
                totalPrice *= 1.05;
            }

            ItogLb.Content = $"Бронирование оформлено\nКлиент: {name}\nГород: {city}\nЗаезд: {DateIn}\nВыезд: {DateOut}\n" +
                $"Количесвто дней: {days}\nСтоимость: {totalPrice}\nДо поездки: {DateToTrip}";
        }
    }
}