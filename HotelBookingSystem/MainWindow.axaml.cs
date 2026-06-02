using Avalonia.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HotelBookingSystem
{
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
            List<Gender> genders = new List<Gender>()
            {
                new Gender(){Id=1, Name="Мужской"},
                new Gender(){Id=2, Name="Женский"}
            };
            GenderTwoCb.ItemsSource = genders.Select(n => n.Name);

        }



        private void ReadyBt_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            StringBuilder errorString = new StringBuilder();

            if (string.IsNullOrWhiteSpace(NameTb.Text))
            {
                ItogLb.Content = errorString.AppendLine("Введите имя");
            }
            else if (string.IsNullOrWhiteSpace(CityTb.Text))
            {
                ItogLb.Content = errorString.AppendLine("Введите город");
            }
            else if (GenderCb.SelectedItem == null)
            {
                ItogLb.Content = errorString.AppendLine("Введите пол");
            }
            else if (DateInDP.SelectedDate == null || DateOutDP.SelectedDate == null)
            {
                ItogLb.Content = errorString.AppendLine("Выберите даты проживания");
            }
            else if (DateInDP.SelectedDate < DateTime.Now.Date)
            {
                ItogLb.Content = errorString.AppendLine("Дата заезда не может быть меньше сегодняшней даты");
                
            }
            else if(DateOutDP.SelectedDate < DateInDP.SelectedDate)
            {
                ItogLb.Content = errorString.AppendLine("Дата выезда не может быть раньше даты заезда");
            }
            else if (NoBrkfstRb.IsChecked == false && YesBrkfstRb.IsChecked == false)
            {
                ItogLb.Content = errorString.AppendLine("Выберите опцию завтраков");
            }
            else
            {
                string city = CityTb.Text;
                string name = NameTb.Text;
                DateTime DateIn = DateInDP.SelectedDate.Value.Date;
                DateTime DateOut = DateOutDP.SelectedDate.Value.Date;
                string gend = GenderCb.Text;
                string zavtrak;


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
                if(YesBrkfstRb.IsChecked == true)
                {
                    totalPrice += 3500;
                    zavtrak = "Включен";
                }
                if(NoBrkfstRb.IsChecked == true)
                {
                    zavtrak = "Выключен";
                }


                ItogLb.Content = $"Бронирование оформлено\nКлиент: {name}\nГород: {city}\nЗаезд: {DateIn}\nВыезд: {DateOut}\n"
                    + $"Количесвто дней: {days}\nСтоимость: {totalPrice}\nДо поездки: {DateToTrip}\nПол: {gend}";
            }

        }
    }

    class Gender
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}